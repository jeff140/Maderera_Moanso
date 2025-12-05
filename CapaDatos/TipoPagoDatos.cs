using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class TipoPagoDatos
    {
        private static readonly TipoPagoDatos instancia = new TipoPagoDatos();
        public static TipoPagoDatos Instancia
        {
            get { return instancia; }
        }
        public List<string> ListarTiposPago()
        {
            var lista = new List<string>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("SELECT Descripcion FROM TipoPago WHERE Estado = 1", cn))
            {
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(dr["Descripcion"].ToString());
                    }
                }
            }

            return lista;
        }

    }
}
