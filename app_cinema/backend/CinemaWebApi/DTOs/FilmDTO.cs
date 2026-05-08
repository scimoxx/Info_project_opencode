namespace CinemaWebApi.DTOs;

public class FilmDTO
{
    public int Id { get; set; }
    public string Titolo { get; set; } = string.Empty;
    public DateOnly DataProduzione { get; set; }
    public int RegistaId { get; set; }
    public string? RegistaNome { get; set; }
    public int Durata { get; set; }
    public string? CopertinaPath { get; set; }
    public string? FilmatoPath { get; set; }
}
