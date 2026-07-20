using Microsoft.EntityFrameworkCore;
using PetShop.Domain;

namespace PetShop.Infrastructure.Data;

public class PetShopDbContext : DbContext
{
    public PetShopDbContext(DbContextOptions<PetShopDbContext> options) : base(options)
    {
    }

    public DbSet<Tutor> Tutores => Set<Tutor>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();
    public DbSet<Animal> Animais => Set<Animal>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tutor>(entity =>
        {
            entity.ToTable("Tutores");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Nome).HasMaxLength(150).IsRequired();
            entity.Property(t => t.Telefone).HasMaxLength(20);
        });

        modelBuilder.Entity<Endereco>(entity =>
        {
            entity.ToTable("Enderecos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Cep).HasColumnName("CEP").HasMaxLength(8).IsFixedLength().IsRequired();
            entity.Property(e => e.Logradouro).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Numero).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Bairro).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Cidade).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Uf).HasColumnName("UF").HasMaxLength(2).IsFixedLength().IsRequired();

            entity.HasOne(e => e.Tutor)
                  .WithOne(t => t.Endereco)
                  .HasForeignKey<Endereco>(e => e.TutorId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.TutorId).IsUnique();
        });

        modelBuilder.Entity<Animal>(entity =>
        {
            entity.ToTable("Animais");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nome).HasMaxLength(100).IsRequired();
            entity.Property(a => a.Peso).HasColumnType("decimal(5,2)").IsRequired();
            entity.Property(a => a.Foto).HasMaxLength(255);
            entity.Property(a => a.Especie).HasMaxLength(50).IsRequired();

            entity.HasOne(a => a.Tutor)
                  .WithMany(t => t.Animais)
                  .HasForeignKey(a => a.TutorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.NomeUsuario).HasMaxLength(50).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
            entity.Property(u => u.SenhaHash).HasMaxLength(255).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(20).IsRequired().HasDefaultValue("admin");

            entity.HasIndex(u => u.NomeUsuario).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasData(
                new Usuario
                {
                    Id = 1,
                    NomeUsuario = "admin",
                    Email = "admin@petshop.com",
                    SenhaHash = "$2a$11$Xi2rX3guzwd.V00WhOGZ/enwxK7heeW29A9ReiNmn5idQM8EJUx2G",
                    Role = "admin"
                },
                new Usuario
                {
                    Id = 2,
                    NomeUsuario = "carlosmateus",
                    Email = "carlosmateus@gmail.com",
                    SenhaHash = "$2a$11$/cZQI32AkjixWOwmZ544XuSWZbXGPvOTZtp7X9999MpyZytATXDWC",
                    Role = "admin"
                },
                new Usuario
                {
                    Id = 3,
                    NomeUsuario = "guilherme",
                    Email = "guilherme@escolar.com",
                    SenhaHash = "$2a$11$/fFaNoeLDjSycVpC6ACbP.DIfwDGNV2XxXd5mAP7D/vgqhx6Rscg2",
                    Role = "admin"
                },
                new Usuario
                {
                    Id = 4,
                    NomeUsuario = "luizfelipe",
                    Email = "luizfelipe@escolar.com",
                    SenhaHash = "$2a$11$3Ab2SYpq4dS6veJ0XgcGoOH.EGSK3ZakaiDubSfCkDKL/U122e0vu",
                    Role = "admin"
                },
                new Usuario
                {
                    Id = 5,
                    NomeUsuario = "igor",
                    Email = "igor@escolar.com.br",
                    SenhaHash = "$2a$11$yi2cJpV/1LuC18v/T4l3N.zsL.GQUnjo.2ABmc/CJnofC7bCty0Oa",
                    Role = "admin"
                });
        });
    }
}
