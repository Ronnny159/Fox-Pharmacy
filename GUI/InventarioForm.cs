using BLL.Interfaces;
using BLL.Services;
using Entity;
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
    public partial class InventarioForm : Form
    {
        private readonly ILoteService _loteService;
        private readonly IProductoService _productoService;
        private List<Producto> _listaProductos;
        private Lote _loteSeleccionado;


        [SupportedOSPlatform("windows")]
        public InventarioForm(ILoteService loteService, IProductoService productoService)
        {
            InitializeComponent();
            _loteService = loteService;
            _productoService = productoService;
            CargarColores();
            ConfigurarDataGridView();
            CargarProductosEnComboBox();
            CargarTodosLosLotes();
        }

        [SupportedOSPlatform("windows")]


        private void InventarioForm_Click(object sender, EventArgs e)
        {
            LimpiarFormularioYSeleccion();
        }


        private void btnAgregarLote_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (cboxCodigoProd.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCodLote.Text))
            {
                MessageBox.Show("Ingrese el código del lote.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodLote.Focus();
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecioCompra.Text, out decimal precioCompra) || precioCompra <= 0)
            {
                MessageBox.Show("El precio de compra debe ser mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioCompra.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecioVenta.Text, out decimal precioVenta) || precioVenta <= 0)
            {
                MessageBox.Show("El precio de venta debe ser mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioVenta.Focus();
                return;
            }

            if (precioVenta <= precioCompra)
            {
                MessageBox.Show("El precio de venta debe ser mayor al precio de compra.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var nuevoLote = new Lote(cantidad)
                {
                    CodigoLote = txtCodLote.Text.Trim(),
                    IdProducto = (int)cboxCodigoProd.SelectedValue,
                    FechaFabricacion = dtpFechaFabricacion.Value,
                    FechaVencimiento = dtpFechaVencimiento.Value,
                    PrecioCompra = precioCompra,
                    PrecioVenta = precioVenta,
                    Estado = 'A'
                };

                var resultado = _loteService.InsertarLote(nuevoLote);

                if (resultado.Exitoso)
                {
                    MessageBox.Show("Lote registrado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarTodosLosLotes();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            LimpiarBusqueda();
        }


        private void btnModificarLote_Click(object sender, EventArgs e)
        {
            if (_loteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un lote para modificar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                EstadoLote nuevoEstado = cboxEstado.SelectedItem.ToString() switch
                {
                    "A" => EstadoLote.Activo,
                    "B" => EstadoLote.Agotado,
                    "V" => EstadoLote.Vencido,
                    "C" => EstadoLote.EnCuarentena,
                    _ => EstadoLote.Activo
                };

                _loteSeleccionado.PrecioCompra = decimal.Parse(txtPrecioCompra.Text);
                _loteSeleccionado.PrecioVenta = decimal.Parse(txtPrecioVenta.Text);
                _loteSeleccionado.FechaFabricacion = dtpFechaFabricacion.Value;
                _loteSeleccionado.FechaVencimiento = dtpFechaVencimiento.Value;

                _loteSeleccionado.Estado = cboxEstado.SelectedItem.ToString()[0];

                var resultado = _loteService.ActualizarStock(_loteSeleccionado.IdLote, _loteSeleccionado.CantidadActual, nuevoEstado);

                if (resultado.Exitoso)
                {
                    MessageBox.Show("Lote actualizado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormularioYSeleccion();
                    CargarTodosLosLotes();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarLote_Click(object sender, EventArgs e)
        {
            string codigo = MostrarInputBox("Buscar Lote", "Ingrese el código del lote:");

            if (!string.IsNullOrEmpty(codigo))
            {
                BuscarYMostrarLote(codigo);
            }
        }

        private void btnEliminarLote_Click(object sender, EventArgs e)
        {
            if (_loteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un lote para desactivar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Validar si tiene existencias (cantidadActual > 0)
            if (_loteSeleccionado.CantidadActual > 0)
            {
                MessageBox.Show(
                    $"No se puede desactivar el lote '{_loteSeleccionado.CodigoLote}' porque aún tiene existencias.\n\n" +
                    $"Cantidad actual: {_loteSeleccionado.CantidadActual} unidades\n\n" +
                    "Primero debe vender o retirar todo el inventario del lote.",
                    "Desactivación no permitida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de desactivar el lote '{_loteSeleccionado.CodigoLote}'?\n\n" +
                $"Producto: {_loteSeleccionado.Producto?.Nombre}\n" +
                $"Cantidad actual: {_loteSeleccionado.CantidadActual} unidades",
                "Confirmar Desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                btnEliminarLote.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;

                // Usar ActualizarStock con EstadoLote.Agotado
                var resultado = _loteService.ActualizarStock(
                    _loteSeleccionado.IdLote,
                    _loteSeleccionado.CantidadActual,
                    EstadoLote.Agotado);

                if (resultado.Exitoso)
                {
                    MessageBox.Show($"Lote '{_loteSeleccionado.CodigoLote}' desactivado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarFormularioYSeleccion();
                    CargarTodosLosLotes();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEliminarLote.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private void dgvLotes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLotes.SelectedRows.Count > 0)
            {
                int idLote = (int)dgvLotes.SelectedRows[0].Cells["IdLote"].Value;

                // Buscar el lote en la lista actual en lugar de llamar al servicio
                var resultado = _loteService.ObtenerTodosActivos();
                if (resultado.Exitoso && resultado.Datos != null)
                {
                    var lotes = (List<Lote>)resultado.Datos;
                    _loteSeleccionado = lotes.FirstOrDefault(l => l.IdLote == idLote);

                    if (_loteSeleccionado != null)
                    {
                        // Cargar el producto si es necesario
                        if (_loteSeleccionado.Producto == null)
                        {
                            var resultadoProducto = _productoService.ObtenerPorId(_loteSeleccionado.IdProducto);
                            if (resultadoProducto.Exitoso && resultadoProducto.Datos != null)
                            {
                                _loteSeleccionado.Producto = (Producto)resultadoProducto.Datos;
                            }
                        }

                        CargarLoteEnFormulario(_loteSeleccionado);
                        btnModificarLote.Enabled = true;
                        btnEliminarLote.Enabled = true;
                        cboxEstado.SelectedItem = _loteSeleccionado.Estado.ToString();
                        cboxEstado.Enabled = true;
                    }
                }
            }
        }

        private void LimpiarFormulario()
        {
            cboxCodigoProd.SelectedIndex = -1;
            txtCodLote.Clear();
            txtCantidad.Text = string.Empty;
            txtPrecioCompra.Text = string.Empty;
            txtPrecioVenta.Text = string.Empty;
            dtpFechaFabricacion.Value = DateTime.Now;
            dtpFechaVencimiento.Value = DateTime.Now.AddMonths(6);
            cboxEstado.SelectedIndex = 0; // Resetear a "A"
            cboxEstado.Enabled = false; // Deshabilitar
            txtCodLote.Focus();
        }

        private void LimpiarFormularioYSeleccion()
        {
            LimpiarFormulario();
            _loteSeleccionado = null;
            btnModificarLote.Enabled = false;
            btnEliminarLote.Enabled = false;
            txtCodLote.ReadOnly = false;
            cboxCodigoProd.Enabled = true;
            cboxEstado.Enabled = false; // Deshabilitar
            cboxEstado.SelectedIndex = 0;
        }

        private void BuscarYMostrarLote(string codigo)
        {
            try
            {
                btnBuscarLote.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;

                // Buscar por código (necesitas agregar este método al servicio)
                var lotes = (List<Lote>)_loteService.ObtenerTodosActivos().Datos;
                var loteEncontrado = lotes?.FirstOrDefault(l => l.CodigoLote.Equals(codigo, StringComparison.OrdinalIgnoreCase));

                if (loteEncontrado != null)
                {
                    var listaResultado = new List<Lote> { loteEncontrado };
                    MostrarLotesEnGrid(listaResultado);
                    lblCantidadBusqueda.Text = "🔍 Resultado: 1 lote encontrado";
                    dgvLotes.BackgroundColor = Color.LightYellow;
                    btnLimpiarBusqueda.Visible = true;
                }
                else
                {
                    MessageBox.Show($"❌ Lote '{codigo}' no encontrado.", "Lote No Encontrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnBuscarLote.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private void CargarLoteEnFormulario(Lote lote)
        {
            cboxCodigoProd.SelectedValue = lote.IdProducto;
            txtCodLote.Text = lote.CodigoLote;
            txtCantidad.Text = lote.CantidadActual.ToString();
            txtPrecioCompra.Text = lote.PrecioCompra.ToString("0.##");
            txtPrecioVenta.Text = lote.PrecioVenta.ToString("0.##");
            dtpFechaFabricacion.Value = lote.FechaFabricacion;
            dtpFechaVencimiento.Value = lote.FechaVencimiento;

            cboxEstado.SelectedItem = lote.Estado.ToString();

            txtCodLote.ReadOnly = true;
            cboxCodigoProd.Enabled = false;
            cboxEstado.Enabled = true; // Habilitar para modificar
        }

        private string MostrarInputBox(string titulo, string mensaje)
        {
            Form prompt = new Form()
            {
                Width = 450,
                Height = 160,
                Text = titulo,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label label = new Label() { Text = mensaje, Left = 20, Top = 20, Width = 400 };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 400 };
            Button confirmacion = new Button() { Text = "Aceptar", Left = 250, Width = 80, Top = 85, DialogResult = DialogResult.OK };
            Button cancelar = new Button() { Text = "Cancelar", Left = 340, Width = 80, Top = 85, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(label);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmacion);
            prompt.Controls.Add(cancelar);
            prompt.AcceptButton = confirmacion;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }



        private void LimpiarBusqueda()
        {
            // Recargar todos los lotes
            CargarTodosLosLotes();

            // Restaurar color del grid
            dgvLotes.BackgroundColor = Color.White;

            // Ocultar botón de limpiar
            btnLimpiarBusqueda.Visible = false;

            lblCantidadBusqueda.Text = "";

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

            lblRegistroLote.ForeColor = Colores.ColorSecundario;
            btnAgregarLote.BackColor = Colores.ColorPrimario;
            btnBuscarLote.BackColor = Colores.ColorPrimario;
            btnModificarLote.BackColor = Colores.ColorPrimario;
            btnEliminarLote.BackColor = Colores.ColorPrimario;

        }

        private void ConfigurarDataGridView()
        {
            dgvLotes.AllowUserToAddRows = false;
            dgvLotes.AllowUserToDeleteRows = false;
            dgvLotes.ReadOnly = true;
            dgvLotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotes.RowHeadersVisible = false;
            dgvLotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLotes.MultiSelect = false;

            dgvLotes.ColumnHeadersDefaultCellStyle.BackColor = Colores.ColorPrimario;
            dgvLotes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLotes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvLotes.ColumnHeadersHeight = 35;

            dgvLotes.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dgvLotes.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvLotes.RowTemplate.Height = 25;
        }

        private void CargarProductosEnComboBox()
        {
            var resultado = _productoService.ObtenerTodos();
            if (resultado.Exitoso && resultado.Datos != null)
            {
                var productos = (IEnumerable<object>)resultado.Datos;
                _listaProductos = new List<Producto>();

                foreach (var item in productos)
                {
                    var tipo = item.GetType();
                    _listaProductos.Add(new Producto
                    {
                        IdProducto = (int)tipo.GetProperty("IdProducto").GetValue(item),
                        Nombre = (string)tipo.GetProperty("Nombre").GetValue(item),
                        Codigo = (string)(tipo.GetProperty("Codigo").GetValue(item) ?? ""),
                        Descripcion = (string)(tipo.GetProperty("Descripcion").GetValue(item) ?? ""),
                        StockMinimo = (int)tipo.GetProperty("StockMinimo").GetValue(item)
                    });
                }

                cboxCodigoProd.DataSource = null;
                cboxCodigoProd.DisplayMember = "Nombre";
                cboxCodigoProd.ValueMember = "IdProducto";
                cboxCodigoProd.DataSource = _listaProductos;
                cboxCodigoProd.SelectedIndex = -1;
            }
        }

        private void CargarTodosLosLotes()
        {
            var resultado = _loteService.ObtenerTodosActivos();
            if (resultado.Exitoso && resultado.Datos != null)
            {
                var lotes = (List<Lote>)resultado.Datos;
                MostrarLotesEnGrid(lotes);
            }
        }

        private void MostrarLotesEnGrid(List<Lote> lotes)
        {
            var lotesMostrar = new List<object>();

            foreach (var lote in lotes)
            {
                string nombreProducto = "N/A";

                // Obtener el producto si no está cargado
                if (lote.Producto == null)
                {
                    var resultado = _productoService.ObtenerPorId(lote.IdProducto);
                    if (resultado.Exitoso && resultado.Datos != null)
                    {
                        var producto = (Producto)resultado.Datos;
                        nombreProducto = producto.Nombre;
                    }
                }
                else
                {
                    nombreProducto = lote.Producto.Nombre;
                }

                lotesMostrar.Add(new
                {
                    lote.IdLote,
                    lote.CodigoLote,
                    Producto = nombreProducto,
                    lote.CantidadActual,
                    lote.CantidadInicial,
                    lote.PrecioVenta,
                    FechaVencimiento = lote.FechaVencimiento.ToString("dd/MM/yyyy"),
                    Estado = lote.EstaActivo ? "Activo" : "Inactivo",
                    DiasPorVencer = lote.DiasParaVencimiento
                });
            }

            dgvLotes.DataSource = null;
            dgvLotes.DataSource = lotesMostrar;
        }


    }
}