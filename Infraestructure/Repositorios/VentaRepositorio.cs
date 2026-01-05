using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class VentaRepositorio : IVenta
    {
        private readonly AppDbContext _appDbContext;

        public VentaRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Venta venta)
        {
            _appDbContext.Entry(venta).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Venta>> All()
        {
            return await _appDbContext.venta
                .Include(v => v.Vendedor)
                .Include(v => v.Cliente)
                .Include(v => v.Serie)
                    .ThenInclude(s => s.Producto) // Opcional: producto dentro de la serie
                .ToListAsync();
        }

        public async Task Crear(Venta venta)
        {
            _appDbContext.venta.Add(venta);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Venta?> ObtenerId(int id)
        {
            return await _appDbContext.venta
                .Include(v => v.Vendedor)
                .Include(v => v.Cliente)
                .Include(v => v.Serie)
                    .ThenInclude(s => s.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}