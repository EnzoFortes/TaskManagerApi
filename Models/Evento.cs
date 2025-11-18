using System;

namespace TaskManagerApi.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public TimeSpan Horario { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public string? Descricao { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        // Campos extras
        public string? Local { get; set; }
        public bool Disponivel { get; set; } = true;

        public string Tipo => "Evento";

        public string ExibirDetalhes()
        {
            return
                $"[EVENTO]\n" +
                $"Título: {Titulo}\n" +
                $"Data: {Data:dd/MM/yyyy}\n" +
                $"Horário: {Horario:hh\\:mm}\n" +
                $"Local: {Local}\n" +
                $"Disponível: {(Disponivel ? "Sim" : "Não")}\n" +
                $"Descrição: {Descricao}\n";
        }

        public DateTime ObterHorarioNotificacao()
        {
            return Data.Date + Horario - TimeSpan.FromMinutes(15);
        }
    }
}
