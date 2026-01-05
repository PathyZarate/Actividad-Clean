using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ICliente
    {
        Task<IEnumerable<Cliente>> All();
        Task<Cliente?> ObtenerId(int id);
        Task Crear (Cliente cliente);
        Task Actualizar (Cliente cliente);
    }
}
