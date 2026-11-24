using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs
{
    public class ContaUpdateDTO
    {
        [Required(ErrorMessage = "O nome do titular é obrigatório.")]
        public string Titular { get; set; } = string.Empty;

        public decimal LimiteChequeEspecial { get; set; }
    }
}