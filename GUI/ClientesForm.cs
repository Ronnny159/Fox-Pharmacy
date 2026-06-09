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
    public partial class ClientesForm : Form
    {
        private readonly IClienteService _clienteService;
        private List<Cliente> _todosLosClientes;  // Para guardar copia
        private bool esBusquedaActiva = false;     // Para saber si estamos en búsqueda
        private Cliente _clienteEnEdicion = null;
        private Cliente _clienteSeleccionado = null;

        [SupportedOSPlatform("windows6.1")]
        public ClientesForm(IClienteService clienteService)
        {
            _clienteService = clienteService;
            InitializeComponent();
            CargarColores();
        }
        private void ClientesForm_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            CargarTodosLosClientes();
        }

        [SupportedOSPlatform("windows6.1")]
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
            lblRegistroCliente.ForeColor = Colores.ColorSecundario;
            lblTablaClientes.ForeColor = Colores.ColorSecundario;
            btnBuscarCliente.BackColor = Colores.ColorPrimario;
            btnEditarCliente.BackColor = Colores.ColorPrimario;
            btnRefrescar.BackColor = Color.Transparent;
            btnRegistrarCliente.BackColor = Colores.ColorPrimario;
            btnDesactivarCliente.BackColor = Colores.ColorPrimario;
        }
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarTodosLosClientes();
        }

        private void btnLimpiarBusqueda_Click_1(object sender, EventArgs e)
        {
            LimpiarBusqueda();
        }

        private void btnDesactivarCliente_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            var resultado = _clienteService.DesactivarCliente(_clienteSeleccionado.Documento);

            if (resultado.Exitoso)
            {
                MessageBox.Show(resultado.Mensaje);
                CargarTodosLosClientes(); // Refrescar el grid
                LimpiarTextos();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje);
            }
        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            // 1. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txt1erNombre.Text))
            {
                MessageBox.Show("El primer nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt1erNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txt1erApellido.Text))
            {
                MessageBox.Show("El primer apellido es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt1erApellido.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNDocumentoCliente.Text))
            {
                MessageBox.Show("El número de documento es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNDocumentoCliente.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefonoCliente.Text))
            {
                MessageBox.Show("El número de teléfono es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefonoCliente.Focus();
                return;
            }

            try
            {
                // 2. Construir el nombre completo
                string primerNombre = txt1erNombre.Text.Trim();
                string segundoNombre = txt2doNombre.Text.Trim();
                string primerApellido = txt1erApellido.Text.Trim();
                string segundoApellido = txt2doApellido.Text.Trim();

                string nombreCompleto = primerNombre;

                if (!string.IsNullOrWhiteSpace(segundoNombre))
                    nombreCompleto += " " + segundoNombre;

                nombreCompleto += " " + primerApellido;

                if (!string.IsNullOrWhiteSpace(segundoApellido))
                    nombreCompleto += " " + segundoApellido;

                // 3. Crear el objeto Cliente
                var nuevoCliente = new Cliente
                {
                    Documento = txtNDocumentoCliente.Text.Trim(),
                    NombreCompleto = nombreCompleto,
                    Telefono = txtTelefonoCliente.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtEmailCliente.Text) ? null : txtEmailCliente.Text.Trim(),
                    MedicamentoRecurrente = null,  // Opcional, si tienes un campo para esto
                    Estado = 'A',  // Activo por defecto
                    ChatId = null
                };

                // 4. Llamar al servicio
                var resultado = _clienteService.Insertar(nuevoCliente);

                // 5. Mostrar resultado
                if (resultado.Exitoso)
                {
                    MessageBox.Show(resultado.Mensaje, "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarFormulario();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CargarTodosLosClientes();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string documento = MostrarInputBox("Buscar Cliente", "Ingrese el número de documento del cliente:");

            if (!string.IsNullOrEmpty(documento))
            {
                BuscarYMostrarCliente(documento);
            }
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                int idCliente = (int)dgvClientes.SelectedRows[0].Cells["IdCliente"].Value;
                var resultado = _clienteService.ObtenerPorId(idCliente);

                if (resultado.Exitoso && resultado.Datos != null)
                {
                    _clienteSeleccionado = (Cliente)resultado.Datos;
                    CargarClienteEnTextos(_clienteSeleccionado);
                    btnEditarCliente.Enabled = true;
                }
            }
        }

        private void btnEditarCliente_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            // Construir nombre completo
            string nombreCompleto = $"{txt1erNombre.Text} {txt2doNombre.Text} {txt1erApellido.Text} {txt2doApellido.Text}".Trim();

            _clienteSeleccionado.NombreCompleto = nombreCompleto;
            _clienteSeleccionado.Telefono = txtTelefonoCliente.Text;
            _clienteSeleccionado.Correo = txtEmailCliente.Text;
            _clienteSeleccionado.Estado = chkActivo.Checked ? 'A' : 'I';

            var resultado = _clienteService.Actualizar(_clienteSeleccionado);

            if (resultado.Exitoso)
            {
                MessageBox.Show("Cliente actualizado.");
                CargarTodosLosClientes(); // tu método para recargar el grid
                LimpiarTextos();
                _clienteSeleccionado = null;
                btnEditarCliente.Enabled = false;
            }
        }



        private void LimpiarFormulario()
        {
            txt1erNombre.Clear();
            txt1erNombre.Clear();
            txt1erApellido.Clear();
            txt2doApellido.Clear();
            txtNDocumentoCliente.Clear();
            txtTelefonoCliente.Clear();
            txtEmailCliente.Clear();
            txt1erNombre.Focus();
        }

        private void ConfigurarDataGridView()
        {
            // Configuración básica
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AllowUserToResizeRows = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.GridColor = Color.LightGray;
            dgvClientes.MultiSelect = false;

            // Estilo de encabezados
            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = Colores.ColorPrimario;
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvClientes.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvClientes.ColumnHeadersHeight = 35;

            // Estilo de celdas
            dgvClientes.DefaultCellStyle.BackColor = Color.White;
            dgvClientes.DefaultCellStyle.ForeColor = Color.Black;
            dgvClientes.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dgvClientes.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvClientes.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvClientes.RowTemplate.Height = 25;

            dgvClientes.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
        }

        private void CargarTodosLosClientes()
        {
            try
            {
                var resultado = _clienteService.ObtenerTodos();

                if (!resultado.Exitoso)
                {
                    MessageBox.Show($"Error al cargar clientes: {resultado.Mensaje}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _todosLosClientes = (List<Cliente>)resultado.Datos;

                if (_todosLosClientes == null || !_todosLosClientes.Any())
                {
                    dgvClientes.DataSource = null;
                    lblTotalClientes.Text = "Total clientes: 0";
                    return;
                }

                // 👇 Filtra solo los clientes activos (Estado = 'A')
                var clientesActivos = _todosLosClientes.Where(c => c.EstaActivo).ToList();

                var clientesMostrar = clientesActivos.Select(c => new
                {
                    c.IdCliente,
                    c.Documento,
                    c.NombreCompleto,
                    c.Telefono,
                    Correo = c.Correo ?? "No registrado",
                    Estado = c.EstaActivo ? "Activo" : "Inactivo",
                    TieneTelegram = c.TieneTelegram ? "✅ Sí" : "❌ No",
                    MedicamentoRecurrente = c.MedicamentoRecurrente ?? "No registrado"
                }).ToList();

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = clientesMostrar;

                lblTotalClientes.Text = $"Total clientes: {clientesActivos.Count}";
                dgvClientes.BackgroundColor = Color.White;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void PersonalizarColumnasGrid()
        {
            if (dgvClientes.Columns.Count == 0) return;

            // Cambiar títulos de columnas
            if (dgvClientes.Columns["IdCliente"] != null)
                dgvClientes.Columns["IdCliente"].HeaderText = "ID";

            if (dgvClientes.Columns["Documento"] != null)
                dgvClientes.Columns["Documento"].HeaderText = "Documento";

            if (dgvClientes.Columns["NombreCompleto"] != null)
                dgvClientes.Columns["NombreCompleto"].HeaderText = "Nombre Completo";

            if (dgvClientes.Columns["Telefono"] != null)
                dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";

            if (dgvClientes.Columns["Correo"] != null)
                dgvClientes.Columns["Correo"].HeaderText = "Correo";

            if (dgvClientes.Columns["Estado"] != null)
            {
                dgvClientes.Columns["Estado"].HeaderText = "Estado";
                dgvClientes.Columns["Estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvClientes.Columns["TieneTelegram"] != null)
            {
                dgvClientes.Columns["TieneTelegram"].HeaderText = "Telegram";
                dgvClientes.Columns["TieneTelegram"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvClientes.Columns["MedicamentoRecurrente"] != null)
                dgvClientes.Columns["MedicamentoRecurrente"].HeaderText = "Medicamento Recurrente";

            // Ocultar columnas que no quieras mostrar (opcional)
            // dgvClientes.Columns["MedicamentoRecurrente"].Visible = false;
        }

        private void BuscarYMostrarCliente(string documento)
        {
            try
            {
                btnBuscarCliente.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;

                var resultado = _clienteService.ObtenerPorDocumento(documento);

                if (resultado.Exitoso && resultado.Datos != null)
                {
                    var cliente = (Cliente)resultado.Datos;

                    // 👇 Verificar si el cliente está activo
                    if (!cliente.EstaActivo)
                    {
                        MessageBox.Show($"El cliente '{cliente.NombreCompleto}' se encuentra desactivado.",
                            "Cliente Inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var listaResultado = new List<Cliente> { cliente };

                    esBusquedaActiva = true;

                    var clienteMostrar = listaResultado.Select(c => new
                    {
                        c.IdCliente,
                        c.Documento,
                        c.NombreCompleto,
                        c.Telefono,
                        Correo = c.Correo ?? "No registrado",
                        Estado = c.EstaActivo ? "Activo" : "Inactivo",
                        TieneTelegram = c.TieneTelegram ? "✅ Sí" : "❌ No",
                        MedicamentoRecurrente = c.MedicamentoRecurrente ?? "No registrado"
                    }).ToList();

                    dgvClientes.DataSource = null;
                    dgvClientes.DataSource = clienteMostrar;
                    PersonalizarColumnasGrid();

                    lblTotalClientes.Text = $"🔍 Resultado: 1 cliente encontrado";
                    dgvClientes.BackgroundColor = Color.LightYellow;
                    btnLimpiarBusqueda.Visible = true;
                }
                else
                {
                    MessageBox.Show($"❌ {resultado.Mensaje}", "Cliente No Encontrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dgvClientes.DataSource = null;
                    lblTotalClientes.Text = "🔍 Búsqueda sin resultados";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnBuscarCliente.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private void LimpiarBusqueda()
        {
            // Restaurar modo normal
            esBusquedaActiva = false;

            // Recargar todos los clientes
            CargarTodosLosClientes();

            // Restaurar color del grid
            dgvClientes.BackgroundColor = Color.White;

            // Ocultar botón de limpiar
            btnLimpiarBusqueda.Visible = false;

            lblTotalClientes.Text = $"Total clientes: {_todosLosClientes?.Count ?? 0}";
        }

        private void CargarClienteEnTextos(Cliente cliente)
        {
            // Limpiar primero
            txt1erNombre.Clear();
            txt2doNombre.Clear();
            txt1erApellido.Clear();
            txt2doApellido.Clear();

            var partes = cliente.NombreCompleto.Trim().Split(' ');

            if (partes.Length == 2)
            {
                // Caso: "Jose Mourinho" → Nombre y Apellido
                txt1erNombre.Text = partes[0];
                txt1erApellido.Text = partes[1];
            }
            else if (partes.Length == 3)
            {
                // Caso: "Jose Carlos Mourinho" → Nombre + SegundoNombre + Apellido
                txt1erNombre.Text = partes[0];
                txt2doNombre.Text = partes[1];
                txt1erApellido.Text = partes[2];
            }
            else if (partes.Length >= 4)
            {
                // Caso: "Jose Carlos Mourinho Santos" → 4 partes completas
                txt1erNombre.Text = partes[0];
                txt2doNombre.Text = partes[1];
                txt1erApellido.Text = partes[2];
                txt2doApellido.Text = partes[3];
            }
            else if (partes.Length == 1)
            {
                // Solo un nombre
                txt1erNombre.Text = partes[0];
            }

            txtNDocumentoCliente.Text = cliente.Documento;
            txtTelefonoCliente.Text = cliente.Telefono;
            txtEmailCliente.Text = cliente.Correo ?? "";
            chkActivo.Checked = cliente.EstaActivo;

            txtNDocumentoCliente.ReadOnly = true;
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


        //private void CargarClienteEnFormulario(Cliente cliente)
        //{
        //    // Para nombre completo, necesitas separarlo en partes
        //    SepararNombreCompleto(cliente.NombreCompleto);

        //    txtNDocumentoCliente.Text = cliente.Documento;
        //    txtTelefonoCliente.Text = cliente.Telefono;
        //    txtEmailCliente.Text = cliente.Correo ?? "";
        //    txtMedicamentoRecurrente.Text = cliente.MedicamentoRecurrente ?? "";
        //    chkActivo.Checked = cliente.EstaActivo;

        //    // Bloquear el documento (no se puede cambiar)
        //    txtNDocumentoCliente.ReadOnly = true;
        //    txtNDocumentoCliente.BackColor = Color.LightGray;
        //}

        //// Separar el nombre completo en partes (primer nombre, segundo nombre, primer apellido, segundo apellido)
        //private void SepararNombreCompleto(string nombreCompleto)
        //{
        //    if (string.IsNullOrWhiteSpace(nombreCompleto))
        //    {
        //        txt1erNombre.Clear();
        //        txt2doNombre.Clear();
        //        txt1erApellido.Clear();
        //        txt2doApellido.Clear();
        //        return;
        //    }

        //    var partes = nombreCompleto.Trim().Split(' ');

        //    // Limpiar todos
        //    txt1erNombre.Clear();
        //    txt2doNombre.Clear();
        //    txt1erApellido.Clear();
        //    txt2doApellido.Clear();

        //    if (partes.Length >= 1)
        //        txt1erNombre.Text = partes[0];

        //    if (partes.Length >= 2)
        //    {
        //        // Determinar si es segundo nombre o primer apellido
        //        // Lógica simple: si hay 3 o más partes, la segunda es segundo nombre
        //        if (partes.Length >= 3)
        //            txt2doNombre.Text = partes[1];
        //        else
        //            txt1erApellido.Text = partes[1];
        //    }

        //    if (partes.Length >= 3)
        //    {
        //        txt1erApellido.Text = partes[2];
        //    }

        //    if (partes.Length >= 4)
        //    {
        //        txt2doApellido.Text = partes[3];
        //    }
        //}

        private string ArmarNombreCompleto()
        {
            var partes = new List<string>();

            if (!string.IsNullOrWhiteSpace(txt1erNombre.Text))
                partes.Add(txt1erNombre.Text.Trim());

            if (!string.IsNullOrWhiteSpace(txt2doNombre.Text))
                partes.Add(txt2doNombre.Text.Trim());

            if (!string.IsNullOrWhiteSpace(txt1erApellido.Text))
                partes.Add(txt1erApellido.Text.Trim());

            if (!string.IsNullOrWhiteSpace(txt2doApellido.Text))
                partes.Add(txt2doApellido.Text.Trim());

            return string.Join(" ", partes);
        }

        private void LimpiarFormularioEdicion()
        {
            txt1erNombre.Clear();
            txt2doNombre.Clear();
            txt1erApellido.Clear();
            txt2doApellido.Clear();
            txtNDocumentoCliente.Clear();
            txtTelefonoCliente.Clear();
            txtEmailCliente.Clear();
            txtMedicamentoRecurrente.Clear();
        }

        private void ClientesForm_Click(object sender, EventArgs e)
        {
            LimpiarTextos();
            _clienteSeleccionado = null;
            btnEditarCliente.Enabled = false;
            dgvClientes.ClearSelection();
        }

        private void LimpiarTextos()
        {
            txt1erNombre.Clear();
            txt2doNombre.Clear();
            txt1erApellido.Clear();
            txt2doApellido.Clear();
            txtNDocumentoCliente.Clear();
            txtTelefonoCliente.Clear();
            txtEmailCliente.Clear();
            txtNDocumentoCliente.ReadOnly = false;
        }


    }
}

