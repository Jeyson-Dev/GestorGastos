using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class MetodoPago
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public string? Icono { get; private set; } // opcional (2.4), por eso el "?"

        public int UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; } = null!;

        public ICollection<Gasto> Gastos { get; private set; } = new List<Gasto>();

        private MetodoPago() { } // EF Core

        public MetodoPago(string nombre, int usuarioId, string? icono = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del método de pago es obligatorio");

            Nombre = nombre;
            UsuarioId = usuarioId;
            Icono = icono;
        }

        public void CambiarNombre(string nuevoNombre)
        {
            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nombre del método de pago es obligatorio");
            Nombre = nuevoNombre;
        }

        public void CambiarIcono(string? nuevoIcono) => Icono = nuevoIcono;
    }
}
