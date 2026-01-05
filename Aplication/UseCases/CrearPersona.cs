using System;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;

namespace Aplication.UseCases
{
    public class CrearPersona
    {
        private readonly IPersona _persona;

        public CrearPersona(IPersona persona)
        {
            _persona = persona;
        }

        public async Task EjecutarAsync(Persona persona)
        {
            ValidarPersona(persona);
            await _persona.Crear(persona);
        }

        private void ValidarPersona(Persona persona)
        {
            if (string.IsNullOrWhiteSpace(persona.Nombre))
            {
                throw new ArgumentException("El nombre de la persona no puede estar vacío.");
            }

            if (string.IsNullOrWhiteSpace(persona.Apellido))
            {
                throw new ArgumentException("El apellido de la persona no puede estar vacío.");
            }

            if (persona.Telefono <= 0)
            {
                throw new ArgumentException("El número de teléfono debe ser válido.");
            }

            // Opcional: validar CI si es obligatorio en tu regla de negocio
            // if (string.IsNullOrWhiteSpace(persona.Ci))
            // {
            //     throw new ArgumentException("El CI es obligatorio.");
            // }
        }
    }
}