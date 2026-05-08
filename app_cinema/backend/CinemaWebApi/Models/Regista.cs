using System.ComponentModel.DataAnnotations;

namespace CinemaWebApi.Models;

public class Regista
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Cognome { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Nazionalita { get; set; }

    public ICollection<Film> Film { get; set; } = new List<Film>();
}
