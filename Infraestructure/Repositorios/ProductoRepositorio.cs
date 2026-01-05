using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class ProductoRepositorio : IProducto
    {
        private readonly AppDbContext _appDbContext;

        public ProductoRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Producto producto)
        {
            _appDbContext.Entry(producto).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Producto>> All()
        {
            return await _appDbContext.producto.ToListAsync(); // Sin Include (no tiene navegaciones obligatorias)
        }

        public async Task Crear(Producto producto)
        {
            _appDbContext.producto.Add(producto);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Producto?> ObtenerId(int id)
        {
            return await _appDbContext.producto.FindAsync(id); // ✅ FindAsync es eficiente (sin Include)
        }
    }
}