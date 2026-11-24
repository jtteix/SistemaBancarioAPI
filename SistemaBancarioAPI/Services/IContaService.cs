using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Services
{
    public interface IContaService
    {
        Task<IEnumerable<Conta>> ListarTodasAsync();
        Task<Conta> BuscarPorIdAsync(int id);
        Task<Conta> CriarContaAsync(ContaCreateDTO dto);
        Task<Conta> AtualizarContaAsync(int id, ContaUpdateDTO dto);
        Task DeletarContaAsync(int id);
        Task<Conta> DepositarAsync(int id, decimal valor);
        Task<Conta> SacarAsync(int id, decimal valor);
        Task<Conta> RenderJurosAsync(int id);
    }
}