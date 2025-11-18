using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerApi.Models
{
    public class GerenciadorCompromissos
    {
        // Mapeamento para tabela gerenciador_compromissos
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int CompromissoId { get; set; }
        public Compromisso? Compromisso { get; set; }

        public DateTime DataAdicionado { get; set; } = DateTime.UtcNow;

        // Lista em memória (não persistida)
        [NotMapped]
        public List<Compromisso> Compromissos { get; set; } = new();

        public void AdicionarCompromisso(Compromisso c) => Compromissos.Add(c);

        public bool RemoverCompromisso(string titulo)
        {
            var item = Compromissos.Find(c => c.Titulo == titulo);
            if (item == null) return false;
            Compromissos.Remove(item);
            return true;
        }

        public List<Compromisso> ListarCompromissos() => Compromissos;
    }
}
