namespace CinemaWebApi.DTOs;

public class RegistaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cognome { get; set; } = string.Empty;
    public string? Nazionalita { get; set; }
}
