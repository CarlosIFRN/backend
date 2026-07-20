using System.ComponentModel.DataAnnotations;

namespace PetShop.Api.Dtos.Animais;

public class TutorDto
{
    [Required, StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefone { get; set; }

    [Required]
    public EnderecoDto Endereco { get; set; } = new();
}
