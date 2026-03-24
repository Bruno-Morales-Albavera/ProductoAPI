using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Carrito
    {
        public int IdProducto { get; set; }
        public string? Titulo { get; set; }
        public double? Precio { get; set; }
        public int Cantidad { get; set; }
        public double? Subtotal => Precio * Cantidad;
    }
}
