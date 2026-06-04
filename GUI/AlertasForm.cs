using BLL.Interfaces;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace GUI
{
    [SupportedOSPlatform("windows")]
    public partial class AlertasForm : Form
    {
        private readonly IAlertaService _alertaService;

        public AlertasForm(IAlertaService alertaService)
        {
            InitializeComponent();
            _alertaService = alertaService;
            CargarColores();
            CargarAlertas();
        }

        private void CargarAlertas()
        {
            CargarLotesProximosAVencer();
            CargarProductosStockMinimo();
            CargarProductosAgotados();
        }

        private void CargarLotesProximosAVencer()
        {
            var resultado = _alertaService.ObtenerLotesProximosAVencer(30);
            if (!resultado.Exitoso) return;

            var hoy = DateTime.Today;
            var tabla = new DataTable();
            tabla.Columns.Add("Código Lote");
            tabla.Columns.Add("ID Producto");
            tabla.Columns.Add("Vence");
            tabla.Columns.Add("Días Rest.");
            tabla.Columns.Add("Cantidad");

            foreach (Lote item in (List<Lote>)resultado.Datos)
            {
                tabla.Rows.Add(
                    item.CodigoLote,
                    item.IdProducto,
                    item.FechaVencimiento.ToString("dd/MM/yyyy"),
                    (item.FechaVencimiento.Date - hoy).Days,
                    item.CantidadActual);
            }

            gridLotesAVencer.DataSource = tabla;
            EstilarGrid(gridLotesAVencer, Color.FromArgb(255, 243, 205));
            lblLotesAVencer.Text = $"Lotes Próximos a Vencer ({tabla.Rows.Count})";
        }

        private void CargarProductosStockMinimo()
        {
            var resultado = _alertaService.ObtenerProductosStockMinimo();
            if (!resultado.Exitoso) return;

            var tabla = new DataTable();
            tabla.Columns.Add("Código");
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Stock Actual");
            tabla.Columns.Add("Stock Mínimo");

            foreach (Producto item in (List<Producto>)resultado.Datos)
            {
                tabla.Rows.Add(
                    item.Codigo,
                    item.Nombre,
                    "≤ mínimo",
                    item.StockMinimo);
            }

            gridProdStockAlMinimo.DataSource = tabla;
            EstilarGrid(gridProdStockAlMinimo, Color.FromArgb(255, 220, 185));
            lblProductosAlMinimo.Text = $"Productos con Stock al Mínimo ({tabla.Rows.Count})";
        }

        private void CargarProductosAgotados()
        {
            var resultado = _alertaService.ObtenerProductosAgotados();
            if (!resultado.Exitoso) return;

            var tabla = new DataTable();
            tabla.Columns.Add("Código");
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Stock Mínimo");

            foreach (Producto item in (List<Producto>)resultado.Datos)
            {
                tabla.Rows.Add(
                    item.Codigo,
                    item.Nombre,
                    item.StockMinimo);
            }

            gridProdAgotados.DataSource = tabla;
            EstilarGrid(gridProdAgotados, Color.FromArgb(255, 200, 200));
            lblProductosAgotados.Text = $"Productos Agotados ({tabla.Rows.Count})";
        }

        private static void EstilarGrid(DataGridView grid, Color colorFondo)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.BackColor = colorFondo;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 51, 76);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
        }

        private void CargarColores()
        {
            lblLotesAVencer.ForeColor = Colores.ColorPrimario;
            lblProductosAgotados.ForeColor = Colores.ColorPrimario;
            lblProductosAlMinimo.ForeColor = Colores.ColorPrimario;
        }

        private void gridProdStockAlMinimo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarProductosStockMinimo();
        }

        private void gridLotesAVencer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gridProdAgotados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarProductosAgotados();
        }
    }
}