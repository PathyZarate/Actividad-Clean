using System;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearProducto
    {
        private readonly IProducto _producto;

        public CrearProducto(IProducto producto)
        {
            _producto = producto;
        }

        public async Task EjecutarAsync(Producto producto)
        {
            ValidarProducto(producto);
            await _producto.Crear(producto);
        }

        private void ValidarProducto(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Modelo))
            {
                throw new ArgumentException("El modelo del producto no puede estar vacío.");
            }

            if (string.IsNullOrWhiteSpace(producto.Descripcion))
            {
                throw new ArgumentException("La descripción del producto no puede estar vacía.");
            }

            if (producto.Precio <= 0)
            {
                throw new ArgumentException("El precio del producto debe ser mayor que cero.");
            }
        }
    }
}