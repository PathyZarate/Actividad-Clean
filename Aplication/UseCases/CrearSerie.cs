using System;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearSerie
    {
        private readonly ISerie _serie;

        public CrearSerie(ISerie serie)
        {
            _serie = serie;
        }

        public async Task EjecutarAsync(Serie serie)
        {
            ValidarSerie(serie);
            await _serie.Crear(serie);
        }

        private void ValidarSerie(Serie serie)
        {
            if (serie.NumeroSerie <= 0)
            {
                throw new ArgumentException("El número de serie debe ser mayor que cero.");
            }

            if (serie.ProductoId <= 0)
            {
                throw new ArgumentException("El ID del producto es obligatorio.");
            }

            // Opcional: validar que Producto no sea null si viene cargado
            // if (serie.Producto == null)
            // {
            //     throw new ArgumentException("El producto asociado no puede ser nulo.");
            // }
        }
    }
}