using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaBancarioAPI.Models
{
    public class Conta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string NumeroConta { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Titular { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string TipoConta { get; set; } = string.Empty; // "Corrente" ou "Poupanca"

        [Column(TypeName = "decimal(18,2)")]
        public decimal Saldo { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LimiteChequeEspecial { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}