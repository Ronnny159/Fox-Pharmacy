// GUI/ReportesForm.cs
using BLL.DTOs;
using BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    [SupportedOSPlatform("windows")]
    public partial class ReportesForm : Form
    {
        private readonly IBIService _biService;
        private readonly IParametroService _parametroService;
        private DataTable _tablaReporte;

        private class TipoReporte
        {
            public string Id { get; set; } = string.Empty;
            public string Nombre { get; set; } = string.Empty;
            public string Descripcion { get; set; } = string.Empty;
            public bool RequiereFechas { get; set; }
            public string Icono { get; set; } = string.Empty;
            public override string ToString() => $"{Icono} {Nombre}";
        }

        public ReportesForm(IBIService biService, IParametroService parametroService)
        {
            InitializeComponent();
            _biService = biService;
            _parametroService = parametroService;
            CargarColores();
            ConfigurarDataGridView();
            CargarTiposReporte();
            ConfigurarPlaceholders();
            this.Load += ReportesForm_Load;  // ✅ Agregar esto
        }

        private void gridReporte_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtFechaInicio_TextChanged(object sender, EventArgs e) { }
        private void txtFechaFinal_TextChanged(object sender, EventArgs e) { }

        private void cboxTipoReporte_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboxTipoReporte.SelectedItem is TipoReporte tipo)
            {
                bool requiereFechas = tipo.RequiereFechas;

                txtFechaInicio.Enabled = requiereFechas;
                txtFechaFinal.Enabled = requiereFechas;
                label3.Enabled = requiereFechas;
                label4.Enabled = requiereFechas;

                if (requiereFechas)
                {
                    if (string.IsNullOrWhiteSpace(txtFechaInicio.Text))
                        txtFechaInicio.Text = DateTime.Today.AddDays(-30).ToString("dd/MM/yyyy");
                    if (string.IsNullOrWhiteSpace(txtFechaFinal.Text))
                        txtFechaFinal.Text = DateTime.Today.ToString("dd/MM/yyyy");
                }
                else
                {
                    txtFechaInicio.Text = "";
                    txtFechaFinal.Text = "";
                }

                lblReporte.Text = $"{tipo.Icono} {tipo.Nombre}";
                gridReporte.DataSource = null;
            }
        }

        private async void btnGenerarReporte_Click_1(object sender, EventArgs e)
        {
            if (cboxTipoReporte.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tipo = (TipoReporte)cboxTipoReporte.SelectedItem;

            DateTime fechaInicio = DateTime.Today.AddDays(-30);
            DateTime fechaFin = DateTime.Today;

            if (tipo.RequiereFechas)
            {
                if (string.IsNullOrWhiteSpace(txtFechaInicio.Text) || string.IsNullOrWhiteSpace(txtFechaFinal.Text))
                {
                    MessageBox.Show("Ingrese ambas fechas (inicio y fin) para el reporte de ventas.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!DateTime.TryParseExact(txtFechaInicio.Text, new[] { "dd/MM/yyyy", "d/MM/yyyy", "dd/M/yyyy" },
                    null, System.Globalization.DateTimeStyles.None, out fechaInicio))
                {
                    MessageBox.Show("Ingrese una fecha de inicio válida (DD/MM/AAAA).\nEjemplo: 01/01/2024", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFechaInicio.Focus();
                    return;
                }

                if (!DateTime.TryParseExact(txtFechaFinal.Text, new[] { "dd/MM/yyyy", "d/MM/yyyy", "dd/M/yyyy" },
                    null, System.Globalization.DateTimeStyles.None, out fechaFin))
                {
                    MessageBox.Show("Ingrese una fecha final válida (DD/MM/AAAA).\nEjemplo: 31/12/2024", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFechaFinal.Focus();
                    return;
                }

                if (fechaInicio > fechaFin)
                {
                    MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha final.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if ((fechaFin - fechaInicio).TotalDays > 366)
                {
                    MessageBox.Show("El rango máximo permitido es de 366 días.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                btnGenerarReporte.Enabled = false;
                btnGenerarReporte.Text = "⏳ Generando reporte...";
                gridReporte.DataSource = null;
                _tablaReporte = null;

                ResultadoOperacion resultado = null;

                switch (tipo.Id)
                {
                    case "TOP_PRODUCTOS":
                        var resultadoTop = await Task.Run(() => _biService.ObtenerTopProductos(10, "MAYOR"));
                        // ✅ Depuración
                        MessageBox.Show($"Exitoso: {resultadoTop.Exitoso}\nMensaje: {resultadoTop.Mensaje}\nDatos null: {resultadoTop.Datos == null}");
                        resultado = resultadoTop;
                        break;
                    case "BOTTOM_PRODUCTOS":
                        resultado = await Task.Run(() => _biService.ObtenerTopProductos(10, "MENOR"));
                        break;
                    case "VENTAS_PERIODO":
                        resultado = await Task.Run(() => _biService.ObtenerResumenVentas(fechaInicio, fechaFin));
                        break;
                    case "PRODUCTOS_VENCER":
                        // ✅ Ya no envía días, usa el parámetro de sistema internamente
                        resultado = await Task.Run(() => _biService.ObtenerProductosPorVencer(30)); // o el valor que quieras
                        break;
                    case "RESUMEN_INVENTARIO":
                        resultado = await Task.Run(() => _biService.ObtenerResumenInventario());
                        break;
                    case "PARAMETROS_SISTEMA":
                        resultado = await Task.Run(() => _biService.ObtenerParametrosSistema());
                        break;
                }

                if (resultado == null || !resultado.Exitoso)
                {
                    MessageBox.Show(resultado?.Mensaje ?? "Error al generar el reporte.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (resultado.Datos == null)
                {
                    MessageBox.Show("No hay datos para mostrar en este reporte.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MostrarReporte(tipo.Id, resultado.Datos);

                if (tipo.RequiereFechas)
                    lblReporte.Text = $"{tipo.Icono} {tipo.Nombre} ({fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy})";
                else
                    lblReporte.Text = $"{tipo.Icono} {tipo.Nombre}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerarReporte.Enabled = true;
                btnGenerarReporte.Text = "Generar Reporte";
            }
        }

        private void ReportesForm_Load(object sender, EventArgs e)
        {
            // Configurar fecha por defecto
            txtFechaInicio.Text = DateTime.Today.AddDays(-30).ToString("dd/MM/yyyy");
            txtFechaFinal.Text = DateTime.Today.ToString("dd/MM/yyyy");
        }

        private void ConfigurarDataGridView()
        {
            gridReporte.AllowUserToAddRows = false;
            gridReporte.AllowUserToDeleteRows = false;
            gridReporte.ReadOnly = true;
            gridReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReporte.BackgroundColor = Color.White;
            gridReporte.RowHeadersVisible = false;
            gridReporte.RowTemplate.Height = 30;

            gridReporte.ColumnHeadersDefaultCellStyle.BackColor = Colores.ColorPrimario;
            gridReporte.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridReporte.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridReporte.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridReporte.ColumnHeadersHeight = 35;

            gridReporte.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            gridReporte.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            gridReporte.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
        }

        private void CargarTiposReporte()
        {
            var tiposReporte = new List<TipoReporte>
            {
                new TipoReporte { Id = "TOP_PRODUCTOS", Nombre = "Top Productos más Vendidos", Descripcion = "Muestra los 10 productos con mayor volumen de ventas en el último año", RequiereFechas = false, Icono = "🏆" },
                new TipoReporte { Id = "BOTTOM_PRODUCTOS", Nombre = "Productos de Baja Rotación", Descripcion = "Muestra los 10 productos con menor volumen de ventas en el último año", RequiereFechas = false, Icono = "📉" },
                new TipoReporte { Id = "VENTAS_PERIODO", Nombre = "Resumen de Ventas por Período", Descripcion = "Muestra el detalle de ventas diarias en un rango de fechas específico", RequiereFechas = true, Icono = "💰" },
                new TipoReporte { Id = "PRODUCTOS_VENCER", Nombre = "Productos Próximos a Vencer", Descripcion = "Muestra los productos que vencen según la ventana crítica configurada", RequiereFechas = false, Icono = "⚠️" },
                new TipoReporte { Id = "RESUMEN_INVENTARIO", Nombre = "Resumen de Inventario", Descripcion = "Muestra el estado actual del inventario y valores totales", RequiereFechas = false, Icono = "📦" },
                new TipoReporte { Id = "PARAMETROS_SISTEMA", Nombre = "Parámetros del Sistema", Descripcion = "Muestra la configuración actual del sistema", RequiereFechas = false, Icono = "⚙️" }
            };

            cboxTipoReporte.DataSource = tiposReporte;
            cboxTipoReporte.DisplayMember = "ToString";
            cboxTipoReporte.ValueMember = "Id";
            cboxTipoReporte.SelectedIndex = 0;
        }

        private void ConfigurarPlaceholders()
        {
            txtFechaInicio.Text = DateTime.Today.AddDays(-30).ToString("dd/MM/yyyy");
            txtFechaFinal.Text = DateTime.Today.ToString("dd/MM/yyyy");
        }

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
            lblReporte.ForeColor = Colores.ColorPrimario;
            lblReportesTitulo.ForeColor = Colores.ColorPrimario;
            btnGenerarReporte.BackColor = Colores.ColorSecundario;
        }


        private void MostrarReporte(string tipoReporte, object datos)
        {
            // ✅ Forzar generación automática de columnas
            gridReporte.AutoGenerateColumns = true;
            gridReporte.Columns.Clear();

            _tablaReporte = new DataTable();

            switch (tipoReporte)
            {
                case "TOP_PRODUCTOS":
                case "BOTTOM_PRODUCTOS":
                    _tablaReporte.Columns.Add("Código", typeof(string));
                    _tablaReporte.Columns.Add("Producto", typeof(string));
                    _tablaReporte.Columns.Add("Unidades Vendidas", typeof(int));
                    _tablaReporte.Columns.Add("Total Vendido", typeof(decimal));
                    _tablaReporte.Columns.Add("# Transacciones", typeof(int));
                    _tablaReporte.Columns.Add("Clasificación", typeof(string));

                    var productos = datos as IEnumerable<dynamic>;
                    if (productos != null)
                    {
                        foreach (var p in productos)
                            _tablaReporte.Rows.Add(p.CodigoProducto, p.NombreProducto, p.TotalUnidades, p.TotalIngresos, p.NumTransacciones, p.Clasificacion);
                    }
                    break;

                case "VENTAS_PERIODO":
                    _tablaReporte.Columns.Add("Fecha", typeof(string));
                    _tablaReporte.Columns.Add("Ventas", typeof(int));
                    _tablaReporte.Columns.Add("Ingresos", typeof(decimal));
                    _tablaReporte.Columns.Add("Descuentos", typeof(decimal));

                    var desglose = datos.GetType().GetProperty("DesgloseDiario")?.GetValue(datos) as IEnumerable<dynamic>;
                    if (desglose != null && desglose.Any())
                    {
                        foreach (var d in desglose)
                            _tablaReporte.Rows.Add(d.Fecha, d.NumeroVentas, d.Ingresos, d.Descuentos);
                    }

                    _tablaReporte.Rows.Add("", "", "", "");
                    _tablaReporte.Rows.Add("══════════════════════════════════════════", "════════════", "════════════", "════════════");
                    _tablaReporte.Rows.Add("📊 TOTALES", datos.GetType().GetProperty("TotalVentas")?.GetValue(datos), datos.GetType().GetProperty("TotalIngresos")?.GetValue(datos), datos.GetType().GetProperty("TotalDescuentos")?.GetValue(datos));

                    var promedio = datos.GetType().GetProperty("PromedioPorVenta")?.GetValue(datos);
                    if (promedio != null && Convert.ToDecimal(promedio) > 0)
                        _tablaReporte.Rows.Add("📈 Promedio por Venta", "", promedio, "");
                    break;

                case "PRODUCTOS_VENCER":
                    _tablaReporte.Columns.Add("Producto", typeof(string));
                    _tablaReporte.Columns.Add("Código Lote", typeof(string));
                    _tablaReporte.Columns.Add("Fecha Vencimiento", typeof(string));
                    _tablaReporte.Columns.Add("Días Restantes", typeof(int));
                    _tablaReporte.Columns.Add("Stock", typeof(int));
                    _tablaReporte.Columns.Add("Valor en Riesgo", typeof(decimal));
                    _tablaReporte.Columns.Add("Urgencia", typeof(string));

                    var lotes = datos as IEnumerable<dynamic>;
                    if (lotes != null && lotes.Any())
                    {
                        foreach (var l in lotes)
                            _tablaReporte.Rows.Add(l.NombreProducto, l.CodigoLote, l.FechaVencimiento, l.DiasRestantes, l.CantidadActual, l.ValorEnRiesgo, l.Urgencia);
                    }
                    break;

                case "RESUMEN_INVENTARIO":
                    _tablaReporte.Columns.Add("Concepto", typeof(string));
                    _tablaReporte.Columns.Add("Valor", typeof(string));

                    var resumen = datos;
                    _tablaReporte.Rows.Add("📅 Fecha de Corte", resumen.GetType().GetProperty("FechaCorte")?.GetValue(datos));
                    _tablaReporte.Rows.Add("", "");
                    _tablaReporte.Rows.Add("📊 CATÁLOGO", "");
                    _tablaReporte.Rows.Add("  • Total Productos en Catálogo", resumen.GetType().GetProperty("TotalProductosCatalogo")?.GetValue(datos));
                    _tablaReporte.Rows.Add("", "");
                    _tablaReporte.Rows.Add("📦 INVENTARIO", "");
                    _tablaReporte.Rows.Add("  • Total Lotes Activos", resumen.GetType().GetProperty("TotalLotesActivos")?.GetValue(datos));
                    _tablaReporte.Rows.Add("  • Total Lotes Agotados", resumen.GetType().GetProperty("TotalLotesAgotados")?.GetValue(datos));
                    _tablaReporte.Rows.Add("  • Total Unidades en Stock", resumen.GetType().GetProperty("TotalUnidadesEnStock")?.GetValue(datos));
                    _tablaReporte.Rows.Add("", "");
                    _tablaReporte.Rows.Add("💰 VALORES", "");
                    _tablaReporte.Rows.Add($"  • Valor Inventario (Precio Venta)", $"{resumen.GetType().GetProperty("ValorInventarioVenta")?.GetValue(datos):C}");
                    _tablaReporte.Rows.Add($"  • Valor Inventario (Precio Costo)", $"{resumen.GetType().GetProperty("ValorInventarioCosto")?.GetValue(datos):C}");
                    _tablaReporte.Rows.Add($"  • Margen Bruto Estimado", $"{resumen.GetType().GetProperty("MargenBrutoEstimado")?.GetValue(datos)}%");

                    // ✅ NUEVO: Mostrar parámetros del sistema en el reporte de inventario
                    _tablaReporte.Rows.Add("", "");
                    _tablaReporte.Rows.Add("⚙️ PARÁMETROS DEL SISTEMA", "");
                    var parametros = resumen.GetType().GetProperty("ParametrosSistema")?.GetValue(datos);
                    if (parametros != null)
                    {
                        _tablaReporte.Rows.Add("  • Descuento por Vencimiento", parametros.GetType().GetProperty("DescuentoGeneral")?.GetValue(parametros));
                        _tablaReporte.Rows.Add("  • Días Ventana Crítica", parametros.GetType().GetProperty("DiasVentanaCritica")?.GetValue(parametros));
                        _tablaReporte.Rows.Add("  • Umbral Alerta Inflación", parametros.GetType().GetProperty("UmbralAlertaInflacion")?.GetValue(parametros));
                    }
                    break;

                case "PARAMETROS_SISTEMA":
                    _tablaReporte.Columns.Add("Parámetro", typeof(string));
                    _tablaReporte.Columns.Add("Valor Actual", typeof(string));
                    _tablaReporte.Columns.Add("Descripción", typeof(string));

                    var paramsData = datos;
                    _tablaReporte.Rows.Add("PORCENTAJE_DESCUENTO_VENCIMIENTO", $"{paramsData.GetType().GetProperty("DescuentoGeneral")?.GetValue(datos):P0}", "Descuento aplicado a productos en ventana crítica");
                    _tablaReporte.Rows.Add("DIAS_VENTANA_CRITICA", paramsData.GetType().GetProperty("DiasVentanaCritica")?.GetValue(datos), "Días antes del vencimiento para aplicar descuento");
                    _tablaReporte.Rows.Add("UMBRAL_ALERTA_INFLACION", $"{paramsData.GetType().GetProperty("UmbralAlertaInflacion")?.GetValue(datos):P0}", "Porcentaje mínimo de incremento para generar alerta");
                    break;
            }

            gridReporte.DataSource = _tablaReporte;

            foreach (DataGridViewColumn col in gridReporte.Columns)
                col.AutoSizeMode = (DataGridViewAutoSizeColumnMode)DataGridViewAutoSizeColumnsMode.AllCells;
            gridReporte.AutoResizeColumns();

            if (tipoReporte == "PRODUCTOS_VENCER" && gridReporte.Columns.Contains("Urgencia"))
            {
                foreach (DataGridViewRow row in gridReporte.Rows)
                {
                    if (row.Cells["Urgencia"].Value?.ToString() == "CRÍTICA")
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                    else if (row.Cells["Urgencia"].Value?.ToString() == "ALTA")
                        row.DefaultCellStyle.BackColor = Color.LightSalmon;
                    else if (row.Cells["Urgencia"].Value?.ToString() == "MEDIA")
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }
        private bool ValidarFecha(string fecha, out DateTime fechaValida)
        {
            return DateTime.TryParseExact(fecha, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out fechaValida);
        }


        private void txtFechaInicio_Enter(object sender, EventArgs e)
        {
            if (txtFechaInicio.Text == "DD/MM/AAAA")
                txtFechaInicio.Text = "";
        }

        private void txtFechaInicio_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFechaInicio.Text))
                txtFechaInicio.Text = "DD/MM/AAAA";
        }

        private void txtFechaFinal_Enter(object sender, EventArgs e)
        {
            if (txtFechaInicio.Text == "DD/MM/AAAA")
                txtFechaInicio.Text = "";
        }

        private void txtFechaFinal_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFechaInicio.Text))
                txtFechaInicio.Text = "DD/MM/AAAA";
        }
    }
}