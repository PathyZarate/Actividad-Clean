using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IVenta
    {
        Task<IEnumerable<Venta>> All();
        Task<Venta?> ObtenerId(int id);
        Task Crear (Venta venta);
        Task Actualizar (Venta venta);
    }
}
