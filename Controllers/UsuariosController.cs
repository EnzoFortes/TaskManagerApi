using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;
using System.Security.Cryptography;
using System.Text;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // Criar usuário
        [HttpPost]
        public async Task<IActionResult> CriarUsuario(UsuarioCreateDTO dto)
        {
            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                SenhaHash = GerarHash(dto.Senha)
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(usuario);
        }

        // Listar todos os usuários
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> ListarUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // Atualizar perfil
        [HttpPut("{id}")]
        public async Task<IActionResult> EditarPerfil(int id, UsuarioCreateDTO dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            usuario.EditarPerfil(dto.Nome, dto.Email);
            usuario.SenhaHash = GerarHash(dto.Senha);

            await _context.SaveChangesAsync();
            return Ok(usuario);
        }

        // Listar compromissos do usuário
        [HttpGet("{id}/compromissos")]
        public async Task<IActionResult> ListarCompromissos(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Compromissos)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario.Compromissos);
        }

        // Listar tarefas do usuário
        [HttpGet("{id}/tarefas")]
        public async Task<IActionResult> ListarTarefas(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Compromissos)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario.ListarTarefas());
        }

        // -------------------------------------------
        // HASH DE SENHA
        // -------------------------------------------
        private string GerarHash(string senha)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(senha);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
