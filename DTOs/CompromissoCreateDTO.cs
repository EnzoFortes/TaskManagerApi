public class CompromissoCreateDTO
{
    public string Titulo { get; set; }
    public DateTime Data { get; set; }
    public string Horario { get; set; }  // ← STRING!
    public string Descricao { get; set; }
    public int UsuarioId { get; set; }
}
