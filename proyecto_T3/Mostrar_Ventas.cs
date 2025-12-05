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
    public partial class Mostrar_Ventas : Form
    {
        public Mostrar_Ventas()
        {
            InitializeComponent();
            ConfigurarDataGridViewVentas();
            ListarVentas();
        }

        private void FiltrarVentas(DateTime? fecha, string cliente)
        {
            try
            {
                DataTable dt = (DataTable)dgvVentas.DataSource;

                if (dt == null || dt.Rows.Count == 0)
                    return;

                DataView dv = dt.DefaultView;
                string filtro = "";

                
                if (fecha.HasValue)
                {
                    filtro = $"Fecha >= #{fecha.Value:MM/dd/yyyy}# AND Fecha < #{fecha.Value.AddDays(1):MM/dd/yyyy}#";
                }

                
                if (!string.IsNullOrWhiteSpace(cliente))
                {
                    if (!string.IsNullOrEmpty(filtro))
                        filtro += " AND ";

                   filtro += $"Cliente LIKE '%{cliente}%'";
                }

                dv.RowFilter = filtro;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar ventas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ConfigurarDataGridViewVentas()
        {
            dgvVentas.AutoGenerateColumns = false;
            dgvVentas.Columns.Clear();

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ID Venta", 
                HeaderText = "ID Venta",
                Width = 70
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Fecha",    
                HeaderText = "Fecha",
                Width = 90
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cliente",   
                HeaderText = "Cliente",
                Width = 180
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MetodoPago",
                HeaderText = "Método Pago",
                Width = 120
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Total",     
                HeaderText = "Total",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
        }
        private void ListarVentas()
            {
                try
                {
                    DataTable dt = LogVenta.Instancia.ListarVentas();
                    dgvVentas.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No hay ventas registradas.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al listar ventas: " + ex.Message);
                }
            }

            
            private void btnBuscarFecha_Click(object sender, EventArgs e)
            {
            try
            {
                DateTime fechaSeleccionada = dtpFecha.Value.Date;

                FiltrarVentas(fechaSeleccionada, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar por fecha: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void btnBuscarCliente_Click(object sender, EventArgs e)
            {
               
            DateTime? fecha = null;
            if (dtpFecha.Checked) 
            {
                fecha = dtpFecha.Value.Date;
            }

            string cliente = txtCliente.Text.Trim(); 

            FiltrarVentas(fecha, cliente);
        
            }

            private void btnActualizar_Click(object sender, EventArgs e)
            {
            try
            {
              
                dtpFecha.Checked = false;
                txtCliente.Clear();

               
                ListarVentas();

                MessageBox.Show("Lista de ventas actualizada correctamente.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            try
            {
              
                dtpFecha.Checked = false;
                dtpFecha.Value = DateTime.Now;
                txtCliente.Clear();

                
                DataTable dt = (DataTable)dgvVentas.DataSource;
                if (dt != null)
                {
                    dt.DefaultView.RowFilter = "";
                }

                MessageBox.Show("Filtros limpiados correctamente.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al limpiar filtros: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }
