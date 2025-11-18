namespace TaskManagerApi.DTOs
{
    public class GerenciadorNotificacaoCreateDTO
    {
        public int UsuarioId { get; set; }
        public int NotificacaoId { get; set; }
        public DateTime HorarioAgendado { get; set; }
    }
}
