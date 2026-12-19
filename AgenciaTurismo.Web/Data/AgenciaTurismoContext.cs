using AgenciaTurismo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Data;

public class AgenciaTurismoContext : DbContext
{
    public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<PaisDestino> PaisesDestino => Set<PaisDestino>();
    public DbSet<CidadeDestino> CidadesDestino => Set<CidadeDestino>();
    public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // País 1 : N Cidade
        modelBuilder.Entity<CidadeDestino>()
            .HasOne(c => c.PaisDestino)
            .WithMany(p => p.Cidades)
            .HasForeignKey(c => c.PaisDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Pacote N : N Cidade (tabela intermediária PacoteDestino)
        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos)
            .WithMany(c => c.Pacotes)
            .UsingEntity(j =>
            {
                j.ToTable("PacoteDestino");
                j.HasData(
                    new { PacotesId = 1, DestinosId = 1 },
                    new { PacotesId = 1, DestinosId = 2 },
                    new { PacotesId = 2, DestinosId = 3 },
                    new { PacotesId = 2, DestinosId = 4 },
                    new { PacotesId = 3, DestinosId = 5 },
                    new { PacotesId = 4, DestinosId = 1 });
            });

        // Cliente 1 : N Reserva
        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);

        // Pacote 1 : N Reserva
        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico)
            .WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId);

        // Regra: o mesmo cliente não reserva o mesmo pacote (mesma data) duas vezes
        modelBuilder.Entity<Reserva>()
            .HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId })
            .IsUnique();

        // Dados iniciais
        modelBuilder.Entity<PaisDestino>().HasData(
            new PaisDestino { Id = 1, Nome = "Brasil" },
            new PaisDestino { Id = 2, Nome = "Portugal" },
            new PaisDestino { Id = 3, Nome = "Argentina" });

        modelBuilder.Entity<CidadeDestino>().HasData(
            new CidadeDestino { Id = 1, Nome = "Rio de Janeiro", PaisDestinoId = 1 },
            new CidadeDestino { Id = 2, Nome = "Paraty", PaisDestinoId = 1 },
            new CidadeDestino { Id = 3, Nome = "Lisboa", PaisDestinoId = 2 },
            new CidadeDestino { Id = 4, Nome = "Porto", PaisDestinoId = 2 },
            new CidadeDestino { Id = 5, Nome = "Buenos Aires", PaisDestinoId = 3 });

        modelBuilder.Entity<PacoteTuristico>().HasData(
            new PacoteTuristico { Id = 1, Titulo = "Costa Verde", DataInicio = new DateTime(2027, 2, 10), NumeroDiarias = 5, CapacidadeMaxima = 10, Preco = 450m },
            new PacoteTuristico { Id = 2, Titulo = "Portugal Clássico", DataInicio = new DateTime(2027, 5, 3), NumeroDiarias = 8, CapacidadeMaxima = 20, Preco = 890m },
            new PacoteTuristico { Id = 3, Titulo = "Tango em Buenos Aires", DataInicio = new DateTime(2027, 3, 15), NumeroDiarias = 4, CapacidadeMaxima = 2, Preco = 380m },
            new PacoteTuristico { Id = 4, Titulo = "Réveillon no Rio", DataInicio = new DateTime(2025, 12, 28), NumeroDiarias = 4, CapacidadeMaxima = 30, Preco = 700m });

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nome = "Ana Souza", Email = "ana@exemplo.com" },
            new Cliente { Id = 2, Nome = "Bruno Lima", Email = "bruno@exemplo.com" },
            new Cliente { Id = 3, Nome = "Carla Mendes", Email = "carla@exemplo.com" });

        modelBuilder.Entity<Reserva>().HasData(
            new Reserva { Id = 1, ClienteId = 1, PacoteTuristicoId = 3, DataReserva = new DateTime(2026, 12, 1), Observacao = "Quarto com vista" });
    }
}