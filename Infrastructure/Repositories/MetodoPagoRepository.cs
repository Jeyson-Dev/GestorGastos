using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class MetodoPagoRepository : IMetodoPagoRepository
    {
        private readonly GestorGastosDbContext _context;

        public MetodoPagoRepository(GestorGastosDbContext context)
        {
            _context = context;
        }
    }
}
