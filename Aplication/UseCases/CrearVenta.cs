using System;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearVenta
    {
        private readonly IVenta _venta;

        public CrearVenta(IVenta venta)
        {
            _venta = venta;
        }

        public async Task EjecutarAsync(Venta venta)
        {
            ValidarVenta(venta);
            await _venta.Crear(venta);
        }

        private void ValidarVenta(Venta venta)
        {
            if (venta.FechaVenta == default || venta.FechaVenta > DateTime.Now)
            {
                throw new ArgumentException("La fecha de venta debe ser válida y no futura.");
            }

            if (venta.MontoTotal <= 0)
            {
                throw new ArgumentException("El monto total de la venta debe ser mayor que cero.");
            }

            if (venta.VendedorId <= 0)
            {
                throw new ArgumentException("El ID del vendedor es obligatorio.");
            }

            if (venta.ClienteId <= 0)
            {
                throw new ArgumentException("El ID del cliente es obligatorio.");
            }

            if (venta.SerieId <= 0)
            {
                throw new ArgumentException("El ID de la serie es obligatorio.");
            }

            // Opcional: validar entidades de navegación si vienen cargadas
            // if (venta.Vendedor == null) throw new ArgumentException("Vendedor no puede ser nulo.");
            // if (venta.Cliente == null) throw new ArgumentException("Cliente no puede ser nulo.");
            // if (venta.Serie == null) throw new ArgumentException("Serie no puede ser nula.");
        }
    }
}