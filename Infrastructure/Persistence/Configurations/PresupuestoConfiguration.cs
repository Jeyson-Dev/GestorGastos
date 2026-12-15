using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class PresupuestoConfiguration : IEntityTypeConfiguration<Presupuesto>
    {
        public void Configure(EntityTypeBuilder<Presupuesto> builder)
        {
            builder.ToTable("Presupuestos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Mes)
                .IsRequired();

            builder.Property(p => p.Anio)
                .IsRequired();

            builder.Property(p => p.MontoLimite)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.Usuario)
                .WithMany(u => u.Presupuestos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Categoria)
                .WithMany() // Categoria no tiene una colección "Presupuestos" navegable, y está bien así
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Regla de negocio: no puede haber dos presupuestos para
            // la misma categoría en el mismo mes/año del mismo usuario.
            builder.HasIndex(p => new { p.UsuarioId, p.CategoriaId, p.Mes, p.Anio })
                .IsUnique();
        }
    }
}
