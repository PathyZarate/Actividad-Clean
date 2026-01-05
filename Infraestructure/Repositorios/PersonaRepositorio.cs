using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositorios
{
    public class PersonaRepositorio : IPersona
    {
        private readonly AppDbContext _appDbContext;

        public PersonaRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Persona persona)
        {
            _appDbContext.Entry(persona).State = EntityState.Modified;
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Persona>> All()
        {
            return await _appDbContext.persona
                .Include(p => p.Clientes)   // Opcional: carga clientes relacionados
                                            // .Include(p => p.Vendedores) // Descomenta si tienes navegación a Vendedores
                .ToListAsync();
        }

        public async Task Crear(Persona persona)
        {
            _appDbContext.persona.Add(persona);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Persona?> ObtenerId(int id)
        {
            return await _appDbContext.persona
                .Include(p => p.Clientes)
                // .Include(p => p.Vendedores)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}