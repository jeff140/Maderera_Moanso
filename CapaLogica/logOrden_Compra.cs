using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logOrden_Compra
    {
        #region singleton
        private static readonly logOrden_Compra _instancia = new logOrden_Compra();
        public static logOrden_Compra Instancia
        {
            get
            {
                return logOrden_Compra._instancia;
            }
        }
        #endregion singleton

        #region metodos
        public List<entOrden_Compra> ListarOrdenCompra()
        {
            return datOrden_Compra.Instancia.ListarOrdenCompra();
        }
        public int InsertarOrdenCompra(entOrden_Compra oc)
        {
            return datOrden_Compra.Instancia.InsertarOrdenCompra(oc);
        }
        public void EditarOrdenCompra(entOrden_Compra oc)
        {
            datOrden_Compra.Instancia.EditarOrdenCompra(oc);
        }
        public void DeshabilitarOrdenCompra(entOrden_Compra oc)
        {
            datOrden_Compra.Instancia.DeshabilitarOrdenCompra(oc);
        }

        public int ObtenerSiguienteIdOrden()
        {
            return datOrden_Compra.Instancia.ObtenerSiguienteIdOrden();
        }
        #endregion metodos

    }
}
