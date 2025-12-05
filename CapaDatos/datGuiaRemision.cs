using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class datGuiaRemision
    {
        #region Singleton
        private static readonly datGuiaRemision _instancia = new datGuiaRemision();
        public static datGuiaRemision Instancia
        {
            get { return datGuiaRemision._instancia; }
        }
        #endregion

        #region Métodos

        // ===== GENERAR NÚMERO CORRELATIVO DE GUÍA =====
        public string GenerarNumeroGuiaRemision()
        {
            string numeroGuia = string.Empty;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("sp_GenerarNumeroGuiaRemision", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        numeroGuia = dr["NumeroGuia"].ToString();
                    }
                }
            }

            return numeroGuia;
        }

        // ===== LISTAR GUÍAS DE REMISIÓN (MEJORADO) =====
        public List<entGuiaRemision> ListarGuiaRemision()
        {
            List<entGuiaRemision> lista = new List<entGuiaRemision>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarGuiaRemision", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entGuiaRemision guia = new entGuiaRemision
                        {
                            idGuiaRemision = Convert.ToInt32(dr["idGuiaRemision"]),
                            numeroGuia = dr["numeroGuia"].ToString(),
                            fechaEmision = Convert.ToDateTime(dr["fechaEmision"]),
                            fechaTransporte = Convert.ToDateTime(dr["fechaTransporte"]),
                            idVenta = Convert.ToInt32(dr["idVenta"]),
                            idCliente = Convert.ToInt32(dr["idCliente"]),
                            nombreCliente = dr["nombreCliente"].ToString(),
                            dniRucCliente = dr["DniRucCli"].ToString(),
                            numeroComprobante = dr["numeroComprobante"] == DBNull.Value ? "" : dr["numeroComprobante"].ToString(),
                            direccionPartida = dr["direccionPartida"] == DBNull.Value ? "" : dr["direccionPartida"].ToString(),
                            direccionLlegada = dr["direccionLlegada"].ToString(),
                            motivoTraslado = dr["motivoTraslado"].ToString(),
                            transporte = dr["transporte"] == DBNull.Value ? "" : dr["transporte"].ToString(),
                            placaVehiculo = dr["placaVehiculo"] == DBNull.Value ? "" : dr["placaVehiculo"].ToString(),
                            estado = Convert.ToBoolean(dr["estado"]),
                            montoVenta = Convert.ToDecimal(dr["montoVenta"]),
                            metodoPago = dr["metodoPago"].ToString()
                        };
                        lista.Add(guia);
                    }
                }
            }

            return lista;
        }

        // ===== INSERTAR GUÍA DE REMISIÓN (MEJORADO) =====
        public int InsertarGuiaRemision(entGuiaRemision guia)
        {
            int idGenerado = 0;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spInsertarGuiaRemision", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60;

                cmd.Parameters.AddWithValue("@numeroGuia", guia.numeroGuia);
                cmd.Parameters.AddWithValue("@fechaEmision", guia.fechaEmision);
                cmd.Parameters.AddWithValue("@fechaTransporte", guia.fechaTransporte);
                cmd.Parameters.AddWithValue("@idVenta", guia.idVenta);
                cmd.Parameters.AddWithValue("@idCliente", guia.idCliente);
                cmd.Parameters.AddWithValue("@numeroComprobante", (object)guia.numeroComprobante ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccionPartida", (object)guia.direccionPartida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccionLlegada", guia.direccionLlegada);
                cmd.Parameters.AddWithValue("@motivoTraslado", guia.motivoTraslado);
                cmd.Parameters.AddWithValue("@transporte", (object)guia.transporte ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@placaVehiculo", (object)guia.placaVehiculo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", guia.estado);

                try
                {
                    cn.Open();
                    object resultado = cmd.ExecuteScalar();
                    if (resultado != null)
                    {
                        idGenerado = Convert.ToInt32(resultado);
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("Error al insertar guía de remisión: " + ex.Message, ex);
                }
            }

            return idGenerado;
        }

        // ===== EDITAR GUÍA DE REMISIÓN =====
        public bool EditarGuiaRemision(entGuiaRemision guia)
        {
            bool edita = false;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spEditarGuiaRemision", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idGuiaRemision", guia.idGuiaRemision);
                cmd.Parameters.AddWithValue("@numeroGuia", guia.numeroGuia);
                cmd.Parameters.AddWithValue("@fechaEmision", guia.fechaEmision);
                cmd.Parameters.AddWithValue("@fechaTransporte", guia.fechaTransporte);
                cmd.Parameters.AddWithValue("@idVenta", guia.idVenta);
                cmd.Parameters.AddWithValue("@idCliente", guia.idCliente);
                cmd.Parameters.AddWithValue("@numeroComprobante", (object)guia.numeroComprobante ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccionPartida", (object)guia.direccionPartida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccionLlegada", guia.direccionLlegada);
                cmd.Parameters.AddWithValue("@motivoTraslado", guia.motivoTraslado);
                cmd.Parameters.AddWithValue("@transporte", (object)guia.transporte ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@placaVehiculo", (object)guia.placaVehiculo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", guia.estado);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                edita = (i > 0);
            }

            return edita;
        }

        // ===== DESHABILITAR GUÍA DE REMISIÓN =====
        public bool DeshabilitarGuiaRemision(int idGuiaRemision)
        {
            bool deshabilita = false;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spDeshabilitarGuiaRemision", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idGuiaRemision", idGuiaRemision);

                cn.Open();
                int i = cmd.ExecuteNonQuery();
                deshabilita = (i > 0);
            }

            return deshabilita;
        }

        // ===== OBTENER DATOS DE VENTA PARA GUÍA =====
        public entDatosVentaGuia ObtenerDatosVentaParaGuia(int idVenta)
        {
            entDatosVentaGuia datosVenta = null;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerDatosVentaParaGuia", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idVenta", idVenta);

                try
                {
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        // Primera tabla: datos de la venta
                        if (dr.Read())
                        {
                            datosVenta = new entDatosVentaGuia
                            {
                                idVenta = Convert.ToInt32(dr["idVenta"]),
                                fechaVenta = Convert.ToDateTime(dr["fechaVenta"]),
                                dniCliente = dr["DniCliente"].ToString(),
                                nombreCompleto = dr["NombreCompleto"].ToString(),
                                subtotal = Convert.ToDecimal(dr["subtotal"]),
                                descuentoTotal = Convert.ToDecimal(dr["descuentoTotal"]),
                                total = Convert.ToDecimal(dr["total"]),
                                metodoPago = dr["metodoPago"].ToString(),
                                cantidadTotal = Convert.ToInt32(dr["cantidadTotal"]),
                                detalles = new List<entDetalleVentaGuia>()
                            };
                        }

                        // Segunda tabla: productos de la venta
                        if (dr.NextResult() && datosVenta != null)
                        {
                            while (dr.Read())
                            {
                                entDetalleVentaGuia detalle = new entDetalleVentaGuia
                                {
                                    idDetalleVenta = Convert.ToInt32(dr["idDetalleVenta"]),
                                    idProducto = Convert.ToInt32(dr["idProducto"]),
                                    nombreProducto = dr["nombreProducto"].ToString(),
                                    cantidad = Convert.ToInt32(dr["cantidad"]),
                                    precioUnitario = Convert.ToDecimal(dr["precioUnitario"]),
                                    total = Convert.ToDecimal(dr["total"]),
                                    unidadMedida = dr["unidadMedida"].ToString()
                                };
                                datosVenta.detalles.Add(detalle);
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("Error al obtener datos de venta: " + ex.Message, ex);
                }
            }

            return datosVenta;
        }

        // ===== BUSCAR CLIENTE POR DOCUMENTO =====
        public entCliente BuscarClientePorDocumento(string documento)
        {
            entCliente cliente = null;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("sp_BuscarClientePorDocumento", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@documento", documento);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        cliente = new entCliente
                        {
                            idCliente = Convert.ToInt32(dr["idCliente"]),
                            DniRucCli = dr["DniRucCli"].ToString(),
                            Nom_razonSocial = dr["Nom_razonSocial"].ToString(),
                            fecRegCliente = Convert.ToDateTime(dr["fecRegCliente"]),
                            idDepartamento = Convert.ToInt32(dr["idDepartamento"]),
                            Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                            estado = Convert.ToBoolean(dr["estado"])
                        };
                    }
                }
            }

            return cliente;
        }

        // ===== VERIFICAR SI VENTA YA TIENE GUÍA =====
        public entGuiaRemision VerificarGuiaPorVenta(int idVenta)
        {
            entGuiaRemision guia = null;

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("sp_VerificarGuiaPorVenta", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idVenta", idVenta);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        guia = new entGuiaRemision
                        {
                            idGuiaRemision = Convert.ToInt32(dr["idGuiaRemision"]),
                            numeroGuia = dr["numeroGuia"].ToString(),
                            fechaEmision = Convert.ToDateTime(dr["fechaEmision"]),
                            fechaTransporte = Convert.ToDateTime(dr["fechaTransporte"]),
                            estado = Convert.ToBoolean(dr["estado"])
                        };
                    }
                }
            }

            return guia;
        }

        #endregion
    }
}