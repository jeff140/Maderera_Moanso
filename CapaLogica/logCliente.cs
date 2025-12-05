using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logCliente
    {
        #region Singleton
        private static readonly logCliente _instancia = new logCliente();
        public static logCliente Instancia => _instancia;
        #endregion

        #region Métodos
        public List<entCliente> ListarCliente()
        {
            try
            {
                return datCliente.Instancia.ListarCliente();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar clientes: " + ex.Message, ex);
            }
        }

        public bool InsertarCliente(entCliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.DniRucCli))
                throw new ArgumentException("El DNI/RUC del cliente es obligatorio.");

            if (cliente.DniRucCli.Length < 8 || cliente.DniRucCli.Length > 20)
                throw new ArgumentException("El DNI/RUC debe tener entre 8 y 20 caracteres.");

            if (string.IsNullOrWhiteSpace(cliente.Nom_razonSocial))
                throw new ArgumentException("El nombre o razón social es obligatorio.");

            if (cliente.idDepartamento <= 0)
                throw new ArgumentException("Debe seleccionar un departamento válido.");

            try
            {
                return datCliente.Instancia.InsertarCliente(cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar cliente: " + ex.Message, ex);
            }
        }

        public bool EditarCliente(entCliente cliente)
        {
            if (cliente.idCliente <= 0)
                throw new ArgumentException("El ID del cliente no es válido.");

            if (string.IsNullOrWhiteSpace(cliente.DniRucCli))
                throw new ArgumentException("El DNI/RUC del cliente es obligatorio.");

            if (cliente.DniRucCli.Length < 8 || cliente.DniRucCli.Length > 20)
                throw new ArgumentException("El DNI/RUC debe tener entre 8 y 20 caracteres.");

            if (string.IsNullOrWhiteSpace(cliente.Nom_razonSocial))
                throw new ArgumentException("El nombre o razón social es obligatorio.");

            if (cliente.Telefono.Length < 9)
                throw new ArgumentException("El número de teléfono debe tener mínimo 9 caracteres.");

            if (cliente.idDepartamento <= 0)
                throw new ArgumentException("Debe seleccionar un departamento válido.");

            try
            {
                return datCliente.Instancia.EditarCliente(cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar cliente: " + ex.Message, ex);
            }
        }

        public bool EliminarCliente(entCliente cliente)
        {
            try
            {
                return datCliente.Instancia.EliminarCliente(cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cliente: " + ex.Message, ex);
            }
        }

        public DataTable BuscarDni(string dni)
        {
            return datCliente.Instancia.BuscarDni(dni);
        }


        #endregion
    }
}
