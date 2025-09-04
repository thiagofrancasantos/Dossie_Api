using ApiDossie.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApiDossie.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Funcionario> Funcionarios { get; set; }
    public DbSet<Documento> Documentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração para armazenar o enum StatusFuncionario como string no banco
        modelBuilder.Entity<Funcionario>()
            .Property(f => f.Status)
            .HasConversion(
                v => v.ToString(), // Converte enum para string ao salvar
                v => Enum.Parse<StatusFuncionario>(v)); // Converte string para enum ao ler

        // Outras configurações, se houver
    }
}

