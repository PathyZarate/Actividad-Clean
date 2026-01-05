using System;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearCliente
    {
        private readonly ICliente _cliente;

        public CrearCliente(ICliente cliente)
        {
            _cliente = cliente;
        }

        public async Task EjecutarAsync(Cliente cliente)
        {
            ValidarCliente(cliente);
            await _cliente.Crear(cliente);
        }

        private void ValidarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Direccion))
            {
                throw new ArgumentException("La dirección del cliente no puede estar vacía.");
            }

            if (cliente.FechaCompra == default || cliente.FechaCompra > DateTime.Now)
            {
                throw new ArgumentException("La fecha de compra debe ser válida y no futura.");
            }

            if (cliente.PersonaId <= 0)
            {
                throw new ArgumentException("El ID de la persona es obligatorio.");
            }

            // Opcional: validar que Persona no sea null si ya viene cargada
            // if (cliente.Persona == null)
            // {
            //     throw new ArgumentException("La persona asociada no puede ser nula.");
            // }
        }
    }
}