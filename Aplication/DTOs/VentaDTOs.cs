using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.DTOs
{
    public class VentaDTOs
    {
        public DateTime FechaVenta { get; set; }
        public decimal MontoTotal { get; set; }
        public int VendedorId { get; set; }
        public Vendedor? Vendedor { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int SerieId { get; set; }
        public Serie? Serie { get; set; }
    }
}
