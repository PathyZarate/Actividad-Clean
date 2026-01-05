using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IPersona
    {
        Task<IEnumerable<Persona>> All();
        Task<Persona?> ObtenerId(int id);
        Task Crear (Persona persona);
        Task Actualizar (Persona persona);
    }
}
