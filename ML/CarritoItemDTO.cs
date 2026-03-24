using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class CarritoItemDTO
    {
        [Required(ErrorMessage = "El IdProducto es requerido")]        
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]        
        public int Cantidad { get; set; }
    }
}
