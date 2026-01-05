using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Aplication.DTOs
{
    public class SerieDTOs
    {
        public int NumeroSerie { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
    }
}
