using System;
using ENVIORAPIDOAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ENVIORAPIDOAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; } = default!;
        public DbSet<Envio> Envios { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Envio>()
                        .OwnsOne(e => e.Frete);

            base.OnModelCreating(modelBuilder);
        }
    }
}
