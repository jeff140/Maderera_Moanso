using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class LogVenta
    {
      
            public static readonly LogVenta Instancia = new LogVenta();

            public DataTable ListarVentas()
            {
                return DatVenta.Instancia.ListarVentas();
            }

            public int InsertarVenta(EntVenta venta)
            {
                return DatVenta.Instancia.InsertarVenta(venta);
            }

            public void InsertarDetalle(EntDetalleVenta det)
            {
                DatVenta.Instancia.InsertarDetalleVenta(det);
            }

            public bool RegistrarVenta(EntVenta venta, List<EntDetalleVenta> detalles)
            {
                int idVenta = DatVenta.Instancia.InsertarVenta(venta);

                foreach (var d in detalles)
                {
                    d.IdVenta = idVenta;
                    DatVenta.Instancia.InsertarDetalleVenta(d);
                }

                return true;
            }


        // En LogVenta.cs
        public DataTable BuscarProformaPorNumero(string numeroProforma)
        {
            try
            {
                return DatVenta.Instancia.BuscarProformaPorNumero(numeroProforma);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar proforma: " + ex.Message, ex);
            }
        }

        public DataTable ObtenerItemsProforma(int idProforma)
        {
            try
            {
                return DatVenta.Instancia.ObtenerItemsProforma(idProforma);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener items de proforma: " + ex.Message, ex);
            }
        }
    }
}
