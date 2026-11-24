using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs
{
    public class OperacaoDTO
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor da operação deve ser maior que zero.")]
        public decimal Valor { get; set; }
    }
}