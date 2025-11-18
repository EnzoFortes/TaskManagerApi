using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/eventos")]
    public class EventosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventosController(AppDbContext context)
        {
            _context = context;
        }

        // Criar evento
        [HttpPost]
        public async Task<IActionResult> CriarEvento(EventoCreateDTO dto)
        {
            var evento = new Evento
            {
                Titulo = dto.Titulo,
                Data = dto.Data,
                Horario = TimeSpan.Parse(dto.Horario),
                DataCriacao = DateTime.Now,
                Descricao = dto.Descricao,
                UsuarioId = dto.UsuarioId,
                Local = dto.Local,
                Disponivel = dto.Disponivel
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();

            return Ok(evento);
        }

        // Listar eventos
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var eventos = await _context.Eventos.ToListAsync();
            return Ok(eventos);
        }

        // Buscar evento por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null)
                return NotFound();

            return Ok(evento);
        }

        // Deletar evento
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null)
                return NotFound();

            _context.Eventos.Remove(evento);
            await _context.SaveChangesAsync();

            return Ok("Evento removido");
        }
    }
}
