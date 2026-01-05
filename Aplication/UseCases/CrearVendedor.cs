using System;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearVendedor
    {
        private readonly IVendedor _vendedor;

        public CrearVendedor(IVendedor vendedor)
        {
            _vendedor = vendedor;
        }

        public async Task EjecutarAsync(Vendedor vendedor)
        {
            ValidarVendedor(vendedor);
            await _vendedor.Crear(vendedor);
        }

        private void ValidarVendedor(Vendedor vendedor)
        {
            if (string.IsNullOrWhiteSpace(vendedor.Sucursal))
            {
                throw new ArgumentException("La sucursal del vendedor no puede estar vacía.");
            }

            if (vendedor.FechaContratacion == default || vendedor.FechaContratacion > DateTime.Now)
            {
                throw new ArgumentException("La fecha de contratación debe ser válida y no futura.");
            }

            if (vendedor.PersonaId <= 0)
            {
                throw new ArgumentException("El ID de la persona es obligatorio.");
            }

            // Opcional: validar Persona si viene cargada
            // if (vendedor.Persona == null)
            // {
            //     throw new ArgumentException("La persona asociada no puede ser nula.");
            // }
        }
    }
}