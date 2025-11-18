namespace TaskManagerApi.DTOs
{
    public class AgendarNotificacaoDTO
    {
        public int UsuarioId { get; set; }
        public int CompromissoId { get; set; }
        public DateTime HorarioAgendado { get; set; }
    }
}
