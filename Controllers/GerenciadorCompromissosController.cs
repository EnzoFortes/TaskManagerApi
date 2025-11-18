using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/gerenciador-compromissos")]
    public class GerenciadorCompromissosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GerenciadorCompromissosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Criar(GerenciadorCompromissoCreateDTO dto)
        {
            var item = new GerenciadorCompromissos
            {
                UsuarioId = dto.UsuarioId,
                CompromissoId = dto.CompromissoId,
                DataAdicionado = DateTime.UtcNow
            };

            _context.GerenciadorCompromissos.Add(item);
            await _context.SaveChangesAsync();

            return Ok(item);
        }

        [HttpGet("{usuarioId}")]
        public async Task<IActionResult> Listar(int usuarioId)
        {
            var lista = await _context.GerenciadorCompromissos
                .Where(x => x.UsuarioId == usuarioId)
                .Include(x => x.Compromisso)
                .ToListAsync();

            return Ok(lista);
        }
    }
}
