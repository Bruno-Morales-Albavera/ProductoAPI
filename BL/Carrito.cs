using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Carrito
    {
        private static readonly List<ML.Carrito> _items = new();
        private const double TasaImpuesto = 0.16;

        public static ML.Result GetCarrito()
        {
            ML.Result result = new ML.Result();

            try
            {
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
        public static ML.Result Add(ML.CarritoItemDTO dto)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Result resultProducto = Producto.GetById(dto.IdProducto);

                if (!resultProducto.Correct)
                {
                    result.Correct = false;
                    result.ErrorMessage = $"Producto con ID {dto.IdProducto} no encontrado";
                    return result;
                }

                ML.Producto producto = (ML.Producto)resultProducto.Object!;

                ML.Carrito? itemExistente = _items
                    .FirstOrDefault(i => i.IdProducto == dto.IdProducto);

                if (itemExistente != null)
                {
                    itemExistente.Cantidad += dto.Cantidad;
                }
                else
                {
                    ML.Carrito nuevoItem = new ML.Carrito();
                    nuevoItem.IdProducto = producto.IdProducto;
                    nuevoItem.Titulo = producto.Titulo;
                    nuevoItem.Precio = producto.Precio;
                    nuevoItem.Cantidad = dto.Cantidad;

                    _items.Add(nuevoItem);
                }                
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result UpdateCantidad(int idProducto, int cantidad)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Carrito? item = _items
                    .FirstOrDefault(i => i.IdProducto == idProducto);

                if (item == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "El producto no está en el carrito";
                    return result;
                }

                if (cantidad <= 0)
                {
                    result.Correct = false;
                    result.ErrorMessage = "La cantidad debe ser mayor a 0";
                    return result;
                }

                item.Cantidad = cantidad;                                
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result EliminarProducto(int idProducto)
        {
            ML.Result result = new ML.Result();

            try
            {
                ML.Carrito? item = _items
                    .FirstOrDefault(i => i.IdProducto == idProducto);

                if (item == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "El producto no está en el carrito";
                    return result;
                }

                _items.Remove(item);

                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result VaciarCarrito()
        {
            ML.Result result = new ML.Result();

            try
            {
                _items.Clear();

                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result PrepararPago()
        {
            ML.Result result = new ML.Result();

            try
            {
                if (_items.Count == 0)
                {
                    result.Correct = false;
                    result.ErrorMessage = "El carrito está vacío";
                    return result;
                }

                double? subtotal = _items.Sum(i => i.Subtotal);
                double? impuestos = subtotal * TasaImpuesto;
                double? total = subtotal + impuestos;

                ML.Pago? resumen = new ML.Pago();
                resumen.Items = _items.ToList();
                resumen.TotalItems = _items.Sum(i => i.Cantidad);
                resumen.Subtotal = subtotal;
                resumen.Impuestos = impuestos;
                resumen.Total = total;
                resumen.Moneda = "USD";
                resumen.FechaPago = DateTime.UtcNow;

                result.Object = resumen;
                result.Correct = true;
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
