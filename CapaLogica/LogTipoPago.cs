using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class LogTipoPago
    {
            #region Singleton
            private static readonly LogTipoPago _instancia = new LogTipoPago();
            public static LogTipoPago Instancia => _instancia;
            #endregion

            #region Métodos
            public List<string> ObtenerTiposPago()
            {
                try
                {
                    List<string> lista = TipoPagoDatos.Instancia.ListarTiposPago();
                    if (lista == null || lista.Count == 0)
                        throw new Exception("No se encontraron tipos de pago.");

                    return lista;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener tipos de pago: " + ex.Message, ex);
                }
            }
            #endregion
        }
    }
