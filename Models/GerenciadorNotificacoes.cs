using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagerApi.Models
{
    public class GerenciadorNotificacoes
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int NotificacaoId { get; set; }
        public Notificacao? Notificacao { get; set; }

        public DateTime HorarioAgendado { get; set; }
        public DateTime DataAgendada { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public List<Notificacao> Notificacoes { get; set; } = new();

        public void AgendarNotificacao(Compromisso c)
        {
            var notif = new Notificacao
            {
                CompromissoId = c.Id,
                HorarioNotificacao = c.ObterHorarioNotificacao()
            };

            Notificacoes.Add(notif);
        }

        public List<Notificacao> VerificarNotificacoes()
        {
            var agora = DateTime.UtcNow;
            return Notificacoes.FindAll(n => n.HorarioNotificacao <= agora);
        }

        public List<Notificacao> ListarNotificacoes() => Notificacoes;
    }
}
