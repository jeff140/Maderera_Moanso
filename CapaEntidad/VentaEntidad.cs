using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// VentaEntidad.cs
namespace CapaEntidad
{
    public class VentaEntidad
    {
        public string DniCliente { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoPago { get; set; }
        public int Cantidad { get; set; }
        public int Total { get; set; }
        public int descuentoTotal { get; set; }
    }
}

