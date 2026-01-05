using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ISerie
    {
        Task<IEnumerable<Serie>> All();
        Task<Serie?> ObtenerId(int id);
        Task Crear (Serie serie);
        Task Actualizar (Serie serie);
    }
}
