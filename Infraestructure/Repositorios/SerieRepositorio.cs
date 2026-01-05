using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class SerieRepositorio : ISerie
    {
        private readonly AppDbContext _appDbContext;

        public SerieRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Serie serie)
        {
            _appDbContext.Entry(serie).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Serie>> All()
        {
            return await _appDbContext.serie
                .Include(s => s.Producto) // Opcional: incluye el producto relacionado
                .ToListAsync();
        }

        public async Task Crear(Serie serie)
        {
            _appDbContext.serie.Add(serie);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Serie?> ObtenerId(int id)
        {
            return await _appDbContext.serie
                .Include(s => s.Producto)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}