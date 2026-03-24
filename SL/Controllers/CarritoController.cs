using Microsoft.AspNetCore.Mvc;
using ML;

namespace SL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarritoController : ControllerBase
    {
        [HttpGet]
        public IActionResult ObtenerCarrito()
        {
            ML.Result result = BL.Carrito.GetCarrito();

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpPost]
        public IActionResult AgregarProducto([FromBody] CarritoItemDTO dto)
        {
            ML.Result result = BL.Carrito.Add(dto);

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpPatch("{idProducto:int}")]
        public IActionResult ActualizarCantidad(int idProducto, [FromQuery] int cantidad)
        {
            ML.Result result = BL.Carrito.UpdateCantidad(idProducto, cantidad);

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpDelete("{idProducto:int}")]
        public IActionResult EliminarProducto(int idProducto)
        {
            ML.Result result = BL.Carrito.EliminarProducto(idProducto);

            if (!result.Correct)
                return NotFound(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpDelete("vaciar")]
        public IActionResult VaciarCarrito()
        {
            ML.Result result = BL.Carrito.VaciarCarrito();

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpGet("pago")]
        public IActionResult PrepararPago()
        {
            ML.Result result = BL.Carrito.PrepararPago();

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }
    }
}
