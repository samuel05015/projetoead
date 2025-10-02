using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace eadprojeto.Models
{
    public enum StatusMatricula
    {
        [Display(Name = "Ativo")]
        Ativo,
        [Display(Name = "Concluído")]
        Concluido,
        [Display(Name = "Cancelado")]
        Cancelado
    }

    public class Matricula
    {
        [Key]
        public int AlunoId { get; set; }
        [Key]
        public int CursoId { get; set; }
        
        [Display(Name = "Data da Matrícula")]
        [DataType(DataType.DateTime)]
        public DateTime Data { get; set; } = DateTime.UtcNow; // Utilizando UTC para armazenamento
        
        [Display(Name = "Preço Pago")]
        [Precision(18, 2)]
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "O preço pago deve ser maior ou igual a zero")]
        public decimal PrecoPago { get; set; }
        
        [Display(Name = "Status")]
        public StatusMatricula Status { get; set; } = StatusMatricula.Ativo;
        
        [Display(Name = "Progresso (%)")]
        [Range(0, 100, ErrorMessage = "O progresso deve estar entre 0 e 100")]
        public int Progresso { get; set; }
        
        [Display(Name = "Nota Final")]
        [Range(0, 10, ErrorMessage = "A nota final deve estar entre 0 e 10")]
        public decimal? NotaFinal { get; set; }
        
        // Relacionamentos de navegação
        [ForeignKey("AlunoId")]
        public Aluno? Aluno { get; set; }
        
        [ForeignKey("CursoId")]
        public Curso? Curso { get; set; }
    }
}