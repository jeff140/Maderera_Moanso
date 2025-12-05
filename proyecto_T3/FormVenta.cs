using CapaDatos;
using CapaEntidad;
using CapaLogica;
using proyecto_T3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_T4
{
    public partial class FormVenta : Form
    {
     
            private readonly logCliente logCliente = logCliente.Instancia;
            private readonly LogProducto logProducto = LogProducto.Instancia;
            private readonly LogVenta logVenta = LogVenta.Instancia;
            private datCliente cliente = new datCliente();

        public FormVenta()
            {
                InitializeComponent();
                CargarProductos();
                dgvProducto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                
                txtCantidad.TextChanged += (s, e) => CalcularTotal();
                txtDescuento.TextChanged += (s, e) => CalcularTotal();
               
                
            }

            private void FormVenta_Load(object sender, EventArgs e)
            {
                cboPago.DataSource = LogTipoPago.Instancia.ObtenerTiposPago();
                dgvProducto.Columns.Add("colIdProducto", "ID");
                dgvProducto.Columns.Add("colNombre", "Producto");
                dgvProducto.Columns.Add("colPrecio", "Precio");
                dgvProducto.Columns.Add("colCantidad", "Cantidad");
                dgvProducto.Columns.Add("colDescuento", "Descuento");
                dgvProducto.Columns.Add("colTotal", "Total");
            }



        private void CargarProductos()
        {
            try
            {
                
                List<entProducto> listaProductos = logProducto.ListarProducto();

                cboProducto.DataSource = listaProductos;
                cboProducto.DisplayMember = "nombreProducto"; 
                cboProducto.ValueMember = "idProducto";       
                cboProducto.SelectedIndex = -1;               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
                cboProducto.DataSource = null;
            }
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducto.SelectedValue == null || !int.TryParse(cboProducto.SelectedValue.ToString(), out int idProd))
            {
                txtPrecioProducto.Text = "0.00";
                return;
            }

            try
            {
                decimal precio = logProducto.ObtenerPrecio(idProd);
                txtPrecioProducto.Text = precio.ToString("0.00");
                CalcularTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener precio del producto: " + ex.Message);
                txtPrecioProducto.Text = "0.00";
            }
        }



        private void CalcularTotal()
            {
                decimal precio = decimal.TryParse(txtPrecioProducto.Text, out decimal p) ? p : 0;
                int cantidad = int.TryParse(txtCantidad.Text, out int c) ? c : 0;
                decimal desc = decimal.TryParse(txtDescuento.Text, out decimal d) ? d : 0;

                decimal subtotal = precio * cantidad;
                decimal total = subtotal - desc;

                txtTotal.Text = total.ToString("0.00");
            }

            private void btnAgregarProducto_Click(object sender, EventArgs e)
            {
                if (cboProducto.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un producto");
                    return;
                }

                if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
                {
                    MessageBox.Show("Cantidad inválida");
                    return;
                }

                int idProd = Convert.ToInt32(cboProducto.SelectedValue);

                dgvProducto.Rows.Add(
                    idProd,
                    cboProducto.Text,
                    txtPrecioProducto.Text,
                    txtCantidad.Text,
                    txtDescuento.Text,
                    txtTotal.Text
                );

                CalcularDescuentoAutomático();
            }

            private void btnEliminarProducto_Click(object sender, EventArgs e)
            {
                if (dgvProducto.CurrentRow != null)
                    dgvProducto.Rows.Remove(dgvProducto.CurrentRow);

                CalcularDescuentoAutomático();
            }

        private void btnBuscarDni_Click(object sender, EventArgs e)
        {
            string documento = txtDniCliente.Text.Trim();

            if (string.IsNullOrEmpty(documento))
            {
                MessageBox.Show("Ingrese un DNI o RUC", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = cliente.BuscarDni(documento);

                if (dt.Rows.Count > 0)
                {
                    
                    txtNombreCompleto.Text = dt.Rows[0]["Nom_razonSocial"].ToString();

                    MessageBox.Show($"Cliente encontrado: {txtNombreCompleto.Text}", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    txtNombreCompleto.Clear(); 
                    MessageBox.Show("Cliente no encontrado", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al buscar el cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
          
            if (dgvProducto.Rows.Count == 0)
            {
                MessageBox.Show("Agregue productos primero", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtDniCliente.Text) || string.IsNullOrEmpty(txtNombreCompleto.Text))
            {
                MessageBox.Show("Ingrese DNI y Nombre del cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Obtener IdProforma si viene de una proforma
                int? idProforma = null;
                if (!string.IsNullOrWhiteSpace(txtIdProforma.Text))
                {
                    DataTable dtProforma = LogVenta.Instancia.BuscarProformaPorNumero(txtIdProforma.Text.Trim());
                    if (dtProforma != null && dtProforma.Rows.Count > 0)
                    {
                        idProforma = Convert.ToInt32(dtProforma.Rows[0]["IdProforma"]);
                    }
                }

                // CREAR OBJETO VENTA
                EntVenta venta = new EntVenta
                {
                    FechaVenta = dtpFecha.Value,
                    Cantidad = TotalCantidad(),
                    Subtotal = TotalVenta(),
                    DescuentoTotal = TotalDescuento(),
                    Total = TotalVenta() - TotalDescuento(),
                    MetodoPago = cboPago.Text,
                    DniCliente = txtDniCliente.Text.Trim(),
                    NombreCompleto = txtNombreCompleto.Text.Trim(),
                    IdProforma = idProforma  // ⭐ AGREGAR ESTO
                };

                // INSERTAR VENTA Y OBTENER ID
                int idVenta = DatVenta.Instancia.InsertarVenta(venta);

                // INSERTAR DETALLES DE VENTA
                foreach (DataGridViewRow row in dgvProducto.Rows)
                {
                    if (row.Cells[0].Value == null)
                        continue;

                    EntDetalleVenta detalle = new EntDetalleVenta
                    {
                        IdVenta = idVenta,
                        IdProducto = Convert.ToInt32(row.Cells[0].Value),
                        Producto = row.Cells[1].Value?.ToString() ?? "",
                        PrecioUnitario = Convert.ToDecimal(row.Cells[2].Value),
                        Cantidad = Convert.ToInt32(row.Cells[3].Value),
                        Total = Convert.ToDecimal(row.Cells[5].Value),
                        IdDescuento = null
                    };

                    DatVenta.Instancia.InsertarDetalleVenta(detalle);
                }

                MessageBox.Show($"Venta registrada con éxito\nID Venta: {idVenta}" +
                               (idProforma.HasValue ? $"\nProforma: {txtIdProforma.Text}" : ""),
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar formulario
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al registrar la venta: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para limpiar el formulario
        private void LimpiarFormulario()
        {
            dgvProducto.Rows.Clear();
            txtDniCliente.Clear();
            txtNombreCompleto.Clear();
            txtIdProforma.Clear();
            txtCantidad.Clear();
            txtDescuento.Clear();
            txtPrecioProducto.Clear();
            txtTotal.Clear();
            cboProducto.SelectedIndex = -1;
            cboPago.SelectedIndex = -1;
        }


        private int TotalCantidad()
            {
                int total = 0;
                foreach (DataGridViewRow r in dgvProducto.Rows)
                    total += Convert.ToInt32(r.Cells[3].Value);
                return total;
            }

            private int TotalDescuento()
            {
                int total = 0;
                foreach (DataGridViewRow r in dgvProducto.Rows)
                    total += Convert.ToInt32(r.Cells[4].Value);
                return total;
            }

            private int TotalVenta()
            {
                int total = 0;
                foreach (DataGridViewRow r in dgvProducto.Rows)
                    total += Convert.ToInt32(Convert.ToDecimal(r.Cells[5].Value));
                return total;
            }

            private void CalcularDescuentoAutomático()
            {
                decimal suma = 0;

                foreach (DataGridViewRow row in dgvProducto.Rows)
                    suma += Convert.ToDecimal(row.Cells[5].Value);

                if (suma >= 10000) txtDescuento.Text = "20";
                else if (suma >= 5000) txtDescuento.Text = "15";
                else if (suma >= 2500) txtDescuento.Text = "10";
                else txtDescuento.Text = "0";

                CalcularTotal();
            }

            private void btnEliminarVenta_Click(object sender, EventArgs e)
            {
                MessageBox.Show("Implementación pendiente (si usas dgvVenta y tabla Ventas)");
            }

        private void btnBuscarId_Click(object sender, EventArgs e)
        {
            try
            {
                string numeroProforma = txtIdProforma.Text.Trim();

                if (string.IsNullOrWhiteSpace(numeroProforma))
                {
                    MessageBox.Show("Ingrese un número de proforma para buscar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIdProforma.Focus();
                    return;
                }

                // Buscar la proforma
                DataTable dtProforma = LogVenta.Instancia.BuscarProformaPorNumero(numeroProforma);

                if (dtProforma == null || dtProforma.Rows.Count == 0)
                {
                    MessageBox.Show($"No se encontró la proforma: {numeroProforma}",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Obtener datos de la proforma
                DataRow proforma = dtProforma.Rows[0];
                int idProforma = Convert.ToInt32(proforma["IdProforma"]);

                // Cargar datos del cliente
                txtDniCliente.Text = proforma["DniRucCli"].ToString();
                txtNombreCompleto.Text = proforma["Nom_razonSocial"].ToString();

                // Limpiar el grid de productos
                dgvProducto.Rows.Clear();

                // Obtener y cargar los items de la proforma
                DataTable dtItems = LogVenta.Instancia.ObtenerItemsProforma(idProforma);

                if (dtItems != null && dtItems.Rows.Count > 0)
                {
                    foreach (DataRow item in dtItems.Rows)
                    {
                        dgvProducto.Rows.Add(
                            item["IdProducto"],                                      // ID Producto
                            item["nombreProducto"],                                  // Nombre
                            Convert.ToDecimal(item["PrecioUnitario"]).ToString("0.00"), // Precio
                            item["Cantidad"],                                        // Cantidad
                            "0",                                                     // Descuento (0 por defecto)
                            Convert.ToDecimal(item["Subtotal"]).ToString("0.00")   // Total
                        );
                    }

                    // Calcular descuento automático basado en el total
                    CalcularDescuentoAutomático();
                }

                MessageBox.Show($"Proforma '{numeroProforma}' cargada exitosamente.\n" +
                               $"Cliente: {txtNombreCompleto.Text}\n" +
                               $"Productos cargados: {dtItems.Rows.Count}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar proforma: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void btnListar_Click(object sender, EventArgs e)
        {
            Mostrar_Ventas Mostrar_Ventas = new Mostrar_Ventas();
            Mostrar_Ventas.Show();
        }
    }
}
    

