using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;

namespace SistemaBancarioAPI.Services
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _repository;
        private const decimal TaxaSaqueCorrente = 2.50m;
        private const decimal TaxaRendimentoPoupanca = 0.005m; // 0.5%

        public ContaService(IContaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Conta>> ListarTodasAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Conta> BuscarPorIdAsync(int id)
        {
            var conta = await _repository.GetByIdAsync(id);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");
            return conta;
        }

        public async Task<Conta> CriarContaAsync(ContaCreateDTO dto)
        {
            var existente = await _repository.GetByNumeroAsync(dto.NumeroConta);
            if (existente != null)
                throw new ArgumentException("Já existe uma conta cadastrada com este número.");

            if (dto.TipoConta != "Corrente" && dto.TipoConta != "Poupanca")
                throw new ArgumentException("Tipo de conta inválido. Utilize 'Corrente' ou 'Poupanca'.");

            var novaConta = new Conta
            {
                NumeroConta = dto.NumeroConta,
                Titular = dto.Titular,
                TipoConta = dto.TipoConta,
                Saldo = dto.SaldoInicial,
                LimiteChequeEspecial = dto.TipoConta == "Corrente" ? dto.LimiteChequeEspecial : 0
            };

            await _repository.AddAsync(novaConta);
            return novaConta;
        }

        public async Task<Conta> AtualizarContaAsync(int id, ContaUpdateDTO dto)
        {
            var conta = await BuscarPorIdAsync(id);
            conta.Titular = dto.Titular;

            if (conta.TipoConta == "Corrente")
                conta.LimiteChequeEspecial = dto.LimiteChequeEspecial;

            await _repository.UpdateAsync(conta);
            return conta;
        }

        public async Task DeletarContaAsync(int id)
        {
            var conta = await BuscarPorIdAsync(id);
            if (conta.Saldo > 0)
                throw new InvalidOperationException("Não é possível encerrar uma conta com saldo positivo.");

            await _repository.DeleteAsync(conta);
        }

        public async Task<Conta> DepositarAsync(int id, decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do depósito deve ser maior que zero.");

            var conta = await BuscarPorIdAsync(id);
            conta.Saldo += valor;

            await _repository.UpdateAsync(conta);
            return conta;
        }

        public async Task<Conta> SacarAsync(int id, decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser maior que zero.");

            var conta = await BuscarPorIdAsync(id);

            if (conta.TipoConta == "Corrente")
            {
                decimal totalSaque = valor + TaxaSaqueCorrente;
                if (totalSaque > conta.Saldo + conta.LimiteChequeEspecial)
                    throw new InvalidOperationException($"Saldo e limite insuficientes. Total com taxa (R$ {TaxaSaqueCorrente:F2}): R$ {totalSaque:F2}.");

                conta.Saldo -= totalSaque;
            }
            else // Poupança
            {
                if (valor > conta.Saldo)
                    throw new InvalidOperationException("Saldo insuficiente na Conta Poupança.");

                conta.Saldo -= valor;
            }

            await _repository.UpdateAsync(conta);
            return conta;
        }

        public async Task<Conta> RenderJurosAsync(int id)
        {
            var conta = await BuscarPorIdAsync(id);
            if (conta.TipoConta != "Poupanca")
                throw new InvalidOperationException("Rendimento disponível apenas para Conta Poupança.");

            conta.Saldo += conta.Saldo * TaxaRendimentoPoupanca;
            await _repository.UpdateAsync(conta);
            return conta;
        }
    }
}