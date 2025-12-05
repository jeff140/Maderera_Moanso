using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using CapaEntidad;
using System.Data;

namespace CapaDatos
{
    public class DatVenta
    {
        #region Singleton
        private static readonly DatVenta _instancia = new DatVenta();
        public static DatVenta Instancia
        {
            get { return _instancia; }
        }
        #endregion

        #region Métodos

        public DataTable ListarVentas()
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                string query = @"
            SELECT 
                V.idVenta AS [ID Venta],
                V.fechaVenta AS Fecha,
                ISNULL(P.NumeroProforma, 'N/A') AS NumeroProforma,
                ISNULL(V.DniCliente, '') AS DNI,
                ISNULL(V.NombreCompleto, 'Sin Cliente') AS Cliente,
                V.subtotal AS Subtotal,
                V.Cantidad AS Cantidad,
                V.descuentoTotal AS Descuento,
                V.total AS Total,
                V.metodoPago AS MetodoPago
            FROM Venta V
            LEFT JOIN Proforma P ON V.IdProforma = P.IdProforma
            ORDER BY V.idVenta DESC";
                cmd = new SqlCommand(query, cn);
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }
            return dt;
        }
        public int InsertarVenta(EntVenta venta)
        {
            SqlCommand cmd = null;
            int idGenerado = 0;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SP_InsertarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NombreCompleto", venta.NombreCompleto);
                cmd.Parameters.AddWithValue("@DniCliente", venta.DniCliente);
                cmd.Parameters.AddWithValue("@subtotal", venta.Subtotal);
                cmd.Parameters.AddWithValue("@cantidad", venta.Cantidad);
                cmd.Parameters.AddWithValue("@descuentoTotal", venta.DescuentoTotal);
                cmd.Parameters.AddWithValue("@total", venta.Total);
                cmd.Parameters.AddWithValue("@metodoPago", venta.MetodoPago ?? (object)DBNull.Value);

                cn.Open();
                idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception e)
            {
                throw new Exception("Error al insertar venta: " + e.Message);
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }

            return idGenerado;
        }

        public bool InsertarDetalleVenta(EntDetalleVenta detalle)
        {
            SqlCommand cmd = null;
            bool exito = false;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("sp_InsertarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@idVenta", detalle.IdVenta);
                cmd.Parameters.AddWithValue("@idProducto", detalle.IdProducto);   
                cmd.Parameters.AddWithValue("@idDescuento", detalle.IdDescuento ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@producto", detalle.Producto);       
                cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                cmd.Parameters.AddWithValue("@precioUnitario", detalle.PrecioUnitario);
                cmd.Parameters.AddWithValue("@total", detalle.Total);


                cn.Open();
                exito = cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception e)
            {
                throw new Exception("Error al insertar detalle: " + e.Message);
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }

            return exito;
        }

        public decimal ObtenerDescuentoDesdeBD(string descripcion)
        {
            SqlCommand cmd = null;
            decimal porcentaje = 0;

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                cmd = new SqlCommand("SELECT porcentaje FROM Descuento WHERE descripcion = @descripcion", cn);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);

                cn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    porcentaje = Convert.ToDecimal(result);
            }
            catch (Exception e)
            {
                throw new Exception("Error al obtener descuento: " + e.Message);
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }

            return porcentaje;
        }

        public string ObtenerDescuentoPorMonto(decimal total)
        {
            SqlCommand cmd = null;
            string descripcion = "";

            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                string query = @"
                    SELECT TOP 1 descripcion 
                    FROM Descuento
                    WHERE 
                        (porcentaje = 10 AND @total >= 2500 AND @total < 5000) OR
                        (porcentaje = 15 AND @total >= 5000 AND @total < 10000) OR
                        (porcentaje = 20 AND @total >= 10000)
                    ORDER BY porcentaje ASC";

                cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@total", total);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                    descripcion = dr["descripcion"].ToString();
            }
            catch (Exception e)
            {
                throw new Exception("Error al obtener descuento según monto: " + e.Message);
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }

            return descripcion;
        }
        // En DatVenta.cs
        public DataTable BuscarProformaPorNumero(string numeroProforma)
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                string query = @"
            SELECT 
                P.IdProforma,
                P.NumeroProforma,
                P.FechaEmision,
                P.Subtotal,
                P.Descuento,
                P.Total,
                C.DniRucCli,
                C.Nom_razonSocial
            FROM Proforma P
            INNER JOIN Cliente C ON P.IdCliente = C.idCliente
            WHERE P.NumeroProforma = @NumeroProforma";

                cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@NumeroProforma", numeroProforma);
                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }
            return dt;
        }
        // En DatVenta.cs
        public DataTable ObtenerItemsProforma(int idProforma)
        {
            SqlCommand cmd = null;
            DataTable dt = new DataTable();
            try
            {
                SqlConnection cn = Conexion.Instancia.Conectar();
                string query = @"
            SELECT 
                pi.IdItem,
                pi.IdProducto,
                p.nombreProducto,
                pi.Cantidad,
                pi.PrecioUnitario,
                pi.Subtotal
            FROM ProformaItems pi
            INNER JOIN Producto p ON pi.IdProducto = p.idProducto
            WHERE pi.IdProforma = @IdProforma";

                cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@IdProforma", idProforma);
                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                if (cmd != null && cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }
            return dt;
        }
        #endregion
    }
}