namespace TaskManagerApi.DTOs
{
    public class TarefaCreateDTO
    {
        public string Titulo { get; set; }
        public DateTime Data { get; set; }
        public TimeSpan Horario { get; set; }
        public string Descricao { get; set; }
        public int UsuarioId { get; set; }

        public DateTime? Prazo { get; set; }
        public string Recorrencia { get; set; }
    }
}
