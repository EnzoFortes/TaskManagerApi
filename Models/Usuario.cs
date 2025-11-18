using System.Collections.Generic;
using System.Linq;

namespace TaskManagerApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;

        // Relação navegacional (EF): lista de compromissos (todos os tipos)
        public List<Compromisso> Compromissos { get; set; } = new();

        // ---------- Regras do documento ----------
        public void Cadastrar(Compromisso c)
        {
            c.UsuarioId = this.Id;
            Compromissos.Add(c);
        }

        public void EditarPerfil(string novoNome, string novoEmail)
        {
            Nome = novoNome;
            Email = novoEmail;
        }

        public List<Tarefa> ListarTarefas()
        {
            return Compromissos.Where(c => c is Tarefa).Cast<Tarefa>().ToList();
        }
    }
}
