using System.Collections.Generic;
using ApiBanco.Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiBanco.Infraestructura.Data
{
    public class BancoDbContext : DbContext
    {
        public BancoDbContext(DbContextOptions<BancoDbContext> options) : base(options) { }

        public DbSet<Persona> Persona { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Cuenta> Cuenta { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Persona - Cliente (1:1)
            modelBuilder.Entity<Persona>()
                .HasOne(p => p.Cliente)
                .WithOne(c => c.Persona)
                .HasForeignKey<Cliente>(c => c.Id_Persona)
                .OnDelete(DeleteBehavior.Cascade);

            // Cliente - Cuentas (1:N)
            modelBuilder.Entity<Cliente>()
                .HasMany(c => c.Cuentas)
                .WithOne(cu => cu.Cliente)
                .HasForeignKey(cu => cu.Id_Cliente)
                .OnDelete(DeleteBehavior.Cascade);

            // Cuenta - Movimientos (1:N)
            modelBuilder.Entity<Cuenta>()
                .HasMany(cu => cu.Movimientos)
                .WithOne(m => m.Cuenta)
                .HasForeignKey(m => m.Id_Cuenta)
                .OnDelete(DeleteBehavior.Cascade);
        }



    }
}
