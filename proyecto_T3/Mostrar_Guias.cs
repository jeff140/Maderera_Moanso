using CapaEntidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_T3
{
    public partial class Mostrar_Guias : Form
    {
      
       
            private int idGuiaSeleccionada = 0;
            private int idClienteActual = 0;
            private int idGuiaParaImprimir = 0;

            private List<entDetalleGuiaRemision> listaProductosGuia = new List<entDetalleGuiaRemision>();

            public Mostrar_Guias()
            {
                InitializeComponent();
                ConfigurarDataGridViewGuias();
                ListarGuiasRemision();   // carga inicial
            }

            // ============================================================
            // CONFIGURAR DGV
            // ============================================================
            private void ConfigurarDataGridViewGuias()
            {
                dgvGuiasRemision.AutoGenerateColumns = false;
                dgvGuiasRemision.Columns.Clear();
                dgvGuiasRemision.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvGuiasRemision.MultiSelect = false;
                dgvGuiasRemision.ReadOnly = true;
                dgvGuiasRemision.AllowUserToAddRows = false;
                dgvGuiasRemision.AllowUserToDeleteRows = false;
                dgvGuiasRemision.BackgroundColor = Color.White;
                dgvGuiasRemision.BorderStyle = BorderStyle.Fixed3D;

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "idGuiaRemision",
                    HeaderText = "ID",
                    Name = "colID",
                    Width = 50
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "numeroGuia",
                    HeaderText = "Nº Guía",
                    Name = "colNumeroGuia",
                    Width = 120
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "fechaEmision",
                    HeaderText = "F. Emisión",
                    Name = "colFechaEmision",
                    Width = 90,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "idVenta",
                    HeaderText = "ID Venta",
                    Name = "colIdVenta",
                    Width = 70
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "nombreCliente",
                    HeaderText = "Cliente",
                    Name = "colCliente",
                    Width = 180
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "direccionLlegada",
                    HeaderText = "Dirección Llegada",
                    Name = "colDireccionLlegada",
                    Width = 200
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "montoVenta",
                    HeaderText = "Monto",
                    Name = "colMonto",
                    Width = 80,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
                });

                dgvGuiasRemision.Columns.Add(new DataGridViewCheckBoxColumn
                {
                    DataPropertyName = "estado",
                    HeaderText = "Activo",
                    Name = "colEstado",
                    Width = 60
                });
            }

            // ============================================================
            // LISTAR TODAS LAS GUÍAS
            // ============================================================
            private void ListarGuiasRemision()
            {
                try
                {
                    var lista = logGuiaRemision.Instancia.ListarGuiaRemision();
                    dgvGuiasRemision.DataSource = lista;

                    if (lista.Count == 0)
                    {
                        MessageBox.Show("No hay guías de remisión registradas.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al listar guías de remisión: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // ============================================================
            // FILTRO PERSONALIZADO: POR FECHA O CLIENTE
            // ============================================================
            private void MostrarGuiasFiltrado(DateTime? fecha = null, string cliente = null)
            {
                var lista = logGuiaRemision.Instancia.ListarGuiaRemision();

                if (fecha != null)
                {
                    lista = lista
                        .Where(g => g.fechaEmision.Date == fecha.Value.Date)
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(cliente))
                {
                    lista = lista
                        .Where(g => g.nombreCliente != null &&
                                    g.nombreCliente.ToLower().Contains(cliente.ToLower()))
                        .ToList();
                }

                dgvGuiasRemision.DataSource = null;
                dgvGuiasRemision.DataSource = lista;
            }

            // ============================================================
            // BOTÓN BUSCAR POR FECHA
            // ============================================================
            private void btnFecha_Click(object sender, EventArgs e)
            {
                DateTime fecha = dtpFechaBusqueda.Value;
                MostrarGuiasFiltrado(fecha);
            }

            // ============================================================
            // BOTÓN BUSCAR POR CLIENTE
            // ============================================================
            private void btnBuscar_Click(object sender, EventArgs e)
            {
                string cliente = txtBuscarCliente.Text.Trim();
                MostrarGuiasFiltrado(null, cliente);
            }

            // ============================================================
            // BOTÓN ACTUALIZAR (RESTABLECER)
            // ============================================================
            private void btnactualizar_Click(object sender, EventArgs e)
            {
                ListarGuiasRemision();
            }
        }
    }
