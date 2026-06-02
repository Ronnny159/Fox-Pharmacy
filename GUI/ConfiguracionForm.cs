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
        }

        [SupportedOSPlatform("windows")]
        private void ConfiguracionForm_Load(object sender, EventArgs e)
        {
            CargarValoresActuales();
            CargarHistorial();
        }

        [SupportedOSPlatform("windows")]
        private void CargarValoresActuales()
        {
            try
            {
                decimal descuento = _parametroService.ObtenerPorcentajeDescuentoVencimiento();
                int dias = _parametroService.ObtenerDiasVentanaCritica();

                //lblDescuentoActual.Text = $"Descuento actual: {(descuento * 100):F0}%";
                nudDescuento.Value = (int)(descuento * 100);

                //lblDiasActual.Text = $"Días ventana crítica actual: {dias} días";
                nudDias.Value = dias;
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
                var resultado = _auditoriaService.ObtenerHistorialParametros("PORCENTAJE_DESCUENTO_VENCIMIENTO");

                if (resultado.Exitoso && resultado.Datos != null)
                {
                    dgvHistorial.DataSource = null;

                    var historial = (IEnumerable<object>)resultado.Datos;
                    var datosFormateados = historial.Cast<dynamic>().Select(h => new
                    {
                        Fecha = ((string)h.FechaCambio),
                        Anterior = ((string)h.ValorAnterior),
                        Nuevo = ((string)h.ValorNuevo),
                        Motivo = ((string)h.Motivo),
                        Usuario = ((string)h.ModificadoPor ?? "Sistema")
                    }).ToList();

                    dgvHistorial.DataSource = datosFormateados;
                }
            }
            catch
            {
                // Silencioso si no hay datos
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
                decimal nuevoDescuento = nudDescuento.Value / 100m;
                string ip = ObtenerIPLocal();

                var resultado = _parametroService.ActualizarDescuentoGeneral(
                    nuevoDescuento, _usuarioId, txtMotivo.Text.Trim(), ip);

                if (!resultado.Exitoso)
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(resultado.Mensaje, "Éxito",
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
    }
}
