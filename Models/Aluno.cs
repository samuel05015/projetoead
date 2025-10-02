using System.ComponentModel.DataAnnotations;

namespace eadprojeto.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O nome do aluno é obrigatório")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;
        
        [EmailAddress(ErrorMessage = "Email inválido")]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }
        
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        // Relacionamento com matrículas
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}