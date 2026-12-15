using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class GastoConfiguration : IEntityTypeConfiguration<Gasto>
    {
        public void Configure(EntityTypeBuilder<Gasto> builder)
        {
            builder.ToTable("Gastos");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Monto)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // evita redondeos raros con dinero

            builder.Property(g => g.Fecha)
                .IsRequired();

            builder.Property(g => g.Descripcion)
                .HasMaxLength(300); // opcional, sin IsRequired()

            // Relación con Usuario (dueño del gasto)
            builder.HasOne(g => g.Usuario)
                .WithMany(u => u.Gastos)
                .HasForeignKey(g => g.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Las relaciones con Categoria y MetodoPago YA se declararon
            // desde CategoriaConfiguration y MetodoPagoConfiguration (HasMany).
            // No hace falta repetirlas aquí — EF Core ya las conoce.
        }
    }
}
