using System.Text.Json;
using DL;
using ML;
namespace BL
{
    public class Producto
    {
        public static  ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                string? json = DL.Producto.ObtenerRespuesta("products").ToString();

                List<ProductDTO>? queryResult = JsonSerializer.Deserialize<List<ProductDTO>>(json);

                result.Objects = new List<object>();

                if (queryResult != null && queryResult.Count > 0)
                {
                    foreach (ProductDTO obj in queryResult)
                    {
                        ML.Producto producto = new ML.Producto();
                        producto.IdProducto = obj.Id;
                        producto.Titulo = obj.Title;
                        producto.Precio = obj.Price;
                        producto.Descripcion = obj.Description;
                        producto.Categoria = obj.Category;
                        producto.Imagen = obj.Image;
                        producto.Calificacion = obj.Rating.Rate;
                        producto.TotalVotos = obj.Rating.Count;

                        result.Objects.Add(producto);
                    }

                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron productos";
                }
            }
            catch (HttpRequestException ex)
            {
                result.Correct = false;
                result.ErrorMessage = "Error al conectar con la API externa";
                result.Ex = ex;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result GetById(int idProducto)
        {
            ML.Result result = new ML.Result();

            try
            {
                string? json = DL.Producto.ObtenerRespuesta($"products/{idProducto}").ToString();

                ProductDTO? queryResult = JsonSerializer
                    .Deserialize<ProductDTO>(json);

                if (queryResult != null)
                {
                    ML.Producto producto = new ML.Producto();
                    producto.IdProducto = queryResult.Id;
                    producto.Titulo = queryResult.Title;
                    producto.Precio = queryResult.Price;
                    producto.Descripcion = queryResult.Description;
                    producto.Categoria = queryResult.Category;
                    producto.Imagen = queryResult.Image;
                    producto.Calificacion = queryResult.Rating.Rate;
                    producto.TotalVotos = queryResult.Rating.Count;

                    result.Object = producto;
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = $"No se encontró el producto con ID {idProducto}";
                }
            }
            catch (HttpRequestException ex)
            {
                result.Correct = false;
                result.ErrorMessage = "Error al conectar con la API externa";
                result.Ex = ex;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
    
    
    
    }
}
