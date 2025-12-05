using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logCategoria
    {
        #region Singleton
        private static readonly logCategoria _instancia = new logCategoria();
        public static logCategoria Instancia => _instancia;
        #endregion

        #region Métodos
        public List<entCategoria> ListarCategoria()
        {
            return datCategoria.Instancia.ListarCategoria();
        }

        public void InsertarCategoria(entCategoria categoria)
        {
            datCategoria.Instancia.InsertarCategoria(categoria);
        }

        public void EditarCategoria(entCategoria categoria)
        {
            datCategoria.Instancia.EditarCategoria(categoria);
        }

        public void DeshabilitarCategoria(entCategoria categoria)
        {
            datCategoria.Instancia.DeshabilitarCategoria(categoria);
        }
        #endregion
    }
}