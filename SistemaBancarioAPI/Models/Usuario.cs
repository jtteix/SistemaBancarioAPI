using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Perfil { get; set; } = "Gerente";
    }
}