namespace PetShop.Domain;

public class Animal
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int? Idade { get; set; }
    public decimal Peso { get; set; }
    public DateOnly DataNascimento { get; set; }
    public string? Foto { get; set; }
    public string Especie { get; set; } = string.Empty;

    public int TutorId { get; set; }
    public Tutor? Tutor { get; set; }
}
