using System.ComponentModel.DataAnnotations;

namespace PetShop.Api.Dtos.Animais;

public class AnimalUpsertDto
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    public int? Idade { get; set; }

    [Range(0.01, 999.99)]
    public decimal Peso { get; set; }

    [Required]
    public DateOnly DataNascimento { get; set; }

    [Required, StringLength(50)]
    public string Especie { get; set; } = string.Empty;

    /// <summary>Data URL (data:image/...;base64,...) ou string base64 pura. Null mantém a foto existente.</summary>
    public string? Foto { get; set; }

    [Required]
    public TutorDto Tutor { get; set; } = new();
}
