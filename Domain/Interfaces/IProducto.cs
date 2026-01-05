using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IProducto
    {
        Task<IEnumerable<Producto>> All();
        Task<Producto?> ObtenerId(int id);
        Task Crear (Producto producto);
        Task Actualizar (Producto producto);
    }
}
