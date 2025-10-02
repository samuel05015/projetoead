using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace eadprojeto.Models
{
    public class Curso
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O título do curso é obrigatório")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;
        
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }
        
        [Display(Name = "Preço Base")]
        [Precision(18, 2)]
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "O preço base deve ser maior ou igual a zero")]
        public decimal PrecoBase { get; set; }
        
        [Display(Name = "Carga Horária (horas)")]
        [Range(1, int.MaxValue, ErrorMessage = "A carga horária deve ser maior que zero")]
        public int CargaHoraria { get; set; }

        // Relacionamento com matrículas
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}