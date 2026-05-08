namespace CinemaWebApi.DTOs;

public class ProiezioneDTO
{
    public int Id { get; set; }
    public int CinemaId { get; set; }
    public string? CinemaNome { get; set; }
    public int FilmId { get; set; }
    public string? FilmTitolo { get; set; }
    public DateOnly Data { get; set; }
    public TimeOnly Ora { get; set; }
}
