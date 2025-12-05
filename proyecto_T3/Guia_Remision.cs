    using CapaEntidad;
    using CapaLogica;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
using System.Drawing.Printing;

using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace proyecto_T3
    {
        public partial class Guia_Remision : Form
        {
            private int idGuiaSeleccionada = 0;
            private int idClienteActual = 0;
        private int idGuiaParaImprimir = 0;

        private List<entDetalleGuiaRemision> listaProductosGuia = new List<entDetalleGuiaRemision>();

            public Guia_Remision()
            {
                InitializeComponent();
                ConfigurarDataGridViewProductos();
               
                LimpiarCampos();
                GenerarNumeroGuia();
            }
            // ========================================
            // CONFIGURACIÓN DE DATAGRIDVIEWS
            // ========================================
           
            private void ConfigurarDataGridViewProductos()
            {
                dgvProductosGuia.AutoGenerateColumns = false;
                dgvProductosGuia.Columns.Clear();
                dgvProductosGuia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvProductosGuia.MultiSelect = false;
                dgvProductosGuia.ReadOnly = true;
                dgvProductosGuia.AllowUserToAddRows = false;
                dgvProductosGuia.AllowUserToDeleteRows = false;
                dgvProductosGuia.BackgroundColor = Color.White;
                dgvProductosGuia.BorderStyle = BorderStyle.Fixed3D;

                dgvProductosGuia.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "idProducto",
                    HeaderText = "ID Producto",
                    Name = "colIdProducto",
                    Width = 80
                });

                dgvProductosGuia.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "nombreProducto",
                    HeaderText = "Producto",
                    Name = "colNombreProducto",
                    Width = 200
                });

                dgvProductosGuia.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "cantidad",
                    HeaderText = "Cantidad",
                    Name = "colCantidad",
                    Width = 80
                });

                dgvProductosGuia.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "unidadMedida",
                    HeaderText = "Unidad",
                    Name = "colUnidad",
                    Width = 80
                });

                dgvProductosGuia.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "descripcion",
                    HeaderText = "Descripción",
                    Name = "colDescripcion",
                    Width = 250
                });
            }

            // ========================================
            // GENERAR NÚMERO CORRELATIVO (MEJORADO)
            // ========================================
            private void GenerarNumeroGuia()
            {
                try
                {
                    string numeroGenerado = logGuiaRemision.Instancia.GenerarNumeroGuiaRemision();
                    txtNumeroGuia.Text = numeroGenerado;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar número de guía: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // Generar número temporal si falla
                    string fecha = DateTime.Now.ToString("yyyyMMdd");
                    txtNumeroGuia.Text = $"GR-{fecha}-TEMP";
                }
            }


        private void CargarGuiaExistenteEnFormulario(entGuiaRemision guia)
        {
            txtIdVenta.Text = guia.idVenta.ToString();
            txtIdCliente.Text = guia.idCliente.ToString();
            txtNumeroGuia.Text = guia.numeroGuia;
            txtNumeroComprobante.Text = guia.numeroComprobante;
            dtpFechaEmision.Value = guia.fechaEmision;
            dtpFechaTransporte.Value = guia.fechaTransporte;
            txtDireccionPartida.Text = guia.direccionPartida;
            txtDireccionLlegada.Text = guia.direccionLlegada;
            txtMotivoTraslado.Text = guia.motivoTraslado;
            txtTransporte.Text = guia.transporte;
            txtPlacaVehiculo.Text = guia.placaVehiculo;

            // Cambia a modo edición
            btnGuardar.Text = "Actualizar";

            MessageBox.Show("Guía cargada correctamente.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========================================
        // BUSCAR VENTA Y CARGAR DATOS
        // ========================================
        private void btnBuscarVenta_Click(object sender, EventArgs e)
            {
            if (string.IsNullOrWhiteSpace(txtIdVenta.Text))
            {
                MessageBox.Show("Ingrese un ID de venta.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdVenta.Focus();
                return;
            }

            if (!int.TryParse(txtIdVenta.Text, out int idVenta))
            {
                MessageBox.Show("El ID de venta debe ser un número válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdVenta.Focus();
                return;
            }

            try
            {
                // Verificar si la venta ya tiene guía
                entGuiaRemision guiaExistente = logGuiaRemision.Instancia.VerificarGuiaPorVenta(idVenta);
                if (guiaExistente != null && guiaExistente.estado)
                {
                    DialogResult result = MessageBox.Show(
                        $"Esta venta ya tiene una guía de remisión activa:\n\n" +
                        $"Número: {guiaExistente.numeroGuia}\n" +
                        $"Fecha: {guiaExistente.fechaEmision:dd/MM/yyyy}\n\n" +
                        $"¿Desea cargar esa guía?",
                        "Guía Existente",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    // ⛔️ ESTA PARTE FUE ELIMINADA:
                    // Ya NO se buscará ni seleccionará la guía en dgvGuiasRemision.
                    // -----------------------------------------------------------------
                    // if (result == DialogResult.Yes)
                    // {
                    //     foreach (DataGridViewRow row in dgvGuiasRemision.Rows)
                    //     {
                    //         if (Convert.ToInt32(row.Cells["colID"].Value) == guiaExistente.idGuiaRemision)
                    //         {
                    //             row.Selected = true;
                    //             dgvGuiasRemision.FirstDisplayedScrollingRowIndex = row.Index;
                    //             dgvGuiasRemision_CellClick(dgvGuiasRemision,
                    //                 new DataGridViewCellEventArgs(0, row.Index));
                    //             break;
                    //         }
                    //     }
                    // }
                    // -----------------------------------------------------------------

                    return;
                }

                // Obtener datos de la venta
                entDatosVentaGuia datosVenta = logGuiaRemision.Instancia.ObtenerDatosVentaParaGuia(idVenta);

                if (datosVenta == null)
                {
                    MessageBox.Show("No se encontró la venta especificada.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Buscar cliente por DNI
                entCliente cliente = logGuiaRemision.Instancia.BuscarClientePorDocumento(datosVenta.dniCliente);

                if (cliente != null)
                {
                    idClienteActual = cliente.idCliente;
                    txtIdCliente.Text = cliente.idCliente.ToString();
                    txtNombreCliente.Text = cliente.Nom_razonSocial;
                    txtDniRucCliente.Text = cliente.DniRucCli;
                }
                else
                {
                    txtIdCliente.Text = "0";
                    txtNombreCliente.Text = datosVenta.nombreCompleto;
                    txtDniRucCliente.Text = datosVenta.dniCliente;

                    MessageBox.Show(
                        "El cliente de esta venta no está registrado en el sistema.\n" +
                        "Debe registrar al cliente antes de generar la guía.",
                        "Cliente no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Llenar datos adicionales
                txtNumeroComprobante.Text = $"VEN-{idVenta:D6}";

                // Mostrar información de la venta
                lblInfoVenta.Text = $"Total: S/ {datosVenta.total:N2} | " +
                                    $"Método: {datosVenta.metodoPago} | " +
                                    $"Productos: {datosVenta.detalles.Count}";
                lblInfoVenta.Visible = true;

                // Cargar productos en el grid
                listaProductosGuia.Clear();
                foreach (var detalle in datosVenta.detalles)
                {
                    listaProductosGuia.Add(new entDetalleGuiaRemision
                    {
                        idProducto = detalle.idProducto,
                        nombreProducto = detalle.nombreProducto,
                        cantidad = detalle.cantidad,
                        unidadMedida = detalle.unidadMedida,
                        descripcion = $"{detalle.nombreProducto} - {detalle.cantidad} {detalle.unidadMedida}"
                    });
                }

                dgvProductosGuia.DataSource = null;
                dgvProductosGuia.DataSource = listaProductosGuia;

                MessageBox.Show("Datos de venta cargados correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Enfocar en dirección de llegada
                txtDireccionLlegada.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar venta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        // ========================================
        // GUARDAR O ACTUALIZAR GUÍA
        // ========================================
        private void btnGuardar_Click(object sender, EventArgs e)
            {
            if (!ValidarCampos())
                return;

            if (listaProductosGuia.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto a la guía de remisión.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                entGuiaRemision guia = new entGuiaRemision
                {
                    numeroGuia = txtNumeroGuia.Text.Trim(),
                    fechaEmision = dtpFechaEmision.Value,
                    fechaTransporte = dtpFechaTransporte.Value,
                    idVenta = Convert.ToInt32(txtIdVenta.Text),
                    idCliente = Convert.ToInt32(txtIdCliente.Text),
                    numeroComprobante = txtNumeroComprobante.Text.Trim(),
                    direccionPartida = txtDireccionPartida.Text.Trim(),
                    direccionLlegada = txtDireccionLlegada.Text.Trim(),
                    motivoTraslado = txtMotivoTraslado.Text.Trim(),
                    transporte = txtTransporte.Text.Trim(),
                    placaVehiculo = txtPlacaVehiculo.Text.Trim(),
                    estado = true
                };

                bool resultado = false;
                string mensaje = "";
                int idGuiaFinal = 0;

                if (btnGuardar.Text == "Guardar")
                {
                    int idGenerado = logGuiaRemision.Instancia.InsertarGuiaRemision(guia);

                    if (idGenerado > 0)
                    {
                        idGuiaFinal = idGenerado;

                        foreach (var detalle in listaProductosGuia)
                        {
                            detalle.idGuiaRemision = idGenerado;
                            logDetalleGuiaRemision.Instancia.InsertarDetalleGuia(detalle);
                        }

                        resultado = true;
                        mensaje = "Guía de remisión registrada correctamente.";
                    }
                }
                else
                {
                    guia.idGuiaRemision = idGuiaSeleccionada;
                    idGuiaFinal = idGuiaSeleccionada;

                    resultado = logGuiaRemision.Instancia.EditarGuiaRemision(guia);

                    if (resultado)
                    {
                        logDetalleGuiaRemision.Instancia.EliminarDetallesPorGuia(idGuiaSeleccionada);

                        foreach (var detalle in listaProductosGuia)
                        {
                            detalle.idGuiaRemision = idGuiaSeleccionada;
                            logDetalleGuiaRemision.Instancia.InsertarDetalleGuia(detalle);
                        }

                        mensaje = "Guía de remisión actualizada correctamente.";
                    }
                }

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                   
                    LimpiarCampos();
                    GenerarNumeroGuia();

                    }
                else
                {
                    MessageBox.Show("No se pudo guardar la guía de remisión.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // ========================================
        // BOTONES AUXILIARES
        // ========================================


        private void btnDeshabilitar_Click(object sender, EventArgs e)
            {
                
            }

            private void btnCancelar_Click(object sender, EventArgs e)
            {
                DialogResult resultado = MessageBox.Show(
                   "¿Desea cancelar la operación actual?",
                   "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    LimpiarCampos();
                    GenerarNumeroGuia();
                    btnGuardar.Text = "Guardar";
                    idGuiaSeleccionada = 0;
                }
            }

            private void btnQuitarProducto_Click(object sender, EventArgs e)
            {
                if (dgvProductosGuia.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un producto para quitar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int indice = dgvProductosGuia.SelectedRows[0].Index;
                listaProductosGuia.RemoveAt(indice);
                dgvProductosGuia.DataSource = null;
                dgvProductosGuia.DataSource = listaProductosGuia;
            }

            // ========================================
            // VALIDACIONES Y LIMPIEZAS
            // ========================================
            private bool ValidarCampos()
            {
                if (string.IsNullOrWhiteSpace(txtNumeroGuia.Text))
                {
                    MessageBox.Show("Ingrese el número de guía.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNumeroGuia.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtIdVenta.Text) || !int.TryParse(txtIdVenta.Text, out _))
                {
                    MessageBox.Show("Ingrese un ID de venta válido.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIdVenta.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtIdCliente.Text) ||
                    !int.TryParse(txtIdCliente.Text, out int idCliente) || idCliente <= 0)
                {
                    MessageBox.Show("Debe cargar los datos de un cliente válido.\nUse el botón 'Buscar Venta'.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIdVenta.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtDireccionLlegada.Text))
                {
                    MessageBox.Show("Ingrese la dirección de llegada.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDireccionLlegada.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtMotivoTraslado.Text))
                {
                    MessageBox.Show("Ingrese el motivo de traslado.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMotivoTraslado.Focus();
                    return false;
                }

                if (dtpFechaTransporte.Value < dtpFechaEmision.Value)
                {
                    MessageBox.Show("La fecha de transporte no puede ser anterior a la fecha de emisión.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpFechaTransporte.Focus();
                    return false;
                }

                return true;
            }

            private void LimpiarCampos()
            {
                idGuiaSeleccionada = 0;
                idClienteActual = 0;
                txtNumeroGuia.Clear();
                dtpFechaEmision.Value = DateTime.Now;
                dtpFechaTransporte.Value = DateTime.Now;
                txtIdVenta.Clear();
                txtIdCliente.Clear();
                txtNombreCliente.Clear();
                txtDniRucCliente.Clear();
                txtNumeroComprobante.Clear();
                txtDireccionPartida.Clear();
                txtDireccionLlegada.Clear();
                txtMotivoTraslado.Clear();
                txtTransporte.Clear();
                txtPlacaVehiculo.Clear();
                btnGuardar.Text = "Guardar";

                listaProductosGuia.Clear();
                dgvProductosGuia.DataSource = null;

                lblInfoVenta.Visible = false;
                lblInfoVenta.Text = "";
            }


        private void ImprimirGuia(object sender, PrintPageEventArgs e)
        {
            Font titulo = new Font("Arial", 16, FontStyle.Bold);
            Font normal = new Font("Arial", 10, FontStyle.Regular);

            float y = 40;

            // Encabezado
            e.Graphics.DrawString("GUÍA DE REMISIÓN", titulo, Brushes.Black, 250, y);
            y += 40;

            // DATOS PRINCIPALES
            e.Graphics.DrawString("Número: " + txtNumeroGuia.Text, normal, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Fecha Emisión: " + dtpFechaEmision.Value.ToShortDateString(), normal, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Fecha Transporte: " + dtpFechaTransporte.Value.ToShortDateString(), normal, Brushes.Black, 50, y); y += 20;

            e.Graphics.DrawString("Cliente ID: " + txtIdCliente.Text, normal, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Venta ID: " + txtIdVenta.Text, normal, Brushes.Black, 50, y); y += 20;

            e.Graphics.DrawString("Partida: " + txtDireccionPartida.Text, normal, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Llegada: " + txtDireccionLlegada.Text, normal, Brushes.Black, 50, y); y += 20;

            e.Graphics.DrawString("Motivo: " + txtMotivoTraslado.Text, normal, Brushes.Black, 50, y); y += 20;

            y += 20;
            e.Graphics.DrawString("PRODUCTOS:", titulo, Brushes.Black, 50, y);
            y += 40;

            // Detalles de productos
            foreach (var det in listaProductosGuia)
            {
                e.Graphics.DrawString(det.descripcion + "   Cant: " + det.cantidad, normal, Brushes.Black, 70, y);
                y += 20;
            }
        }

        private void btnMostrarGuias_Click(object sender, EventArgs e)
        {
            Mostrar_Guias Mostrar_Guias = new Mostrar_Guias();
            Mostrar_Guias.Show();
        }
    }
}
