using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logGuiaRemision
    {
       
            #region Singleton
            private static readonly logGuiaRemision _instancia = new logGuiaRemision();
            public static logGuiaRemision Instancia => _instancia;
            #endregion

            #region Métodos

            public string GenerarNumeroGuiaRemision()
            {
                try
                {
                    string numero = datGuiaRemision.Instancia.GenerarNumeroGuiaRemision();
                    if (string.IsNullOrWhiteSpace(numero))
                        throw new Exception("No se pudo generar el número de guía.");
                    return numero;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al generar número de guía: " + ex.Message, ex);
                }
            }

            public List<entGuiaRemision> ListarGuiaRemision()
            {
                try
                {
                    return datGuiaRemision.Instancia.ListarGuiaRemision();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al listar guías de remisión: " + ex.Message, ex);
                }
            }

            public int InsertarGuiaRemision(entGuiaRemision guia)
            {
                if (string.IsNullOrWhiteSpace(guia.numeroGuia))
                    throw new ArgumentException("El número de guía es obligatorio.");
                if (guia.numeroGuia.Length > 50)
                    throw new ArgumentException("El número de guía no puede superar los 50 caracteres.");
                if (guia.fechaEmision == DateTime.MinValue)
                    throw new ArgumentException("La fecha de emisión es obligatoria.");
                if (guia.fechaTransporte == DateTime.MinValue)
                    throw new ArgumentException("La fecha de transporte es obligatoria.");
                if (guia.fechaTransporte < guia.fechaEmision)
                    throw new ArgumentException("La fecha de transporte no puede ser anterior a la fecha de emisión.");
                if (guia.idVenta <= 0)
                    throw new ArgumentException("Debe especificar una venta válida.");
                if (guia.idCliente <= 0)
                    throw new ArgumentException("Debe especificar un cliente válido.");
                if (string.IsNullOrWhiteSpace(guia.direccionLlegada))
                    throw new ArgumentException("La dirección de llegada es obligatoria.");
                if (guia.direccionLlegada.Length > 150)
                    throw new ArgumentException("La dirección de llegada no puede superar los 150 caracteres.");
                if (string.IsNullOrWhiteSpace(guia.motivoTraslado))
                    throw new ArgumentException("El motivo de traslado es obligatorio.");
                if (guia.motivoTraslado.Length > 100)
                    throw new ArgumentException("El motivo de traslado no puede superar los 100 caracteres.");

                entGuiaRemision guiaExistente = datGuiaRemision.Instancia.VerificarGuiaPorVenta(guia.idVenta);
                if (guiaExistente != null && guiaExistente.estado)
                    throw new InvalidOperationException($"La venta #{guia.idVenta} ya tiene una guía activa: {guiaExistente.numeroGuia}");

                try
                {
                    return datGuiaRemision.Instancia.InsertarGuiaRemision(guia);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al insertar guía de remisión: " + ex.Message, ex);
                }
            }

            public bool EditarGuiaRemision(entGuiaRemision guia)
            {
                if (guia.idGuiaRemision <= 0)
                    throw new ArgumentException("El ID de la guía no es válido.");
                if (string.IsNullOrWhiteSpace(guia.numeroGuia))
                    throw new ArgumentException("El número de guía es obligatorio.");
                if (guia.numeroGuia.Length > 50)
                    throw new ArgumentException("El número de guía no puede superar los 50 caracteres.");
                if (guia.fechaEmision == DateTime.MinValue)
                    throw new ArgumentException("La fecha de emisión es obligatoria.");
                if (guia.fechaTransporte == DateTime.MinValue)
                    throw new ArgumentException("La fecha de transporte es obligatoria.");
                if (guia.fechaTransporte < guia.fechaEmision)
                    throw new ArgumentException("La fecha de transporte no puede ser anterior a la fecha de emisión.");
                if (guia.idVenta <= 0)
                    throw new ArgumentException("Debe especificar una venta válida.");
                if (guia.idCliente <= 0)
                    throw new ArgumentException("Debe especificar un cliente válido.");
                if (string.IsNullOrWhiteSpace(guia.direccionLlegada))
                    throw new ArgumentException("La dirección de llegada es obligatoria.");
                if (string.IsNullOrWhiteSpace(guia.motivoTraslado))
                    throw new ArgumentException("El motivo de traslado es obligatorio.");

                try
                {
                    return datGuiaRemision.Instancia.EditarGuiaRemision(guia);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al editar guía de remisión: " + ex.Message, ex);
                }
            }

            public bool DeshabilitarGuiaRemision(int idGuiaRemision)
            {
                if (idGuiaRemision <= 0)
                    throw new ArgumentException("El ID de la guía de remisión no es válido.");

                try
                {
                    return datGuiaRemision.Instancia.DeshabilitarGuiaRemision(idGuiaRemision);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al deshabilitar guía de remisión: " + ex.Message, ex);
                }
            }

            public entDatosVentaGuia ObtenerDatosVentaParaGuia(int idVenta)
            {
                if (idVenta <= 0)
                    throw new ArgumentException("El ID de venta no es válido.");

                try
                {
                    entDatosVentaGuia datos = datGuiaRemision.Instancia.ObtenerDatosVentaParaGuia(idVenta);
                    if (datos == null)
                        throw new InvalidOperationException("No se encontró la venta especificada.");
                    return datos;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener datos de venta: " + ex.Message, ex);
                }
            }

            public entCliente BuscarClientePorDocumento(string documento)
            {
                if (string.IsNullOrWhiteSpace(documento))
                    throw new ArgumentException("Debe ingresar un número de documento.");
                documento = documento.Trim();
                if (documento.Length != 8 && documento.Length != 11)
                    throw new ArgumentException("El documento debe tener 8 o 11 dígitos.");

                try
                {
                    return datGuiaRemision.Instancia.BuscarClientePorDocumento(documento);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al buscar cliente: " + ex.Message, ex);
                }
            }

            public entGuiaRemision VerificarGuiaPorVenta(int idVenta)
            {
                if (idVenta <= 0)
                    throw new ArgumentException("El ID de venta no es válido.");

                try
                {
                    return datGuiaRemision.Instancia.VerificarGuiaPorVenta(idVenta);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al verificar guía por venta: " + ex.Message, ex);
                }
            }

            #endregion
        }
    }
