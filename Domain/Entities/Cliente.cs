using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaCompra { get; set; }
        public int PersonaId { get; set; }
        public Persona Persona { get; set; } = new Persona();
    }
}
