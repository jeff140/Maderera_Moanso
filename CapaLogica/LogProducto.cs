using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogProducto
    {
     
        
            #region Singleton
            private static readonly LogProducto _instancia = new LogProducto();
            public static LogProducto Instancia => _instancia;
            #endregion

            #region Métodos

            // ===== LISTAR PRODUCTOS =====
            public List<entProducto> ListarProducto()
            {
                try
                {
                    return datProducto.Instancia.ListarProducto();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar productos: " + ex.Message, ex);
                }
            }

            // ===== OBTENER PRODUCTO POR ID =====
            public entProducto ObtenerProductoPorId(int idProducto)
            {
                if (idProducto <= 0)
                    throw new ArgumentException("El ID del producto es inválido.");

                try
                {
                    entProducto prod = datProducto.Instancia.ObtenerProductoPorId(idProducto);

                    if (prod == null)
                        throw new Exception("El producto no existe.");

                    return prod;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener producto: " + ex.Message, ex);
                }
            }

            // ===== INSERTAR PRODUCTO =====
            public void InsertarProducto(entProducto prod)
            {
                if (prod == null)
                    throw new ArgumentException("El producto no puede ser nulo.");

                if (string.IsNullOrWhiteSpace(prod.nombreProducto))
                    throw new ArgumentException("El nombre del producto es obligatorio.");

                if (prod.nombreProducto.Length > 150)
                    throw new ArgumentException("El nombre del producto no puede exceder los 150 caracteres.");

                if (prod.stock < 0)
                    throw new ArgumentException("El stock no puede ser negativo.");

                try
                {
                    datProducto.Instancia.InsertarProducto(prod);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al insertar producto: " + ex.Message, ex);
                }
            }

            // ===== EDITAR PRODUCTO =====
            public void EditarProducto(entProducto prod)
            {
                if (prod == null)
                    throw new ArgumentException("El producto no puede ser nulo.");

                if (prod.idProducto <= 0)
                    throw new ArgumentException("El ID del producto no es válido.");

                if (string.IsNullOrWhiteSpace(prod.nombreProducto))
                    throw new ArgumentException("El nombre del producto es obligatorio.");

                if (prod.nombreProducto.Length > 150)
                    throw new ArgumentException("El nombre del producto no puede exceder 150 caracteres.");

                if (prod.stock < 0)
                    throw new ArgumentException("El stock no puede ser negativo.");

                try
                {
                    datProducto.Instancia.EditarProducto(prod);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al editar producto: " + ex.Message, ex);
                }
            }

            // ===== DESHABILITAR PRODUCTO =====
            public void DeshabilitarProducto(entProducto prod)
            {
                if (prod == null)
                    throw new ArgumentException("El producto no puede ser nulo.");

                if (prod.idProducto <= 0)
                    throw new ArgumentException("El ID del producto es inválido.");

                try
                {
                    datProducto.Instancia.DeshabilitarProducto(prod);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al deshabilitar producto: " + ex.Message, ex);
                }
            }

            // ===== LISTAR PRODUCTOS DISPONIBLES =====
            public List<entProducto> ListarProductoDisponible(List<entProformaItem> itemsTemporales)
            {
                try
                {
                    List<entProducto> lista = datProducto.Instancia.ListarProducto();

                    if (itemsTemporales == null || itemsTemporales.Count == 0)
                        return lista;

                    foreach (var p in lista)
                    {
                        var temp = itemsTemporales.Find(x => x.IdProducto == p.idProducto);
                        if (temp != null)
                            p.stock -= temp.Cantidad;
                    }

                    return lista;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar productos disponibles: " + ex.Message, ex);
                }
            }

            // ===== LISTAR CATEGORÍAS =====
            public DataTable ListarCategorias()
            {
                try
                {
                    return datProducto.Instancia.ListarCategorias();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar categorías: " + ex.Message, ex);
                }
            }

            // ===== LISTAR PRODUCTOS POR CATEGORÍA =====
            public DataTable ListarProductosPorCategoria(int idCategoria)
            {
                try
                {
                    return datProducto.Instancia.ListarProductosPorCategoria(idCategoria);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar productos por categoría: " + ex.Message, ex);
                }
            }

            // ===== OBTENER PRECIO =====
            public decimal ObtenerPrecio(int idProducto)
            {
                try
                {
                    return datProducto.Instancia.ObtenerPrecio(idProducto);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener precio: " + ex.Message, ex);
                }
            }

            #endregion
        }
    }
