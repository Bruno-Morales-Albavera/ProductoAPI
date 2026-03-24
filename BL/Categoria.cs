using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BL
{
    public class Categoria
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                string? json = DL.Producto.ObtenerRespuesta("products/categories").ToString();

                List<string>? queryResult = JsonSerializer.Deserialize<List<string>>(json);

                result.Objects = new List<object>();

                if (queryResult != null && queryResult.Count > 0)
                {
                    foreach (string categoria in queryResult)
                        result.Objects.Add(categoria);

                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron categorías";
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

        public static ML.Result GetByCategoria(string categoria)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (string.IsNullOrWhiteSpace(categoria))
                {
                    result.Correct = false;
                    result.ErrorMessage = "La categoría no puede estar vacía";
                    return result;
                }

                string? json = DL.Producto.ObtenerRespuesta($"products/category/{Uri.EscapeDataString(categoria)}").ToString();

                List<ProductDTO>? queryResult = JsonSerializer
                    .Deserialize<List<ProductDTO>>(json);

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
                    result.ErrorMessage = $"No se encontraron productos en la categoría '{categoria}'";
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
