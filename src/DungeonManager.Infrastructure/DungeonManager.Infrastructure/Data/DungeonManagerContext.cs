using DungeonManager.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DungeonManager.Infrastructure.Data
{
    public class DungeonManagerContext : DbContext
    {
        public DungeonManagerContext(DbContextOptions<DungeonManagerContext> options) : base(options)
        {
        }

        public DbSet<Personagem> Personagens { get; set; }
        public DbSet<Efeito> Efeitos { get; set; }
        public DbSet<Condicao> Condicoes { get; set; }
        public DbSet<Combate> Combates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade Personagem
            modelBuilder.Entity<Personagem>(entity =>
            {
                entity.HasKey(p => p.IdPersonagem);
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Classe).HasMaxLength(50);
                entity.Property(p => p.Imagem).HasMaxLength(200);
                entity.Property(p => p.Descricao).HasMaxLength(500);
                entity.Property(p => p.FilePath).HasMaxLength(200);
                entity.HasIndex(p => p.Nome);
            });

            // Configuração da entidade Efeito
            modelBuilder.Entity<Efeito>(entity =>
            {
                entity.HasKey(e => e.IdEfeito);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AtributoAfetado).HasMaxLength(50);
                entity.Property(e => e.FilePath).HasMaxLength(200);
            });

            // Configuração da entidade Condicao
            modelBuilder.Entity<Condicao>(entity =>
            {
                entity.HasKey(c => c.IdCondicao);
                entity.HasOne(c => c.Efeito)
                      .WithMany()
                      .HasForeignKey(c => c.Efeito.IdEfeito)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração da entidade Combate
            modelBuilder.Entity<Combate>(entity =>
            {
                entity.HasKey(c => c.IdCombate);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
                entity.HasMany(c => c.Personagens)
                      .WithMany()
                      .UsingEntity(j => j.ToTable("CombatePersonagens"));
                entity.HasOne(c => c.UltimoDaRodada)
                      .WithMany()
                      .HasForeignKey("UltimoDaRodadaId")
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed data para efeitos básicos
            modelBuilder.Entity<Efeito>().HasData(
                new Efeito
                {
                    IdEfeito = 1,
                    Nome = "Bênção",
                    DuracaoPadrao = 1,
                    IsPositivo = true,
                    AtributoAfetado = "CA",
                    IsContinuo = false
                },
                new Efeito
                {
                    IdEfeito = 2,
                    Nome = "Maldição",
                    DuracaoPadrao = 1,
                    IsPositivo = false,
                    AtributoAfetado = "CA",
                    IsContinuo = false
                },
                new Efeito
                {
                    IdEfeito = 3,
                    Nome = "Regeneração",
                    DuracaoPadrao = 3,
                    IsPositivo = true,
                    AtributoAfetado = "HP Atual",
                    IsContinuo = true
                },
                new Efeito
                {
                    IdEfeito = 4,
                    Nome = "Veneno",
                    DuracaoPadrao = 3,
                    IsPositivo = false,
                    AtributoAfetado = "HP Atual",
                    IsContinuo = true
                }
            );
        }
    }
}