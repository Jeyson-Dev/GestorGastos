using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class GestorGastosDbContext : DbContext
    {
        public GestorGastosDbContext(DbContextOptions<GestorGastosDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Presupuesto> Presupuestos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // En vez de configurar todo aquí mismo, EF Core busca automáticamente
            // todas las clases que implementan IEntityTypeConfiguration<T> en este ensamblado
            // y las aplica. Así cada entidad tiene su configuración en su propio archivo.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestorGastosDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
