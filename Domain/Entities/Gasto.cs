using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Gasto
    {
        public int Id { get; private set; }
        public decimal Monto { get; private set; }
        public DateTime Fecha { get; private set; }
        public string? Descripcion { get; private set; } // opcional según CU06

        public int CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; } = null!;

        public int MetodoPagoId { get; private set; }
        public MetodoPago MetodoPago { get; private set; } = null!;

        public int UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; } = null!;

        private Gasto() { } // EF Core

        public Gasto(decimal monto, DateTime fecha, int categoriaId, int metodoPagoId,
                     int usuarioId, string? descripcion = null)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser positivo"); // CU06
            if (fecha > DateTime.Now)
                throw new ArgumentException("La fecha no puede ser futura"); // "fecha válida"

            Monto = monto;
            Fecha = fecha;
            CategoriaId = categoriaId;
            MetodoPagoId = metodoPagoId;
            UsuarioId = usuarioId;
            Descripcion = descripcion;
        }

        public void Actualizar(decimal monto, DateTime fecha, int categoriaId,
                                int metodoPagoId, string? descripcion)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser positivo");
            if (fecha > DateTime.Now)
                throw new ArgumentException("La fecha no puede ser futura");

            Monto = monto;
            Fecha = fecha;
            CategoriaId = categoriaId;
            MetodoPagoId = metodoPagoId;
            Descripcion = descripcion;
        }

        public void CambiarCategoria(int nuevaCategoriaId)
        {
            CategoriaId = nuevaCategoriaId;
        }
    }
}
