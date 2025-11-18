using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/tarefas")]
    public class TarefasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TarefasController(AppDbContext context)
        {
            _context = context;
        }

        // Criar Tarefa
        [HttpPost]
        public async Task<IActionResult> CriarTarefa(TarefaCreateDTO dto)
        {
            var tarefa = new Tarefa
            {
                Titulo = dto.Titulo,
                Data = dto.Data,
                Horario = dto.Horario,
                Descricao = dto.Descricao,
                UsuarioId = dto.UsuarioId,
                DataCriacao = DateTime.Now,
                Prazo = dto.Prazo,
                Recorrencia = dto.Recorrencia
            };

            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();

            return Ok(tarefa);
        }

        // Listar todas as tarefas
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _context.Tarefas.ToListAsync());
        }

        // Buscar por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            return Ok(tarefa);
        }

        // Marcar como concluída
        [HttpPatch("{id}/concluir")]
        public async Task<IActionResult> Concluir(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            tarefa.Concluida = true;
            await _context.SaveChangesAsync();

            return Ok("Tarefa concluída!");
        }

        // Deletar
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            _context.Remove(tarefa);
            await _context.SaveChangesAsync();

            return Ok("Tarefa removida");
        }
    }
}
