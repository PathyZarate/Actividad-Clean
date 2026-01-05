using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Serie
    {
        public int Id { get; set; }
        public int NumeroSerie { get; set; }
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = new Producto();
    }
}
