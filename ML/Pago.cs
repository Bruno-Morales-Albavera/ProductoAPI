using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Pago
    {
        public List<Carrito>? Items { get; set; }
        public int TotalItems { get; set; }
        public double? Subtotal { get; set; }
        public double? Impuestos { get; set; }
        public double? Total { get; set; }
        public string? Moneda { get; set; }
        public DateTime FechaPago { get; set; }
    }
}
