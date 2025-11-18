using System;

namespace TaskManagerApi.DTOs
{
    public class EventoCreateDTO
    {
        public string Titulo { get; set; }
        public DateTime Data { get; set; }
        public string Horario { get; set; }   // HH:mm
        public string Descricao { get; set; }
        public int UsuarioId { get; set; }

        public string Local { get; set; }
        public bool Disponivel { get; set; }
    }
}
