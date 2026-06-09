using BLL.Interfaces;
using Entity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace GUI
{
    public partial class VentasForm : Form
    {
        // ── Servicios inyectados ────────────────────────────────────────────
        private readonly IVentaService _ventaService;
        private readonly IProductoService _productoService;
        private readonly IClienteService _clienteService;

        // ── Estado interno del formulario ───────────────────────────────────
        // El carrito almacena pares (Producto, cantidad pedida)
        private readonly List<(Producto producto, int cantidad)> _carrito = new();

        // Resultados del último search para poder recuperar el objeto seleccionado
        private List<Producto> _resultadosBusqueda = new();

        // Cliente asignado opcionalmente a la venta
        private Cliente? _clienteAsignado = null;

        // ID del usuario cajero; se establece desde MainForm vía SetUsuarioId()
        private int _usuarioId = 0;

        // ── Constructor con DI ──────────────────────────────────────────────
        [SupportedOSPlatform("windows")]
        public VentasForm(IVentaService ventaService,
                          IProductoService productoService,
                          IClienteService clienteService)
        {
            _ventaService = ventaService;
            _productoService = productoService;
            _clienteService = clienteService;

            InitializeComponent();
            CargarColores();
        }

        // Llamado por MainForm después del login para propagar el ID del cajero
        public void SetUsuarioId(int usuarioId) => _usuarioId = usuarioId;

        // ── Colores de tema (igual que los otros forms) ─────────────────────
        [SupportedOSPlatform("windows")]
        private void CargarColores()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Colores.ColorPrimario;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Colores.ColorSecundario;
                }
            }
            lblBuscar.ForeColor = Colores.ColorSecundario;
            lblCarrito.ForeColor = Colores.ColorSecundario;
            lblTablaProductos.ForeColor = Colores.ColorSecundario;
            btnAgregarProd.BackColor = Colores.ColorPrimario;
            btnAsignarCliente.BackColor = Colores.ColorPrimario;
            btnBuscarCodigo.BackColor = Colores.ColorPrimario;
            btnBuscarNombre.BackColor = Colores.ColorPrimario;
            btnCompletarVenta.BackColor = Colores.ColorPrimario;
            btnQuitarProd.BackColor = Colores.ColorPrimario;
            btnVaciarCarrito.BackColor = Colores.ColorPrimario;
        }


        private void BuscarPorCodigo(string codigo)
        {

            var resultado = _productoService.ObtenerPorCodigo(codigo);

            MessageBox.Show($"Exitoso: {resultado.Exitoso}\nMensaje: {resultado.Mensaje}\nDatos null: {resultado.Datos == null}"); // ✅ Depuración

            if (!resultado.Exitoso || resultado.Datos is null)
            {
                LimpiarResultadosBusqueda();
                return;
            }

            // ObtenerPorCodigo devuelve un único Producto
            var producto = CastearDatos<Producto>(resultado.Datos);

            if (producto is null) { LimpiarResultadosBusqueda(); return; }

            _resultadosBusqueda = new List<Producto> { producto };
            RefrescarListaBusqueda();

        }

        private void BuscarPorNombre(string nombre)
        {
            var resultado = _productoService.ObtenerPorNombre(nombre);
            if (!resultado.Exitoso || resultado.Datos is null)
            {
                LimpiarResultadosBusqueda();
                return;
            }

            // ObtenerPorNombre puede devolver un Producto o List<Producto>
            var lista = CastearDatos<List<Producto>>(resultado.Datos);
            if (lista is not null)
            {
                _resultadosBusqueda = lista;
            }
            else
            {
                var unico = CastearDatos<Producto>(resultado.Datos);
                _resultadosBusqueda = unico is not null
                    ? new List<Producto> { unico }
                    : new List<Producto>();
            }

            RefrescarListaBusqueda();
        }

        private void RefrescarListaBusqueda()
        {
            listBusqueda.Items.Clear();
            foreach (var p in _resultadosBusqueda)
                listBusqueda.Items.Add($"[{p.Codigo}] {p.Nombre}");

        }

        private void LimpiarResultadosBusqueda()
        {
            _resultadosBusqueda.Clear();
            listBusqueda.Items.Clear();
        }


        private void RefrescarCarrito()
        {
            listCarrito.Items.Clear();
            decimal totalEstimado = 0m;

            foreach (var (producto, cantidad) in _carrito)
                listCarrito.Items.Add($"{producto.Nombre}  ×{cantidad}");

            // Actualizar el label del carrito con la cantidad de ítems
            lblCarrito.Text = _carrito.Count == 0
                ? "Carrito"
                : $"Carrito ({_carrito.Count} ítem(s))";
        }


        private void ActualizarLabelCliente()
        {
            // Reutilizamos lblCarrito para mostrar el cliente asignado si lo hay
            // (o podés agregar un label dedicado en el Designer)
            if (_clienteAsignado is not null)
                btnAsignarCliente.Text = $"Cliente: {_clienteAsignado.NombreCompleto}";
            else
                btnAsignarCliente.Text = "Asignar Cliente";
        }

        
        /// <summary>
        /// Muestra un diálogo minimalista para que el usuario ingrese una cantidad.
        /// Devuelve 0 si el usuario cancela o ingresa un valor inválido.
        /// </summary>
        private int PedirCantidad(string nombreProducto)
        {
            string input = MostrarInputDialog(
                $"Cantidad para '{nombreProducto}':",
                "Cantidad",
                "1");

            if (input is null) return 0;

            if (!int.TryParse(input.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida (número entero mayor a cero).",
                    "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            return cantidad;
        }

        /// <summary>
        /// Diálogo de entrada de texto genérico construido en tiempo de ejecución.
        /// Devuelve null si el usuario presiona Cancelar.
        /// </summary>
        private string? MostrarInputDialog(string prompt, string titulo, string valorInicial = "")
        {
            using var form = new Form
            {
                Width = 400,
                Height = 160,
                Text = titulo,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label
            {
                Left = 16,
                Top = 16,
                Width = 360,
                Text = prompt,
                AutoSize = false
            };

            var txt = new TextBox
            {
                Left = 16,
                Top = 44,
                Width = 352,
                Text = valorInicial
            };

            var btnOk = new Button
            {
                Text = "Aceptar",
                Left = 208,
                Top = 80,
                Width = 80,
                DialogResult = DialogResult.OK,
                BackColor = Colores.ColorPrimario,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "Cancelar",
                Left = 296,
                Top = 80,
                Width = 80,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat
            };

            form.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            return form.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }

        /// <summary>
        /// Construye el texto del ticket a mostrar al cajero tras una venta exitosa.
        /// El objeto Datos viene del VentaService como un tipo anónimo;
        /// usamos reflexión para leerlo de forma segura.
        /// </summary>
        private string ConstruirResumenTicket(object datos)
        {
            if (datos is null) return "Venta registrada correctamente.";

            try
            {
                var t = datos.GetType();
                string factura = t.GetProperty("NumeroFactura")?.GetValue(datos)?.ToString() ?? "—";
                string fecha = t.GetProperty("FechaVenta")?.GetValue(datos)?.ToString() ?? "—";
                string subtotal = t.GetProperty("Subtotal")?.GetValue(datos)?.ToString() ?? "—";
                string descuento = t.GetProperty("DescuentoTotal")?.GetValue(datos)?.ToString() ?? "—";
                string total = t.GetProperty("Total")?.GetValue(datos)?.ToString() ?? "—";

                return $"Factura:        {factura}\n" +
                       $"Fecha:          {fecha}\n" +
                       $"─────────────────────────\n" +
                       $"Subtotal:       ${subtotal}\n" +
                       $"Descuentos:    -${descuento}\n" +
                       $"TOTAL:          ${total}\n" +
                       $"─────────────────────────\n" +
                       (_clienteAsignado is not null
                           ? $"Cliente:        {_clienteAsignado.NombreCompleto}"
                           : "Venta sin cliente");
            }
            catch
            {
                return "Venta registrada correctamente.";
            }
        }

        private void txtBuscarCodigo_TextChanged_1(object sender, EventArgs e)
        {
            //string texto = txtBuscarCodigo.Text.Trim();
            //if (texto.Length == 0)
            //{
            //    LimpiarResultadosBusqueda();
            //    return;
            //}
            //BuscarPorCodigo(texto);
        }

        private void btnBuscarCodigo_Click_1(object sender, EventArgs e)
        {
            string texto = txtBuscarCodigo.Text.Trim();
            if (string.IsNullOrEmpty(texto))
            {
                MessageBox.Show("Ingrese un código para buscar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BuscarPorCodigo(texto);
        }

        private void txtBuscaNombre_TextChanged_1(object sender, EventArgs e)
        {
            //string texto = txtBuscaNombre.Text.Trim();
            //if (texto.Length < 2) // No buscar con menos de 2 caracteres
            //{
            //    LimpiarResultadosBusqueda();
            //    return;
            //}
            //BuscarPorNombre(texto);
        }

        private void btnBuscarNombre_Click_1(object sender, EventArgs e)
        {
            string texto = txtBuscaNombre.Text.Trim();
            if (string.IsNullOrEmpty(texto))
            {
                MessageBox.Show("Ingrese un nombre para buscar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BuscarPorNombre(texto);
        }

        private void listBusqueda_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            btnAgregarProd.Enabled = listBusqueda.SelectedIndex >= 0;
        }

        private void btnAgregarProd_Click_1(object sender, EventArgs e)
        {
            if (listBusqueda.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un producto de los resultados de búsqueda.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productoSeleccionado = _resultadosBusqueda[listBusqueda.SelectedIndex];

            if (!productoSeleccionado.EstaActivo)
            {
                MessageBox.Show($"El producto '{productoSeleccionado.Nombre}' está inactivo.",
                    "Producto inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Pedir la cantidad mediante un diálogo simple
            int cantidad = PedirCantidad(productoSeleccionado.Nombre);
            if (cantidad <= 0) return; // El usuario canceló o ingresó valor inválido

            // Si el producto ya está en el carrito, actualizar cantidad
            int idx = _carrito.FindIndex(x => x.producto.IdProducto == productoSeleccionado.IdProducto);
            if (idx >= 0)
            {
                var (prod, cantActual) = _carrito[idx];
                _carrito[idx] = (prod, cantActual + cantidad);
            }
            else
            {
                _carrito.Add((productoSeleccionado, cantidad));
            }

            RefrescarCarrito();
        }

        private void btnQuitarProd_Click_1(object sender, EventArgs e)
        {
            if (listCarrito.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un producto del carrito para quitarlo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _carrito.RemoveAt(listCarrito.SelectedIndex);
            RefrescarCarrito();
        }

        private void btnVaciarCarrito_Click_1(object sender, EventArgs e)
        {
            if (_carrito.Count == 0) return;

            var confirm = MessageBox.Show("¿Desea vaciar el carrito?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            _carrito.Clear();
            _clienteAsignado = null;
            RefrescarCarrito();
            ActualizarLabelCliente();
        }

        private void listCarrito_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            btnQuitarProd.Enabled = listCarrito.SelectedIndex >= 0;
        }

        private void btnAsignarCliente_Click_1(object sender, EventArgs e)
        {
            // Pedir el documento del cliente
            string documento = MostrarInputDialog(
                "Documento del cliente (opcional):",
                "Asignar Cliente",
                _clienteAsignado?.Documento ?? "");

            if (documento is null) return; // Cancelado

            // Si el usuario borró el campo, desasignar cliente
            if (string.IsNullOrWhiteSpace(documento))
            {
                _clienteAsignado = null;
                ActualizarLabelCliente();
                return;
            }

            var resultado = _clienteService.ObtenerPorDocumento(documento.Trim());

            if (!resultado.Exitoso || resultado.Datos is null)
            {
                MessageBox.Show($"No se encontró cliente con documento '{documento}'.\n{resultado.Mensaje}",
                    "Cliente no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = CastearDatos<Cliente>(resultado.Datos);
            if (cliente is null)
            {
                MessageBox.Show("Error al leer los datos del cliente.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!cliente.EstaActivo)
            {
                MessageBox.Show($"El cliente '{cliente.NombreCompleto}' está inactivo.",
                    "Cliente inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _clienteAsignado = cliente;
            ActualizarLabelCliente();
            MessageBox.Show($"Cliente asignado: {cliente.NombreCompleto}",
                "Cliente asignado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCompletarVenta_Click_1(object sender, EventArgs e)
        {
            // ── Validaciones previas ────────────────────────────────────────
            if (_usuarioId <= 0)
            {
                MessageBox.Show("No se pudo identificar al usuario cajero. Reinicie la sesión.",
                    "Error de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío. Agregue al menos un producto.",
                    "Carrito vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Confirmación ────────────────────────────────────────────────
            string resumenCliente = _clienteAsignado is not null
                ? $"Cliente: {_clienteAsignado.NombreCompleto}\n"
                : "Venta sin cliente asignado\n";

            string resumenProductos = string.Join("\n",
                _carrito.Select(x => $"  • {x.producto.Nombre} × {x.cantidad}"));

            var confirm = MessageBox.Show(
                $"{resumenCliente}\nProductos:\n{resumenProductos}\n\n¿Confirmar venta?",
                "Confirmar Venta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // ── Llamar al servicio ──────────────────────────────────────────
            try
            {
                var items = _carrito
                    .Select(x => (x.producto.IdProducto, x.cantidad))
                    .ToList();

                int? clienteId = _clienteAsignado?.IdCliente;

                var resultado = _ventaService.RealizarVenta(items, _usuarioId, clienteId);

                if (!resultado.Exitoso)
                {
                    MessageBox.Show($"No se pudo completar la venta:\n{resultado.Mensaje}",
                        "Error en la venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ── Mostrar resumen del ticket ──────────────────────────────
                string ticket = ConstruirResumenTicket(resultado.Datos);
                MessageBox.Show(ticket, "✅ Venta Registrada",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ── Limpiar estado del formulario ───────────────────────────
                _carrito.Clear();
                _clienteAsignado = null;
                _resultadosBusqueda.Clear();
                listBusqueda.Items.Clear();
                listCarrito.Items.Clear();
                txtBuscarCodigo.Clear();
                txtBuscaNombre.Clear();
                RefrescarCarrito();
                ActualizarLabelCliente();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al registrar la venta:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Intenta castear datos anónimos o tipados al tipo T.
        /// Devuelve null si no es posible.
        /// </summary>
        private T? CastearDatos<T>(object datos) where T : class
        {
            if (datos is T directo) return directo;
            return null;
        }
    }
}