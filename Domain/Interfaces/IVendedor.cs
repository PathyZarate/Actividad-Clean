using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IVendedor
    {
        Task<IEnumerable<Vendedor>> All();
        Task<Vendedor?> ObtenerId(int id);
        Task Crear (Vendedor vendedor);
        Task Actualizar (Vendedor vendedor);
    }
}
