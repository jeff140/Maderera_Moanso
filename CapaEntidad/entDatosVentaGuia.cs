using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDatosVentaGuia
    {
        public int idVenta { get; set; }
        public DateTime fechaVenta { get; set; }
        public string dniCliente { get; set; }
        public string nombreCompleto { get; set; }
        public decimal subtotal { get; set; }
        public decimal descuentoTotal { get; set; }
        public decimal total { get; set; }
        public string metodoPago { get; set; }
        public int cantidadTotal { get; set; }

        // Lista de productos de la venta
        public List<entDetalleVentaGuia> detalles { get; set; }

        public entDatosVentaGuia()
        {
            dniCliente = string.Empty;
            nombreCompleto = string.Empty;
            metodoPago = string.Empty;
            detalles = new List<entDetalleVentaGuia>();
        }
    }
}
