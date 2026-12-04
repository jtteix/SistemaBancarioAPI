using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Services;

namespace SistemaBancarioAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ContasController : ControllerBase
    {
        private readonly IContaService _service;

        public ContasController(IContaService service)
        {
            _service = service;
        }

        // GET: api/Contas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contas = await _service.ListarTodasAsync();
            return Ok(contas); // 200 OK
        }

        // GET: api/Contas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var conta = await _service.BuscarPorIdAsync(id);
                return Ok(conta); // 200 OK
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message }); // 404 Not Found
            }
        }

        // POST: api/Contas
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContaCreateDTO dto)
        {
            try
            {
                var novaConta = await _service.CriarContaAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = novaConta.Id }, novaConta); // 201 Created
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message }); // 400 Bad Request
            }
        }

        // PUT: api/Contas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ContaUpdateDTO dto)
        {
            try
            {
                var contaAtualizada = await _service.AtualizarContaAsync(id, dto);
                return Ok(contaAtualizada); // 200 OK
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message }); // 404 Not Found
            }
        }

        // DELETE: api/Contas/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeletarContaAsync(id);
                return NoContent(); // 204 No Content
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message }); // 404 Not Found
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { erro = ex.Message }); // 400 Bad Request
            }
        }

        // POST: api/Contas/5/depositar
        [HttpPost("{id}/depositar")]
        public async Task<IActionResult> Depositar(int id, [FromBody] OperacaoDTO dto)
        {
            try
            {
                var conta = await _service.DepositarAsync(id, dto.Valor);
                return Ok(new { mensagem = "Depósito realizado com sucesso!", conta });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { erro = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
        }

        // POST: api/Contas/5/sacar
        [HttpPost("{id}/sacar")]
        public async Task<IActionResult> Sacar(int id, [FromBody] OperacaoDTO dto)
        {
            try
            {
                var conta = await _service.SacarAsync(id, dto.Valor);
                return Ok(new { mensagem = "Saque realizado com sucesso!", conta });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { erro = ex.Message }); }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        // POST: api/Contas/5/render-juros
        [HttpPost("{id}/render-juros")]
        public async Task<IActionResult> RenderJuros(int id)
        {
            try
            {
                var conta = await _service.RenderJurosAsync(id);
                return Ok(new { mensagem = "Rendimento aplicado com sucesso!", conta });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { erro = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { erro = ex.Message }); }
        }
    }
}