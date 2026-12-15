using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class PresupuestoRepository : IPresupuestoRepository
    {
        private readonly GestorGastosDbContext _context;

        public PresupuestoRepository(GestorGastosDbContext context)
        {
            _context = context;
        }
    }
}
