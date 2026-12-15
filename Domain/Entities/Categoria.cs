using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Categoria
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public bool Activo { get; private set; }
        public int UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; } = null!;

        public ICollection<Gasto> Gastos { get; private set; } = new List<Gasto>();

        private Categoria() { } // EF Core

        public Categoria(string nombre, int usuarioId)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio");

            Nombre = nombre;
            UsuarioId = usuarioId;
            Activo = true; // nace activa por defecto
        }

        public void CambiarNombre(string nuevoNombre)
        {
            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio");
            Nombre = nuevoNombre;
        }

        public void Desactivar() => Activo = false;
        public void Activar() => Activo = true;
    }
}
