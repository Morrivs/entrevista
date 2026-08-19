using ApiVideojuegos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ApiVideojuegos.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Videojuego> Videojuegos => Set<Videojuego>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Videojuego>(builder =>
            {
                builder.HasKey(v => v.Id);

                builder.Property(v => v.Titulo)
                    .IsRequired()
                    .HasMaxLength(150);

                builder.Property(v => v.Plataforma)
                    .IsRequired()
                    .HasMaxLength(50);

                builder.Property(v => v.Genero)
                    .HasMaxLength(50);

                builder.Property(v => v.Precio)
                    .HasPrecision(18, 2);

                builder.HasQueryFilter(v => !v.IsDeleted);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
