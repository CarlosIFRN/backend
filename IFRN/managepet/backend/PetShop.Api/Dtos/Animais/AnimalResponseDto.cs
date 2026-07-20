namespace PetShop.Api.Dtos.Animais;

public class EnderecoResponseDto
{
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Uf { get; set; } = string.Empty;
}

public class TutorResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public EnderecoResponseDto Endereco { get; set; } = new();
}

public class AnimalResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int? Idade { get; set; }
    public decimal Peso { get; set; }
    public DateOnly DataNascimento { get; set; }
    public string Especie { get; set; } = string.Empty;
    public string? Foto { get; set; }
    public TutorResponseDto Tutor { get; set; } = new();
}
