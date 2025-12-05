using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logProforma
    {
   
            #region Singleton
            private static readonly logProforma _instancia = new logProforma();
            public static logProforma Instancia => _instancia;
            #endregion

            #region Métodos

            public int InsertarProforma(entProforma proforma, out string numero)
            {
                numero = null;

                if (proforma == null)
                    throw new ArgumentException("La proforma no es válida.");

                if (proforma.IdCliente <= 0)
                    throw new ArgumentException("Debe seleccionar un cliente válido.");

                if (proforma.Items == null || proforma.Items.Count == 0)
                    throw new ArgumentException("La proforma debe contener al menos un ítem.");

                if (proforma.FechaVencimiento != DateTime.MinValue &&
                    proforma.FechaVencimiento.Date < proforma.FechaEmision.Date)
                    throw new ArgumentException("La fecha de vencimiento no puede ser anterior a la fecha de emisión.");

                decimal subtotal = 0m;

                foreach (var item in proforma.Items)
                {
                    if (item.IdProducto <= 0)
                        throw new ArgumentException("El producto del ítem no es válido.");

                    if (item.Cantidad <= 0)
                        throw new ArgumentException("La cantidad debe ser mayor que cero.");

                    if (item.PrecioUnitario < 0)
                        throw new ArgumentException("El precio unitario no es válido.");

                    item.Subtotal = Math.Round(item.Cantidad * item.PrecioUnitario, 2);
                    subtotal += item.Subtotal;
                }

                proforma.Subtotal = subtotal;

                try
                {
                    return datProforma.Instancia.InsertarProforma(proforma, out numero);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al insertar proforma: " + ex.Message, ex);
                }
            }

            public entProforma ObtenerPorNumero(string numero)
            {
                if (string.IsNullOrWhiteSpace(numero))
                    throw new ArgumentException("El número de proforma no es válido.");

                try
                {
                    return datProforma.Instancia.GetProformaByNumero(numero);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener proforma: " + ex.Message, ex);
                }
            }

            #endregion
        }
    }
