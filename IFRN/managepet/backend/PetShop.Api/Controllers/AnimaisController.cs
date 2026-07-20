using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.Api.Dtos.Animais;
using PetShop.Api.Services;
using PetShop.Domain;
using PetShop.Infrastructure.Data;

namespace PetShop.Api.Controllers;

[ApiController]
[Route("api/animais")]
[Authorize]
public class AnimaisController : ControllerBase
{
    private readonly PetShopDbContext _db;
    private readonly IFotoStorageService _fotoStorage;

    public AnimaisController(PetShopDbContext db, IFotoStorageService fotoStorage)
    {
        _db = db;
        _fotoStorage = fotoStorage;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnimalResponseDto>>> GetAll([FromQuery] string? busca)
    {
        var query = _db.Animais
            .Include(a => a.Tutor)
            .ThenInclude(t => t!.Endereco)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(a =>
                EF.Functions.Like(a.Nome, $"%{termo}%") ||
                EF.Functions.Like(a.Especie, $"%{termo}%") ||
                (a.Tutor != null && EF.Functions.Like(a.Tutor.Nome, $"%{termo}%")));
        }

        var animais = await query.OrderBy(a => a.Nome).ToListAsync();
        return Ok(animais.Select(ToResponseDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnimalResponseDto>> GetById(int id)
    {
        var animal = await _db.Animais
            .Include(a => a.Tutor)
            .ThenInclude(t => t!.Endereco)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal is null)
        {
            return NotFound();
        }

        return Ok(ToResponseDto(animal));
    }

    [HttpPost]
    public async Task<ActionResult<AnimalResponseDto>> Create(AnimalUpsertDto dto)
    {
        var tutor = new Tutor
        {
            Nome = dto.Tutor.Nome,
            Telefone = dto.Tutor.Telefone,
            Endereco = new Endereco
            {
                Cep = dto.Tutor.Endereco.Cep,
                Logradouro = dto.Tutor.Endereco.Logradouro,
                Numero = dto.Tutor.Endereco.Numero,
                Bairro = dto.Tutor.Endereco.Bairro,
                Cidade = dto.Tutor.Endereco.Cidade,
                Uf = dto.Tutor.Endereco.Uf,
            },
        };

        var animal = new Animal
        {
            Nome = dto.Nome,
            Idade = dto.Idade,
            Peso = dto.Peso,
            DataNascimento = dto.DataNascimento,
            Especie = dto.Especie,
            Tutor = tutor,
        };

        if (!string.IsNullOrWhiteSpace(dto.Foto))
        {
            animal.Foto = _fotoStorage.Salvar(dto.Foto);
        }

        _db.Animais.Add(animal);
        await _db.SaveChangesAsync();

        await _db.Entry(animal).Reference(a => a.Tutor).LoadAsync();
        await _db.Entry(animal.Tutor!).Reference(t => t.Endereco).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = animal.Id }, ToResponseDto(animal));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AnimalResponseDto>> Update(int id, AnimalUpsertDto dto)
    {
        var animal = await _db.Animais
            .Include(a => a.Tutor)
            .ThenInclude(t => t!.Endereco)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal is null)
        {
            return NotFound();
        }

        animal.Nome = dto.Nome;
        animal.Idade = dto.Idade;
        animal.Peso = dto.Peso;
        animal.DataNascimento = dto.DataNascimento;
        animal.Especie = dto.Especie;

        if (!string.IsNullOrWhiteSpace(dto.Foto))
        {
            var fotoAntiga = animal.Foto;
            animal.Foto = _fotoStorage.Salvar(dto.Foto);
            _fotoStorage.Remover(fotoAntiga);
        }

        if (animal.Tutor is null)
        {
            animal.Tutor = new Tutor();
        }

        animal.Tutor.Nome = dto.Tutor.Nome;
        animal.Tutor.Telefone = dto.Tutor.Telefone;

        if (animal.Tutor.Endereco is null)
        {
            animal.Tutor.Endereco = new Endereco();
        }

        animal.Tutor.Endereco.Cep = dto.Tutor.Endereco.Cep;
        animal.Tutor.Endereco.Logradouro = dto.Tutor.Endereco.Logradouro;
        animal.Tutor.Endereco.Numero = dto.Tutor.Endereco.Numero;
        animal.Tutor.Endereco.Bairro = dto.Tutor.Endereco.Bairro;
        animal.Tutor.Endereco.Cidade = dto.Tutor.Endereco.Cidade;
        animal.Tutor.Endereco.Uf = dto.Tutor.Endereco.Uf;

        await _db.SaveChangesAsync();

        return Ok(ToResponseDto(animal));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var animal = await _db.Animais.Include(a => a.Tutor).FirstOrDefaultAsync(a => a.Id == id);

        if (animal is null)
        {
            return NotFound();
        }

        _fotoStorage.Remover(animal.Foto);

        _db.Animais.Remove(animal);
        if (animal.Tutor is not null)
        {
            _db.Set<Tutor>().Remove(animal.Tutor);
        }

        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static AnimalResponseDto ToResponseDto(Animal animal) => new()
    {
        Id = animal.Id,
        Nome = animal.Nome,
        Idade = animal.Idade,
        Peso = animal.Peso,
        DataNascimento = animal.DataNascimento,
        Especie = animal.Especie,
        Foto = animal.Foto,
        Tutor = new TutorResponseDto
        {
            Id = animal.Tutor?.Id ?? 0,
            Nome = animal.Tutor?.Nome ?? string.Empty,
            Telefone = animal.Tutor?.Telefone,
            Endereco = new EnderecoResponseDto
            {
                Cep = animal.Tutor?.Endereco?.Cep ?? string.Empty,
                Logradouro = animal.Tutor?.Endereco?.Logradouro ?? string.Empty,
                Numero = animal.Tutor?.Endereco?.Numero ?? string.Empty,
                Bairro = animal.Tutor?.Endereco?.Bairro ?? string.Empty,
                Cidade = animal.Tutor?.Endereco?.Cidade ?? string.Empty,
                Uf = animal.Tutor?.Endereco?.Uf ?? string.Empty,
            },
        },
    };
}
