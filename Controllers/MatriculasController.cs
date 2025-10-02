using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using eadprojeto.Data;
using eadprojeto.Models;
using eadprojeto.Models.ViewModels;
using System.Diagnostics;

namespace eadprojeto.Controllers
{
    public class MatriculasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MatriculasController> _logger;

        public MatriculasController(ApplicationDbContext context, ILogger<MatriculasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Matriculas
        public async Task<IActionResult> Index(string searchString)
        {
            var matriculas = _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .AsQueryable();

            // Aplica filtro de busca se fornecido
            if (!string.IsNullOrEmpty(searchString))
            {
                matriculas = matriculas.Where(m => 
                    m.Aluno != null && m.Aluno.Nome.Contains(searchString) || 
                    m.Curso != null && m.Curso.Titulo.Contains(searchString)
                );
                ViewData["CurrentFilter"] = searchString;
            }

            return View(await matriculas.ToListAsync());
        }

        // GET: Matriculas/Details/5
        public async Task<IActionResult> Details(int? alunoId, int? cursoId)
        {
            if (alunoId == null || cursoId == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
            
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // GET: Matriculas/Create
        public IActionResult Create()
        {
            ViewData["Alunos"] = new SelectList(_context.Alunos, "Id", "Nome");
            return View();
        }

        // POST: Matriculas/Create - Primeiro passo, seleção de aluno
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int alunoId)
        {
            if (alunoId <= 0)
            {
                TempData["ErrorMessage"] = "Selecione um aluno para continuar.";
                ViewData["Alunos"] = new SelectList(_context.Alunos, "Id", "Nome");
                return View();
            }

            // Redireciona para a página de seleção de cursos
            return RedirectToAction(nameof(SelecionarCursos), new { alunoId });
        }

        // GET: Matriculas/SelecionarCursos/5
        public async Task<IActionResult> SelecionarCursos(int alunoId)
        {
            var aluno = await _context.Alunos.FindAsync(alunoId);
            if (aluno == null)
            {
                return NotFound();
            }

            // Busca todos os cursos
            var cursos = await _context.Cursos.ToListAsync();
            
            // Busca matrículas existentes do aluno
            var matriculasExistentes = await _context.Matriculas
                .Where(m => m.AlunoId == alunoId)
                .ToListAsync();

            // Cria view model
            var viewModel = new MatriculaViewModel
            {
                AlunoId = alunoId,
                AlunoNome = aluno.Nome,
                Cursos = cursos.Select(c => new CursoMatriculaViewModel
                {
                    CursoId = c.Id,
                    Titulo = c.Titulo,
                    PrecoBase = c.PrecoBase,
                    CargaHoraria = c.CargaHoraria,
                    JaMatriculado = matriculasExistentes.Any(m => m.CursoId == c.Id),
                    Selecionado = false,
                    PrecoPago = c.PrecoBase
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: Matriculas/SelecionarCursos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SelecionarCursos(MatriculaViewModel viewModel)
        {
            try
            {
                _logger.LogInformation($"Recebido viewModel com AlunoId: {viewModel.AlunoId}, Total de cursos: {viewModel.Cursos?.Count ?? 0}");
                
                if (viewModel.Cursos == null)
                {
                    ModelState.AddModelError("", "Nenhum curso foi recebido.");
                    var aluno = await _context.Alunos.FindAsync(viewModel.AlunoId);
                    viewModel.AlunoNome = aluno?.Nome;
                    TempData["ErrorMessage"] = "Erro ao processar a matrícula. Nenhum curso foi recebido.";
                    return View(viewModel);
                }
                
                var cursosSelecionados = viewModel.Cursos.Where(c => c.Selecionado).ToList();
                _logger.LogInformation($"Cursos selecionados: {cursosSelecionados.Count}");
                
                if (!cursosSelecionados.Any())
                {
                    ModelState.AddModelError("", "Selecione pelo menos um curso para matrícula.");
                    var aluno = await _context.Alunos.FindAsync(viewModel.AlunoId);
                    viewModel.AlunoNome = aluno?.Nome;
                    TempData["ErrorMessage"] = "Por favor, selecione pelo menos um curso para matrícula.";
                    return View(viewModel);
                }

                // Processar matrículas para os cursos selecionados
                int matriculasRealizadas = 0;
                
                foreach (var cursoVM in cursosSelecionados)
                {
                    _logger.LogInformation($"Processando curso ID: {cursoVM.CursoId}, Preço: {cursoVM.PrecoPago}");
                    
                    // Verificar se a matrícula já existe
                    var matriculaExistente = await _context.Matriculas
                        .FirstOrDefaultAsync(m => m.AlunoId == viewModel.AlunoId && m.CursoId == cursoVM.CursoId);

                    if (matriculaExistente == null)
                    {
                        // Criar nova matrícula
                        var matricula = new Matricula
                        {
                            AlunoId = viewModel.AlunoId,
                            CursoId = cursoVM.CursoId,
                            Data = DateTime.UtcNow,
                            PrecoPago = cursoVM.PrecoPago,
                            Status = StatusMatricula.Ativo,
                            Progresso = 0
                        };

                        _context.Matriculas.Add(matricula);
                        matriculasRealizadas++;
                        _logger.LogInformation($"Matrícula criada para curso ID: {cursoVM.CursoId}");
                    }
                    else
                    {
                        _logger.LogInformation($"Matrícula já existente para curso ID: {cursoVM.CursoId}");
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"Total de matrículas realizadas: {matriculasRealizadas}");
                
                if (matriculasRealizadas > 0)
                {
                    TempData["SuccessMessage"] = $"{matriculasRealizadas} matrícula(s) realizada(s) com sucesso!";
                }
                else
                {
                    TempData["WarningMessage"] = "Nenhuma nova matrícula foi realizada. Verifique se o aluno já está matriculado nos cursos selecionados.";
                }
                
                // Redirecionar para a lista de matrículas do aluno
                return RedirectToAction(nameof(MatriculasAluno), new { alunoId = viewModel.AlunoId });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao processar matrículas: {ex.Message}");
                TempData["ErrorMessage"] = $"Erro ao processar matrículas: {ex.Message}";
                
                var aluno = await _context.Alunos.FindAsync(viewModel.AlunoId);
                viewModel.AlunoNome = aluno?.Nome;
                return View(viewModel);
            }
        }

        // GET: Matriculas/MatriculasAluno/5
        public async Task<IActionResult> MatriculasAluno(int alunoId)
        {
            var aluno = await _context.Alunos.FindAsync(alunoId);
            if (aluno == null)
            {
                return NotFound();
            }

            var matriculas = await _context.Matriculas
                .Include(m => m.Curso)
                .Where(m => m.AlunoId == alunoId)
                .ToListAsync();

            ViewData["AlunoNome"] = aluno.Nome;
            ViewData["AlunoId"] = alunoId;

            return View(matriculas);
        }

        // GET: Matriculas/Edit/5/10
        public async Task<IActionResult> Edit(int? alunoId, int? cursoId)
        {
            if (alunoId == null || cursoId == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
            
            if (matricula == null)
            {
                return NotFound();
            }
            
            return View(matricula);
        }

        // POST: Matriculas/Edit/5/10
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int alunoId, int cursoId, [Bind("AlunoId,CursoId,PrecoPago,Status,Progresso,NotaFinal")] Matricula matricula)
        {
            if (alunoId != matricula.AlunoId || cursoId != matricula.CursoId)
            {
                return NotFound();
            }

            // Validações específicas
            if (matricula.Status == StatusMatricula.Concluido && matricula.Progresso < 100)
            {
                ModelState.AddModelError("Progresso", "O progresso deve ser 100% para marcar como concluído.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Buscar a matrícula existente para atualizar apenas os campos permitidos
                    var matriculaExistente = await _context.Matriculas
                        .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
                    
                    if (matriculaExistente == null)
                    {
                        return NotFound();
                    }

                    // Atualizar apenas os campos permitidos
                    matriculaExistente.PrecoPago = matricula.PrecoPago;
                    matriculaExistente.Status = matricula.Status;
                    matriculaExistente.Progresso = matricula.Progresso;
                    matriculaExistente.NotaFinal = matricula.NotaFinal;

                    // Se o status foi alterado para Concluído, verificar progresso
                    if (matricula.Status == StatusMatricula.Concluido && matricula.Progresso < 100)
                    {
                        matriculaExistente.Progresso = 100; // Ajustar automaticamente para 100%
                    }

                    _context.Update(matriculaExistente);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Matrícula atualizada com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatriculaExists(matricula.AlunoId, matricula.CursoId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(MatriculasAluno), new { alunoId = matricula.AlunoId });
            }

            // Recarregar dados relacionados para a view
            var alunoTemp = await _context.Alunos.FindAsync(alunoId);
            var cursoTemp = await _context.Cursos.FindAsync(cursoId);
            matricula.Aluno = alunoTemp;
            matricula.Curso = cursoTemp;
            
            return View(matricula);
        }

        // GET: Matriculas/Delete/5/10
        public async Task<IActionResult> Delete(int? alunoId, int? cursoId)
        {
            if (alunoId == null || cursoId == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
            
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // POST: Matriculas/Delete/5/10
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int alunoId, int cursoId)
        {
            var matricula = await _context.Matriculas
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
                
            if (matricula != null)
            {
                _context.Matriculas.Remove(matricula);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Matrícula cancelada com sucesso!";
            }
            
            return RedirectToAction(nameof(MatriculasAluno), new { alunoId });
        }

        private bool MatriculaExists(int alunoId, int cursoId)
        {
            return _context.Matriculas.Any(e => e.AlunoId == alunoId && e.CursoId == cursoId);
        }
    }
}