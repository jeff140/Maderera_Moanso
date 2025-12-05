using System;
using System.Collections.Generic;
using CapaDatos;  
using CapaEntidad; 

namespace CapaLogica
{
    public class logProveedor
    {
        
            #region Singleton
            private static readonly logProveedor _instancia = new logProveedor();
            public static logProveedor Instancia => _instancia;
            #endregion

            #region Métodos

            public List<entProveedor> ListarProveedores()
            {
                try
                {
                    return datProveedor.Instancia.ListarProveedores();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar proveedores: " + ex.Message, ex);
                }
            }

            public void InsertarProveedor(entProveedor prov)
            {
                if (prov == null)
                    throw new ArgumentException("El proveedor no es válido.");
                if (string.IsNullOrWhiteSpace(prov.razonSocial))
                    throw new ArgumentException("La razón social es obligatoria.");
                if (string.IsNullOrWhiteSpace(prov.ruc))
                    throw new ArgumentException("El RUC es obligatorio.");
                if (prov.ruc.Length != 11)
                    throw new ArgumentException("El RUC debe tener 11 dígitos.");

                try
                {
                    datProveedor.Instancia.InsertarProveedor(prov);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al insertar proveedor: " + ex.Message, ex);
                }
            }

            public void ActualizarProveedor(entProveedor prov)
            {
                if (prov == null)
                    throw new ArgumentException("El proveedor no es válido.");
                if (prov.idProveedor <= 0)
                    throw new ArgumentException("El ID no es válido.");
                if (string.IsNullOrWhiteSpace(prov.razonSocial))
                    throw new ArgumentException("La razón social es obligatoria.");
                if (string.IsNullOrWhiteSpace(prov.ruc))
                    throw new ArgumentException("El RUC es obligatorio.");
                if (prov.ruc.Length != 11)
                    throw new ArgumentException("El RUC debe tener 11 dígitos.");

                try
                {
                    datProveedor.Instancia.ActualizarProveedor(prov);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al actualizar proveedor: " + ex.Message, ex);
                }
            }

            public void EliminarProveedor(int idProveedor)
            {
                if (idProveedor <= 0)
                    throw new ArgumentException("El ID no es válido.");

                try
                {
                    datProveedor.Instancia.EliminarProveedor(idProveedor);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar proveedor: " + ex.Message, ex);
                }
            }

            #endregion
        }
    }
