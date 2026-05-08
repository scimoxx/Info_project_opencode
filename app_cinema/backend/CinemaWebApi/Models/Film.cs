using System.ComponentModel.DataAnnotations;

namespace CinemaWebApi.Models;

public class Film
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Titolo { get; set; } = string.Empty;

    public DateOnly DataProduzione { get; set; }

    public int RegistaId { get; set; }
    public Regista Regista { get; set; } = null!;

    public int Durata { get; set; }

    [MaxLength(500)]
    public string? CopertinaPath { get; set; }

    [MaxLength(500)]
    public string? FilmatoPath { get; set; }

    public ICollection<Proiezione> Proiezioni { get; set; } = new List<Proiezione>();
}
