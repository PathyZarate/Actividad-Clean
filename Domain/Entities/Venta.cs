using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime FechaVenta { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotal { get; set; }
        public int VendedorId { get; set; }
        public Vendedor Vendedor { get; set; } = new Vendedor();
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = new Cliente();
        public int SerieId { get; set; }
        public Serie Serie { get; set; } = new Serie();
    }
}
