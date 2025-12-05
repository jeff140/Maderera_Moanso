using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class EntVenta
    {
       
        public int IdVenta { get; set; }        
        public string DniCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string ProductoNombre { get; set; } 
        
        public int Cantidad { get; set; }
        public decimal DescuentoTotal { get; set; }
        public decimal Subtotal { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string MetodoPago { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public int? IdProforma { get; set; }
    }
}
