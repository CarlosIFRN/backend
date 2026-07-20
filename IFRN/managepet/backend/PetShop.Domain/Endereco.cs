namespace PetShop.Domain;

public class Endereco
{
    public int Id { get; set; }
    public int TutorId { get; set; }
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Uf { get; set; } = string.Empty;

    public Tutor? Tutor { get; set; }
}
