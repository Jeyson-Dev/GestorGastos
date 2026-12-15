using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Presupuesto
    {
        public int Id { get; private set; }
        public int Mes { get; private set; }
        public int Anio { get; private set; }
        public decimal MontoLimite { get; private set; }

        public int CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; } = null!;

        public int UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; } = null!;

        private Presupuesto() { } // EF Core

        public Presupuesto(int mes, int anio, decimal montoLimite, int categoriaId, int usuarioId)
        {
            if (mes < 1 || mes > 12)
                throw new ArgumentException("El mes debe estar entre 1 y 12");
            if (anio < 2000)
                throw new ArgumentException("El año no es válido");
            if (montoLimite <= 0)
                throw new ArgumentException("El monto límite debe ser positivo");

            Mes = mes;
            Anio = anio;
            MontoLimite = montoLimite;
            CategoriaId = categoriaId;
            UsuarioId = usuarioId;
        }

        public void ActualizarLimite(decimal nuevoMontoLimite)
        {
            if (nuevoMontoLimite <= 0)
                throw new ArgumentException("El monto límite debe ser positivo");
            MontoLimite = nuevoMontoLimite;
        }
    }
}
