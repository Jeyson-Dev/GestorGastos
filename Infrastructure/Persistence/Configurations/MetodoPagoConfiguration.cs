using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class MetodoPagoConfiguration : IEntityTypeConfiguration<MetodoPago>
    {
        public void Configure(EntityTypeBuilder<MetodoPago> builder)
        {
            builder.ToTable("MetodosPago");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.Icono)
                .HasMaxLength(50); // sin IsRequired() porque es opcional (string?)

            builder.HasOne(m => m.Usuario)
                .WithMany(u => u.MetodosPago)
                .HasForeignKey(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(m => m.Gastos)
                .WithOne(g => g.MetodoPago)
                .HasForeignKey(g => g.MetodoPagoId)
                .OnDelete(DeleteBehavior.Restrict); // no eliminar método de pago con gastos asociados
        }
    }
}
