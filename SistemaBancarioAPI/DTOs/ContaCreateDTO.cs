using System.ComponentModel.DataAnnotations;

namespace SistemaBancarioAPI.DTOs
{
    public class ContaCreateDTO
    {
        [Required(ErrorMessage = "O número da conta é obrigatório.")]
        public string NumeroConta { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome do titular é obrigatório.")]
        public string Titular { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe 'Corrente' ou 'Poupanca'.")]
        public string TipoConta { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "O saldo inicial não pode ser negativo.")]
        public decimal SaldoInicial { get; set; }

        public decimal LimiteChequeEspecial { get; set; }
    }
}