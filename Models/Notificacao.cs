using System;

namespace TaskManagerApi.Models
{
    public class Notificacao
    {
        public int Id { get; set; }

        // FK para compromissos (usa a tabela compromissos)
        public int CompromissoId { get; set; }
        public Compromisso? Compromisso { get; set; }

        public DateTime HorarioNotificacao { get; set; }

        // Nome usado no controller
        public string EnviarMensagem(bool comDetalhes)
        {
            if (!comDetalhes || Compromisso == null)
                return $"🔔 Notificação: {Compromisso?.Titulo ?? "Compromisso"} às {HorarioNotificacao:dd/MM/yyyy HH:mm}";

            return
                $"🔔 Notificação Detalhada:\n" +
                $"Título: {Compromisso.Titulo}\n" +
                $"Descrição: {Compromisso.Descricao}\n" +
                $"Data: {Compromisso.Data:dd/MM/yyyy HH:mm}";
        }
    }
}
