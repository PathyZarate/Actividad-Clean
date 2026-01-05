using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Vendedor
    {
        public int Id { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public DateTime FechaContratacion { get; set; }
        public int PersonaId { get; set; }
        public Persona Persona { get; set; } = new Persona();
    }
}
