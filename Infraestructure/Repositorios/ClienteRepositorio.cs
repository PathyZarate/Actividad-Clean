using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class ClienteRepositorio : ICliente
    {
        private readonly AppDbContext _appDbContext;

        public ClienteRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Cliente cliente)
        {
            _appDbContext.Entry(cliente).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Cliente>> All()
        {
            return await _appDbContext.cliente
                .Include(c => c.Persona) // Opcional: incluye la Persona relacionada
                .ToListAsync();
        }

        public async Task Crear(Cliente cliente)
        {
            _appDbContext.cliente.Add(cliente);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Cliente?> ObtenerId(int id)
        {
            return await _appDbContext.cliente
                .Include(c => c.Persona) // Opcional: si necesitas la Persona al obtener por ID
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}