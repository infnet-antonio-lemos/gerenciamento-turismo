using Microsoft.EntityFrameworkCore;
using gerenciamento_turismo.Models;

namespace gerenciamento_turismo.Data
{
    public class GerenciamentoTurismoContext : DbContext
    {
        public GerenciamentoTurismoContext(DbContextOptions<GerenciamentoTurismoContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Destino> Destinos { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar soft delete global query filters - filtra apenas se DeletedAt é null
            modelBuilder.Entity<Cliente>().HasQueryFilter(e => e.DeletedAt == null);
            modelBuilder.Entity<Destino>().HasQueryFilter(e => e.DeletedAt == null);
            modelBuilder.Entity<PacoteTuristico>().HasQueryFilter(e => e.DeletedAt == null);
            modelBuilder.Entity<Reserva>().HasQueryFilter(e => e.DeletedAt == null);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(150);
                
                entity.HasMany(c => c.Reservas)
                    .WithOne(r => r.Cliente)
                    .HasForeignKey(r => r.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Destino>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Cidade)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Pais)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<PacoteTuristico>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(e => e.Preco)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");
                entity.Property(e => e.DataInicio)
                    .IsRequired();
                entity.Property(e => e.CapacidadeMaxima)
                    .IsRequired();

                entity.HasMany(p => p.Reservas)
                    .WithOne(r => r.PacoteTuristico)
                    .HasForeignKey(r => r.PacoteTuristicoId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(p => p.Destinos)
                    .WithMany()
                    .UsingEntity(
                        "PacoteDestino",
                        l => l.HasOne(typeof(Destino)).WithMany().HasForeignKey("DestinosId"),
                        r => r.HasOne(typeof(PacoteTuristico)).WithMany().HasForeignKey("PacotesTuristicosId"),
                        j => j.HasKey("PacotesTuristicosId", "DestinosId"));
            });

            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DataReserva)
                    .IsRequired();
                entity.Property(e => e.ClienteId)
                    .IsRequired();
                entity.Property(e => e.PacoteTuristicoId)
                    .IsRequired();
            });

            SeedData(modelBuilder);
        }

        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries().Where(e => e.Entity is ISoftDelete && e.State == EntityState.Deleted))
            {
                entry.State = EntityState.Modified;
                var entity = (ISoftDelete)entry.Entity;
                entity.DeletedAt = DateTime.Now;
            }

            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries().Where(e => e.Entity is ISoftDelete && e.State == EntityState.Deleted))
            {
                entry.State = EntityState.Modified;
                var entity = (ISoftDelete)entry.Entity;
                entity.DeletedAt = DateTime.Now;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Destino>().HasData(
                new Destino { Id = 1, Cidade = "Rio de Janeiro", Pais = "Brasil" },
                new Destino { Id = 2, Cidade = "São Paulo", Pais = "Brasil" },
                new Destino { Id = 3, Cidade = "Paris", Pais = "França" },
                new Destino { Id = 4, Cidade = "Londres", Pais = "Reino Unido" },
                new Destino { Id = 5, Cidade = "Nova York", Pais = "Estados Unidos" }
            );

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, Nome = "João Silva", Email = "joao@email.com" },
                new Cliente { Id = 2, Nome = "Maria Santos", Email = "maria@email.com" },
                new Cliente { Id = 3, Nome = "Pedro Oliveira", Email = "pedro@email.com" }
            );

            // Seed PacotesTuristicos - usando datas fixas para evitar problemas com DateTime.Now
            modelBuilder.Entity<PacoteTuristico>().HasData(
                new PacoteTuristico 
                { 
                    Id = 1, 
                    Titulo = "Pacote Rio de Janeiro - 5 dias", 
                    DataInicio = new DateTime(2025, 3, 15), 
                    CapacidadeMaxima = 20, 
                    Preco = 1500.00m 
                },
                new PacoteTuristico 
                { 
                    Id = 2, 
                    Titulo = "Pacote Europa - 15 dias", 
                    DataInicio = new DateTime(2025, 4, 10), 
                    CapacidadeMaxima = 15, 
                    Preco = 8500.00m 
                },
                new PacoteTuristico 
                { 
                    Id = 3, 
                    Titulo = "Pacote São Paulo - 3 dias", 
                    DataInicio = new DateTime(2025, 3, 25), 
                    CapacidadeMaxima = 25, 
                    Preco = 800.00m 
                }
            );
        }
    }
}