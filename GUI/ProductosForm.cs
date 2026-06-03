using BLL.Interfaces;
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
    public partial class ProductosForm : Form
    {
        private readonly IProductoService _productoService;
        private BindingSource bindingSourceProductos;
        private List<Producto> todosLosProductos;
        private bool esBusquedaActiva = false;


        [SupportedOSPlatform("windows")]
        public ProductosForm(IProductoService productoService)
        {
            _productoService = productoService;
            InitializeComponent();
            CargarColores();
            ConfigurarDataGridView();
            CargarTodosLosProductos();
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

            btnAgregarProducto.BackColor = Colores.ColorPrimario;
            btnDetallesProducto.BackColor = Colores.ColorPrimario;
            btnEliminarProductos.BackColor = Colores.ColorPrimario;
            btnBuscarPorCodigo.BackColor = Colores.ColorPrimario;
            btnLimpiarBusqueda.BackColor = Colores.ColorPrimario;
            lblAgregarProductos.ForeColor = Colores.ColorSecundario;
            lblTablaProductos.ForeColor = Colores.ColorSecundario;

        }
        [SupportedOSPlatform("windows")]
        private void btnDetallesProducto_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar si hay una fila seleccionada
                if (dgvProductos.CurrentRow == null)
                {
                    MessageBox.Show("Por favor, seleccione un producto primero.",
                        "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener la fila seleccionada
                DataGridViewRow filaSeleccionada = dgvProductos.CurrentRow;

                // Extraer los datos según las columnas que tengas
                int id = Convert.ToInt32(filaSeleccionada.Cells["IdProducto"].Value);
                string nombre = filaSeleccionada.Cells["Nombre"].Value.ToString();
                int stock = Convert.ToInt32(filaSeleccionada.Cells["StockMinimo"].Value);
                string descripcion = filaSeleccionada.Cells["Descripcion"].Value.ToString();

                // Mostrar detalles (puedes usar MessageBox o un formulario)
                MessageBox.Show($"ID: {id}\n" +
                               $"Producto: {nombre}\n" +
                               $"Stock: {stock}\n" +
                               $"Descripción: {descripcion}",
                               "Detalles del Producto",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar detalles: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            // Validar que todos los campos estén llenos
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El código del producto es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (int.Parse(txtStock.Text) < 0)
            {
                MessageBox.Show("El stock mínimo no puede ser negativo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Crear objeto Producto con los datos del formulario
                var nuevoProducto = new Producto
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    StockMinimo = int.Parse(txtStock.Text.Trim()),
                    Descripcion = txtDescripcion.Text.Trim(),
                    EsControlado = chkControlado.Checked ? 'S' : 'N',
                    DescuentoProximidadVencimiento = chkDescuentoPersonalizado.Checked
                        ? int.Parse(txtDescuentoPersonalizado.Text) / 100
                        : null,
                    Estado = 'A'  // Activo por defecto
                };

                // Llamar al servicio para guardar
                var resultado = _productoService.Insertar(nuevoProducto);

                if (resultado.Exitoso)
                {
                    MessageBox.Show("Producto creado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpiar formulario
                    LimpiarFormularioProducto();

                    // Refrescar lista de productos si existe
                    CargarTodosLosProductos();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear producto: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormularioProducto()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkControlado.Checked = false;
            txtStock.Clear();
            chkDescuentoPersonalizado.Checked = false;
            txtDescuentoPersonalizado.Clear();
            txtCodigo.Focus();
        }


        /// <summary>
        /// Configurar el DataGridView (estilos, columnas, etc.)
        /// </summary>
        private void ConfigurarDataGridView()
        {
            // Configuración básica
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AllowUserToResizeRows = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.GridColor = Color.LightGray;

            // Estilo de encabezados
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvProductos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProductos.ColumnHeadersHeight = 35;

            // Estilo de celdas
            dgvProductos.DefaultCellStyle.BackColor = Color.White;
            dgvProductos.DefaultCellStyle.ForeColor = Color.Black;
            dgvProductos.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dgvProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(173, 216, 230);
            dgvProductos.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvProductos.RowTemplate.Height = 25;

            // Filas alternadas
            dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
        }

        /// <summary>
        /// Función principal para cargar todos los productos
        /// </summary>
        private void CargarTodosLosProductos()
        {
            try
            {

                // Llamar al servicio
                var resultado = _productoService.ObtenerTodos();

                if (!resultado.Exitoso)
                {
                    MessageBox.Show($"Error al cargar productos: {resultado.Mensaje}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Los datos vienen en resultado.Datos (son los objetos anónimos)
                var productos = (IEnumerable<object>)resultado.Datos;

                if (productos == null || !productos.Any())
                {
                    dgvProductos.DataSource = null;
                    MessageBox.Show("No hay productos para mostrar.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Asignar al DataGridView
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productos.ToList();

                // Personalizar columnas después de asignar los datos
                PersonalizarColumnasGrid();

                // Mostrar cantidad en label o status
                lblCantidad.Text = $"Total: {productos.Count()} producto(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al cargar productos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Personalizar cómo se muestran las columnas
        /// </summary>
        private void PersonalizarColumnasGrid()
        {
            if (dgvProductos.Columns.Count == 0) return;

            // Deshabilitar AutoSizeColumnsMode temporalmente
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            try
            {
                // Configuración de columnas que SI quieres mostrar (segunda foto)
                var columnasAMostrar = new Dictionary<string, (string headerText, int width)>
        {
            { "IdProducto", ("ID", 60) },
            { "Codigo", ("Código", 100) },
            { "Nombre", ("Producto", 200) },
            { "Descripcion", ("Descripción", 150) },
            { "EsControlado", ("Controlado", 80) },
            { "StockMinimo", ("Stock Mínimo", 100) },
            { "DescuentoProximidadVencimiento", ("Valor Descuento", 120) },
            { "EtiquetaDescuento", ("Tipo Descuento", 120) }
        };

                // Configurar columnas que NO quieres mostrar (primera foto)
                var columnasAOcultar = new HashSet<string>
        {
            "Estado", "EstaActivo", "UsaDescuentoPersonalizado", "Tipo Descuento", "Lotes", "FechaCreacion", "EsControladoBool"
        };

                foreach (DataGridViewColumn column in dgvProductos.Columns)
                {
                    if (esBusquedaActiva)
                    {
                        // ✅ MODO BÚSQUEDA: Ocultar columnas no deseadas
                        if (columnasAOcultar.Contains(column.Name))
                        {
                            column.Visible = false;
                        }
                        else if (columnasAMostrar.ContainsKey(column.Name))
                        {
                            // Mostrar y personalizar las columnas que queremos
                            column.Visible = true;
                            var (headerText, width) = columnasAMostrar[column.Name];
                            column.HeaderText = headerText;
                            column.Width = width;
                        }
                    }
                    else
                    {
                        // ✅ MODO NORMAL: Mostrar todas las columnas
                        column.Visible = true;

                        // Personalizar solo las columnas que están en el diccionario
                        if (columnasAMostrar.ContainsKey(column.Name))
                        {
                            var (headerText, width) = columnasAMostrar[column.Name];
                            column.HeaderText = headerText;
                            column.Width = width;
                        }
                    }
                }
            }
            finally
            {
                // Restaurar AutoSizeColumnsMode
                dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        /// <summary>
        /// Evento del botón para cargar/refrescar productos
        /// </summary>
        private void btnCargarProductos_Click(object sender, EventArgs e)
        {
            CargarTodosLosProductos();
        }

        /// <summary>
        /// Evento Load del formulario - Carga automática al abrir
        /// </summary>
        private void ProductosForm_Load(object sender, EventArgs e)
        {
            CargarTodosLosProductos();
        }

        private void btnBuscarPorCodigo_Click(object sender, EventArgs e)
        {
            string codigo = MostrarInputBox("Buscar Producto", "Ingrese el código del producto:");

            if (!string.IsNullOrEmpty(codigo))
            {
                BuscarYMostrarProducto(codigo);

            }
        }

        private void BuscarYMostrarProducto(string codigo)
        {
            try
            {
                btnBuscarPorCodigo.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;

                var resultado = _productoService.ObtenerPorCodigo(codigo);

                if (resultado.Exitoso && resultado.Datos != null)
                {
                    var producto = resultado.Datos as Producto;
                    var listaResultado = new List<Producto> { producto };

                    // ✅ Activar modo búsqueda
                    esBusquedaActiva = true;

                    // Asignar datos
                    dgvProductos.DataSource = null;
                    dgvProductos.DataSource = listaResultado;

                    // ✅ Personalizar columnas según el modo
                    PersonalizarColumnasGrid();

                    lblCantidad.Text = $"🔍 Resultado: 1 producto encontrado";
                    dgvProductos.BackgroundColor = Color.LightYellow;
                    btnLimpiarBusqueda.Visible = true;
                }
                else
                {
                    MessageBox.Show($"❌ {resultado.Mensaje}", "Producto No Encontrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dgvProductos.DataSource = null;
                    lblCantidad.Text = "🔍 Búsqueda sin resultados";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnBuscarPorCodigo.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private string MostrarInputBox(string titulo, string mensaje)
        {
            Form inputForm = new Form();
            inputForm.Text = titulo;
            inputForm.Size = new Size(300, 150);
            inputForm.StartPosition = FormStartPosition.CenterParent;

            Label label = new Label();
            label.Text = mensaje;
            label.Location = new Point(20, 20);
            label.Size = new Size(250, 20);

            TextBox textBox = new TextBox();
            textBox.Location = new Point(20, 50);
            textBox.Size = new Size(200, 20);

            Button button = new Button();
            button.Text = "Aceptar";
            button.Location = new Point(145, 80);
            button.DialogResult = DialogResult.OK;

            inputForm.Controls.Add(label);
            inputForm.Controls.Add(textBox);
            inputForm.Controls.Add(button);

            string resultado = "";
            button.Click += (sender, e) =>
            {
                resultado = textBox.Text;
                inputForm.Close();
            };

            inputForm.ShowDialog();
            return resultado;
        }
        private void ProcesarValor(string valor)
        {
            // Aquí pones la lógica que necesita leer el valor
            if (int.TryParse(valor, out int numero))
            {
                MessageBox.Show($"Número recibido: {numero}");
                // Tu código aquí...
            }
            else
            {
                MessageBox.Show($"Texto recibido: {valor}");
                // Tu código aquí...
            }
        }

        private void btnEliminarProductos_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar selección
                if (dgvProductos.SelectedRows.Count == 0 && dgvProductos.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un producto para eliminar.",
                        "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Obtener la fila seleccionada (prioriza SelectedRows si hay múltiples)
                DataGridViewRow filaSeleccionada = dgvProductos.SelectedRows.Count > 0 ?
                    dgvProductos.SelectedRows[0] : dgvProductos.CurrentRow;

                // Validar que la celda del ID no sea null
                if (filaSeleccionada.Cells["IdProducto"].Value == null)
                {
                    MessageBox.Show("No se pudo obtener el ID del producto.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idProducto = Convert.ToInt32(filaSeleccionada.Cells["IdProducto"].Value);
                string nombreProducto = filaSeleccionada.Cells["Nombre"].Value?.ToString() ?? "Sin nombre";
                string codigoProducto = filaSeleccionada.Cells["Codigo"]?.Value?.ToString() ?? "N/A";

                // Confirmación personalizada
                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar el siguiente producto?\n\n" +
                    $"📦 Código: {codigoProducto}\n" +
                    $"📝 Nombre: {nombreProducto}\n" +
                    $"🔢 ID: {idProducto}\n\n" +
                    $"⚠️ ADVERTENCIA:\n" +
                    $"• Se verificará si tiene lotes activos\n" +
                    $"• Si tiene lotes activos NO se podrá eliminar\n" +
                    $"• Esta acción es irreversible\n\n" +
                    $"¿Desea continuar?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (resultado == DialogResult.Yes)
                {
                    // Mostrar indicador de carga
                    Cursor.Current = Cursors.WaitCursor;
                    btnEliminarProductos.Enabled = false;

                    try
                    {
                        // Llamar a la función Eliminar
                        var resultadoOperacion = _productoService.Eliminar(idProducto);

                        if (resultadoOperacion.Exitoso)
                        {
                            // Éxito - mostrar mensaje del servicio
                            MessageBox.Show($"✅ {resultadoOperacion.Mensaje}",
                                "Eliminación exitosa",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Recargar el DataGridView
                            CargarTodosLosProductos();
                        }
                        else
                        {
                            // Error - mostrar el mensaje que viene del servicio
                            // (incluye los mensajes de lotes activos o producto no encontrado)
                            MessageBox.Show($"❌ {resultadoOperacion.Mensaje}",
                                "No se puede eliminar",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                        btnEliminarProductos.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}",
                    "Error del sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Habilitar botón nuevamente en caso de error
                btnEliminarProductos.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            // ✅ Desactivar modo búsqueda
            esBusquedaActiva = false;

            // Recargar todos los productos
            CargarTodosLosProductos();

            // Restaurar colores
            dgvProductos.BackgroundColor = SystemColors.Window;
            btnLimpiarBusqueda.Visible = false;
        }
    }

}

