using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Aplication.DTOs
{
    public class VendedorDTOs
    {
        public string? Sucursal { get; set; }
        public DateTime FechaContratacion { get; set; }
        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }
    }
}
