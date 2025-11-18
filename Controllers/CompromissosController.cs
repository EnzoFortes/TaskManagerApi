using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/compromissos")]
    public class CompromissosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CompromissosController(AppDbContext context)
        {
            _context = context;
        }

        // Criar compromisso
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> CriarCompromisso([FromBody] CompromissoCreateDTO dto)
        {
            if (!TimeSpan.TryParse(dto.Horario, out var horarioConvertido))
                return BadRequest("Formato de horário inválido. Use HH:mm ou HH:mm:ss");

            var compromisso = new Compromisso
            {
                Titulo = dto.Titulo,
                Data = dto.Data,
                Horario = horarioConvertido,
                DataCriacao = DateTime.Now,
                Descricao = dto.Descricao,
                UsuarioId = dto.UsuarioId
            };

            _context.Compromissos.Add(compromisso);
            await _context.SaveChangesAsync();

            return Ok(compromisso);
        }

        

        // Listar todos
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _context.Compromissos.ToListAsync());
        }

        // Buscar por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var compromisso = await _context.Compromissos.FindAsync(id);

            if (compromisso == null)
                return NotFound();

            return Ok(new
            {
                compromisso,
                detalhes = compromisso.ExibirDetalhes(),
                horarioNotificacao = compromisso.ObterHorarioNotificacao()
            });
        }

        // Deletar
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var compromisso = await _context.Compromissos.FindAsync(id);

            if (compromisso == null)
                return NotFound();

            _context.Remove(compromisso);
            await _context.SaveChangesAsync();

            return Ok("Compromisso removido");
        }
    }
}
