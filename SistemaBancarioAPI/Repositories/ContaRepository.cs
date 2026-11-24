using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Data;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Conta>> GetAllAsync()
        {
            return await _context.Contas.ToListAsync();
        }

        public async Task<Conta?> GetByIdAsync(int id)
        {
            return await _context.Contas.FindAsync(id);
        }

        public async Task<Conta?> GetByNumeroAsync(string numeroConta)
        {
            return await _context.Contas.FirstOrDefaultAsync(c => c.NumeroConta == numeroConta);
        }

        public async Task AddAsync(Conta conta)
        {
            await _context.Contas.AddAsync(conta);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Conta conta)
        {
            _context.Contas.Update(conta);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Conta conta)
        {
            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();
        }
    }
}