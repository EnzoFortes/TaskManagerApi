using System;

namespace TaskManagerApi.Models
{
    public class Compromisso
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public TimeSpan Horario { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public string? Descricao { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public virtual string Tipo => "Compromisso";

        public virtual string ExibirDetalhes()
        {
            return $"[Compromisso] {Titulo} - {Data:dd/MM/yyyy} às {Horario:hh\\:mm} \nDescrição: {Descricao}";
        }

        public virtual DateTime ObterHorarioNotificacao()
        {
            return Data.Date + Horario - TimeSpan.FromMinutes(15);
        }
    }
}
