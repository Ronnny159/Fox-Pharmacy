using BLL.Interfaces;
using BLL.Services;
using DAL.Core;
using DAL.DAO;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class ConfiguracionForm : Form
    {
        private readonly IParametroService _parametroService;
        private readonly IAuditoriaService _auditoriaService;
        private readonly int _usuarioId;

        [SupportedOSPlatform("windows")]
        public ConfiguracionForm(int usuarioId)
        {
            InitializeComponent();
            _usuarioId = usuarioId;

            IOracleConnectionFactory conexionFactory = OracleConnectionManager.Instancia;
            IParametroSistemaDAO parametroDAO = new ParametroSistemaDAO(conexionFactory);
            IHistorialParametroDAO historialParametroDAO = new HistorialParametroDAO(conexionFactory);
            IHistorialDescuentoProductoDAO historialDescuentoDAO = new HistorialDescuentoProductoDAO(conexionFactory);
            IProductoDAO productoDAO = new ProductoDAO(conexionFactory);
            IAjusteInventarioDAO ajusteDAO = new AjusteInventarioDAO(conexionFactory);

            _parametroService = new ParametroService(
                parametroDAO, historialParametroDAO, historialDescuentoDAO, productoDAO);
            _auditoriaService = new AuditoriaService(
                historialParametroDAO, historialDescuentoDAO, ajusteDAO);

            CargarColores();
            ConfigurarDataGridView();
            CargarValoresActuales();     // ✅ Mover aquí
            CargarHistorial();           // ✅ Mover aquí
        }

        [SupportedOSPlatform("windows")]
        private void CargarColores()
        {
            foreach (Control btns in this.Controls)
            {
                if (btns.GetType() == typeof(Button))
                {
                    Button btn = (Button)btns;
                    btn.BackColor = Colores.ColorPrimario;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Colores.ColorSecundario;
                }
            }

            lblTablaConfig.ForeColor = Colores.ColorPrimario;
            lblTituloConfig.ForeColor = Colores.ColorPrimario;
            btnGuardarCambios.BackColor = Colores.ColorSecundario;
            btnRestaurarCambios.BackColor = Colores.ColorSecundario;
        }

        [SupportedOSPlatform("windows")]
        private void ConfigurarDataGridView()
        {
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;
            dgvHistorial.ReadOnly = true;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.BorderStyle = BorderStyle.None;
            dgvHistorial.GridColor = Color.LightGray;

            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor = Colores.ColorPrimario;
            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistorial.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvHistorial.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHistorial.ColumnHeadersHeight = 35;

            dgvHistorial.DefaultCellStyle.BackColor = Color.White;
            dgvHistorial.DefaultCellStyle.ForeColor = Color.Black;
            dgvHistorial.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dgvHistorial.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvHistorial.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvHistorial.RowTemplate.Height = 25;

            dgvHistorial.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;

            // ✅ Configurar también el nudDias si existe
            if (nudDias != null)
            {
                nudDias.Minimum = 1;
                nudDias.Maximum = 365;
            }

            if (nudDescuento != null)
            {
                nudDescuento.Minimum = 0;
                nudDescuento.Maximum = 100;
            }
        }

        [SupportedOSPlatform("windows")]
        private void CargarValoresActuales()
        {
            try
            {
                // Obtener valores actuales
                decimal descuento = _parametroService.ObtenerPorcentajeDescuentoVencimiento();
                int dias = _parametroService.ObtenerDiasVentanaCritica();

                // Cargar en los controles
                if (nudDescuento != null)
                    nudDescuento.Value = (int)(descuento * 100);

                if (nudDias != null)
                    nudDias.Value = dias;

                // ✅ Si quieres mostrar labels informativos, descomenta:
                // lblDescuentoActual.Text = $"Descuento actual: {(descuento * 100):F0}%";
                // lblDiasActual.Text = $"Días ventana crítica actual: {dias} días";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar valores: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        [SupportedOSPlatform("windows")]
        private void CargarHistorial()
        {
            try
            {
                var resultado = _auditoriaService.ObtenerTodoHistorialParametros();

                if (resultado.Exitoso && resultado.Datos != null)
                {
                    var historial = (IEnumerable<object>)resultado.Datos;

                    var tabla = new DataTable();
                    tabla.Columns.Add("Fecha", typeof(string));
                    tabla.Columns.Add("Parametro", typeof(string));
                    tabla.Columns.Add("Anterior", typeof(string));
                    tabla.Columns.Add("Nuevo", typeof(string));
                    tabla.Columns.Add("Motivo", typeof(string));
                    tabla.Columns.Add("Usuario", typeof(string));

                    foreach (var item in historial)
                    {
                        var tipo = item.GetType();

                        var fecha = tipo.GetProperty("FechaCambio")?.GetValue(item)?.ToString() ?? "";
                        var clave = tipo.GetProperty("ClaveParametro")?.GetValue(item)?.ToString() ?? "";
                        var anterior = tipo.GetProperty("ValorAnterior")?.GetValue(item)?.ToString() ?? "";
                        var nuevo = tipo.GetProperty("ValorNuevo")?.GetValue(item)?.ToString() ?? "";
                        var motivo = tipo.GetProperty("Motivo")?.GetValue(item)?.ToString() ?? "";
                        var usuario = tipo.GetProperty("ModificadoPor")?.GetValue(item)?.ToString() ?? "Sistema";

                        tabla.Rows.Add(fecha, clave, anterior, nuevo, motivo, usuario);
                    }

                    dgvHistorial.AutoGenerateColumns = true;  // ✅ Forzar generación de columnas
                    dgvHistorial.DataSource = null;
                    dgvHistorial.DataSource = tabla;
                }
                else
                {
                    dgvHistorial.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                dgvHistorial.DataSource = null;
            }
        }

        [SupportedOSPlatform("windows")]
        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("El motivo del cambio es obligatorio para la auditoría.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotivo.Focus();
                return;
            }

            try
            {
                btnGuardarCambios.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;

                decimal nuevoDescuento = nudDescuento.Value / 100m;
                int nuevosDias = (int)nudDias.Value;
                string ip = ObtenerIPLocal();

                // Actualizar descuento
                var resultadoDescuento = _parametroService.ActualizarDescuentoGeneral(
                    nuevoDescuento, _usuarioId, txtMotivo.Text.Trim(), ip);

                if (!resultadoDescuento.Exitoso)
                {
                    MessageBox.Show(resultadoDescuento.Mensaje, "Error en descuento",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Actualizar días
                var resultadoDias = _parametroService.ActualizarDiasVentanaCritica(
                    nuevosDias, _usuarioId, txtMotivo.Text.Trim(), ip);

                if (!resultadoDias.Exitoso)
                {
                    MessageBox.Show(resultadoDias.Mensaje, "Error en días",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Configuración actualizada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtMotivo.Clear();
                CargarValoresActuales();
                CargarHistorial();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardarCambios.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        [SupportedOSPlatform("windows")]
        private void btnRestaurarCambios_Click(object sender, EventArgs e)
        {
            CargarValoresActuales();
            txtMotivo.Clear();
        }

        private string ObtenerIPLocal()
        {
            try
            {
                string host = System.Net.Dns.GetHostName();
                var ip = System.Net.Dns.GetHostEntry(host).AddressList
                    .FirstOrDefault(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                return ip?.ToString() ?? "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        // ✅ Limpiar cuando se hace clic en el formulario
        private void ConfiguracionForm_Click(object sender, EventArgs e)
        {
            txtMotivo.Clear();
        }
    }
}