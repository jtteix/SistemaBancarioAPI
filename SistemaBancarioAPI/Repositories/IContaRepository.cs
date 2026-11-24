using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public interface IContaRepository
    {
        Task<IEnumerable<Conta>> GetAllAsync();
        Task<Conta?> GetByIdAsync(int id);
        Task<Conta?> GetByNumeroAsync(string numeroConta);
        Task AddAsync(Conta conta);
        Task UpdateAsync(Conta conta);
        Task DeleteAsync(Conta conta);
    }
}