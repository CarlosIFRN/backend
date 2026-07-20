namespace PetShop.Domain;

public class Tutor
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }

    public Endereco? Endereco { get; set; }
    public ICollection<Animal> Animais { get; set; } = new List<Animal>();
}
