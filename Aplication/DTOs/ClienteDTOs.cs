using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Aplication.DTOs
{
    public class ClienteDTOs
    {
        public string? Direccion { get; set; }
        public DateTime FechaCompra { get; set; }
        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }
    }
}
