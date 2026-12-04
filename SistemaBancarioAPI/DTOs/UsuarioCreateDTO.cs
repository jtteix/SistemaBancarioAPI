using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs
{
    public class UsuarioCreateDTO
    {
        [Required(ErrorMessage = "O login é obrigatório.")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o perfil ('Admin' ou 'Gerente').")]
        public string Perfil { get; set; } = "Gerente";
    }
}