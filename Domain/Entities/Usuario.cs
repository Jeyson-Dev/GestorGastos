using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Usuario
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;

        // Colecciones de navegación: EF Core las usa para saber
        // "todo lo que le pertenece a este usuario". Se inicializan vacías
        // para que nunca te truene un NullReferenceException si las usas
        // antes de que EF Core las llene.
        public ICollection<Categoria> Categorias { get; private set; } = new List<Categoria>();
        public ICollection<MetodoPago> MetodosPago { get; private set; } = new List<MetodoPago>();
        public ICollection<Gasto> Gastos { get; private set; } = new List<Gasto>();
        public ICollection<Presupuesto> Presupuestos { get; private set; } = new List<Presupuesto>();

        private Usuario() { } // EF Core

        public Usuario(string nombre, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio");
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("La contraseña es obligatoria");

            Nombre = nombre;
            Email = email;
            PasswordHash = passwordHash;
        }

        // CU03: el usuario puede cambiar su nombre
        public void CambiarNombre(string nuevoNombre)
        {
            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nombre es obligatorio");
            Nombre = nuevoNombre;
        }

        // CU03: el usuario puede cambiar su contraseña.
        // Nota: aquí recibes el HASH ya calculado, no la contraseña plana.
        // El cálculo del hash (con IPasswordHasher) pasa en la capa Application,
        // no aquí — Domain no debe saber CÓMO se hashea, solo que se guarda un hash.
        public void CambiarPassword(string nuevoPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(nuevoPasswordHash))
                throw new ArgumentException("La contraseña es obligatoria");
            PasswordHash = nuevoPasswordHash;
        }
    }
}
