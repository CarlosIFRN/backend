using System.ComponentModel.DataAnnotations;

namespace PetShop.Api.Dtos.Animais;

public class EnderecoDto
{
    [Required, StringLength(8, MinimumLength = 8)]
    public string Cep { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Logradouro { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string Numero { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required, StringLength(2, MinimumLength = 2)]
    public string Uf { get; set; } = string.Empty;
}
