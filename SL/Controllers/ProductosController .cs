using Microsoft.AspNetCore.Mvc;

namespace SL.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductosController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            ML.Result result = BL.Producto.GetAll();

            if (!result.Correct)
                return BadRequest(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            ML.Result result = BL.Producto.GetById(id);

            if (!result.Correct)
                return NotFound(new { mensaje = result.ErrorMessage });

            return Ok(result);
        }

        [HttpGet("categorias")]
        public IActionResult GetCategorias()
        {
            ML.Result result = BL.Categoria.GetAll();

            if (!result.Correct)
                return BadRequest(result.ErrorMessage);

            return Ok(result);
        }

        [HttpGet("categoria/{categoria}")]
        public IActionResult GetByCategoria(string categoria)
        {
            ML.Result result = BL.Categoria.GetByCategoria(categoria);

            if (!result.Correct)
                return NotFound(result.ErrorMessage);

            return Ok(result);
        }
    }
}
