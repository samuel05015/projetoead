using eadprojeto.Models;

namespace eadprojeto.Models.ViewModels
{
    public class MatriculaViewModel
    {
        public int AlunoId { get; set; }
        public string? AlunoNome { get; set; }
        public List<CursoMatriculaViewModel> Cursos { get; set; } = new List<CursoMatriculaViewModel>();
    }

    public class CursoMatriculaViewModel
    {
        public int CursoId { get; set; }
        public string? Titulo { get; set; }
        public decimal PrecoBase { get; set; }
        public int CargaHoraria { get; set; }
        public bool Selecionado { get; set; }
        public decimal PrecoPago { get; set; }
        public int Progresso { get; set; }
        public decimal? NotaFinal { get; set; }
        public StatusMatricula Status { get; set; }
        public bool JaMatriculado { get; set; }
    }
}