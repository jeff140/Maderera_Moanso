using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class VentaDatos
    {
        public int InsertarVenta(DateTime fecha, int cantidad, decimal descuentoTotal,
                         decimal total, string metodoPago, string dniCliente, string nombreCompleto)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarVenta", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@fechaVenta", fecha);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@descuentoTotal", descuentoTotal);
                cmd.Parameters.AddWithValue("@total", total);
                cmd.Parameters.AddWithValue("@metodoPago", metodoPago);
                cmd.Parameters.AddWithValue("@DniCliente", dniCliente);
                cmd.Parameters.AddWithValue("@NombreCompleto", nombreCompleto);

                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }



        public void InsertarDetalle(string producto, decimal precio, int cantidad, decimal total)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@producto", producto ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@precioUnitario", precio);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@total", total);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarVenta(int idVenta)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}