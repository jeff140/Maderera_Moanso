using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class DetalleVentaEntidad
    {


            public string Producto { get; set; }
            public decimal Precio { get; set; }
            public int Cantidad { get; set; }
            public int idDescuento { get; set; }
            public decimal Total { get; set; }
    }
    
}



