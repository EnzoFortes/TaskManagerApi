using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Models;
using TaskManagerApi.DTOs;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/gerenciador-notificacoes")]
    public class GerenciadorNotificacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GerenciadorNotificacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("agendar")]
        public async Task<IActionResult> Agendar(AgendarNotificacaoDTO dto)
        {
            var compromisso = await _context.Compromissos.FindAsync(dto.CompromissoId);

            if (compromisso == null)
                return NotFound("Compromisso não encontrado.");

            var notificacao = new Notificacao
            {
                CompromissoId = compromisso.Id,
                HorarioNotificacao = compromisso.ObterHorarioNotificacao()
            };

            _context.Notificacoes.Add(notificacao);
            await _context.SaveChangesAsync();

            var gn = new GerenciadorNotificacoes
            {
                UsuarioId = dto.UsuarioId,
                NotificacaoId = notificacao.Id,
                HorarioAgendado = notificacao.HorarioNotificacao
            };

            _context.GerenciadorNotificacoes.Add(gn);
            await _context.SaveChangesAsync();

            return Ok(gn);
        }

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _context.GerenciadorNotificacoes
                .Include(g => g.Notificacao)
                .Include(g => g.Usuario)
                .ToListAsync());
        }
    }
}
