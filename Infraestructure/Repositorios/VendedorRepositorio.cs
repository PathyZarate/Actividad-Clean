using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class VendedorRepositorio : IVendedor
    {
        private readonly AppDbContext _appDbContext;

        public VendedorRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Vendedor vendedor)
        {
            _appDbContext.Entry(vendedor).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Vendedor>> All()
        {
            return await _appDbContext.vendedor
                .Include(v => v.Persona) // Opcional: carga la Persona relacionada
                .ToListAsync();
        }

        public async Task Crear(Vendedor vendedor)
        {
            _appDbContext.vendedor.Add(vendedor);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Vendedor?> ObtenerId(int id)
        {
            return await _appDbContext.vendedor
                .Include(v => v.Persona)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}