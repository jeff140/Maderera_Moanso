using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetalleVentaGuia
    {
        public int idDetalleVenta { get; set; }
        public int idProducto { get; set; }
        public string nombreProducto { get; set; }
        public int cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal total { get; set; }
        public string unidadMedida { get; set; }

        public entDetalleVentaGuia()
        {
            nombreProducto = string.Empty;
            unidadMedida = string.Empty;
        }
    }
}

