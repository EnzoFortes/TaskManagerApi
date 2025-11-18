using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/notificacoes")]
    public class NotificacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificacoesController(AppDbContext context)
        {
            _context = context;
        }

        // Criar notificação
        [HttpPost]
        public async Task<IActionResult> Criar(NotificacaoCreateDTO dto)
        {
            var compromisso = await _context.Compromissos.FindAsync(dto.CompromissoId);
            if (compromisso == null)
                return NotFound("Compromisso não encontrado.");

            var notificacao = new Notificacao
            {
                CompromissoId = dto.CompromissoId,
                HorarioNotificacao = dto.HorarioNotificacao
            };

            _context.Notificacoes.Add(notificacao);
            await _context.SaveChangesAsync();

            return Ok(notificacao);
        }

        // Listar notificações
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _context.Notificacoes
                .Include(n => n.Compromisso)
                .ToListAsync());
        }

        // Buscar por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var notificacao = await _context.Notificacoes
                .Include(n => n.Compromisso)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notificacao == null)
                return NotFound();

            return Ok(notificacao);
        }

        // Disparar notificação
        [HttpPost("{id}/enviar")]
        public async Task<IActionResult> Enviar(int id, [FromQuery] bool detalhes = false)
        {
            var notificacao = await _context.Notificacoes
                .Include(n => n.Compromisso)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notificacao == null)
                return NotFound("Notificação não encontrada.");

            string msg = notificacao.EnviarMensagem(detalhes);

            return Ok(msg);
        }

        // Simular verificação automática
        [HttpGet("verificar")]
        public async Task<IActionResult> Verificar()
        {
            var agora = DateTime.Now;

            var prontas = await _context.Notificacoes
                .Include(n => n.Compromisso)
                .Where(n => n.HorarioNotificacao <= agora)
                .ToListAsync();

            List<string> disparadas = new();

            foreach (var n in prontas)
            {
                disparadas.Add(n.EnviarMensagem(true));
                _context.Notificacoes.Remove(n);
            }

            await _context.SaveChangesAsync();

            return Ok(disparadas);
        }
    }
}
