using System;

namespace TaskManagerApi.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public TimeSpan Horario { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public string? Descricao { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime? Prazo { get; set; }
        public string? Recorrencia { get; set; }
        public bool Concluida { get; set; } = false;

        public string Tipo => "Tarefa";

        public string ExibirDetalhes()
        {
            return $"[Tarefa]\n" +
                   $"Título: {Titulo}\n" +
                   $"Data: {Data:dd/MM/yyyy}\n" +
                   $"Horário: {Horario:hh\\:mm}\n" +
                   $"Prazo: {Prazo:dd/MM/yyyy HH:mm}\n" +
                   $"Recorrência: {Recorrencia}\n" +
                   $"Descrição: {Descricao}\n" +
                   $"Criado em: {DataCriacao:dd/MM/yyyy HH:mm}\n" +
                   $"Concluída: {Concluida}";
        }

        public DateTime ObterHorarioNotificacao()
        {
            return Data.Date + Horario - TimeSpan.FromMinutes(15);
        }
    }
}
