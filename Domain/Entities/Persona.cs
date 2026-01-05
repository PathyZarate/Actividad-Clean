using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public int Telefono { get; set; }
        public string? Ci { get; set; }
        public ICollection<Cliente> Clientes { get; set; }= new List<Cliente>();
    }
}
