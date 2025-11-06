using Microsoft.AspNetCore.Identity;

namespace eadprojeto.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? NomeCompleto { get; set; }
    }
}
