using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Versioning;
using BLL.Interfaces;
using BLL.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Entity;

namespace GUI
{
    public partial class UsuariosForm : Form
    {
        private readonly IUsuarioService _usuarioService;
        private DataTable _tablaUsuarios;

        [SupportedOSPlatform("windows")]
        private readonly int _idAdministrador;  // ← campo

        public UsuariosForm(IUsuarioService usuarioService, int idAdministrador)  // ← parámetro
        {
            InitializeComponent();
            _usuarioService = usuarioService;
            _idAdministrador = idAdministrador;  // ← asignación
            CargarColores();
            CargarRoles();
            CargarListaUsuarios();
        }

        private void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            if (cboxRoles.SelectedItem is not RolItem rolSeleccionado)
            {
                MessageBox.Show("Seleccione un rol.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new RegistroUsuarioDTO
            {
                PrimerNombre = txt1erNombre.Text.Trim(),
                SegundoNombre = txt2doNombre.Text.Trim(),
                PrimerApellido = txt1erApellido.Text.Trim(),
                SegundoApellido = txt2doApellido.Text.Trim(),
                NombreUsuario = txtUsuario.Text.Trim(),
                Contrasena = txtContraseña.Text,
                DocumentoIdentidad = txtNDocumento.Text.Trim(),
                Rol = rolSeleccionado.Valor
            };

            var resultado = _usuarioService.Registrar(dto);

            if (resultado.Exitoso)
            {
                MessageBox.Show(resultado.Mensaje, "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarListaUsuarios(); // Reflejar el nuevo usuario en la tabla
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error al registrar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Leer datos de la fila seleccionada
            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string nombreActual = dgvUsuarios.CurrentRow.Cells["NombreCompleto"].Value.ToString()!;
            string rolActual = dgvUsuarios.CurrentRow.Cells["Rol"].Value.ToString()!;
            string estadoActual = dgvUsuarios.CurrentRow.Cells["Estado"].Value.ToString()!;

            // Pedir nuevo nombre completo
            string nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Nombre completo:", "Editar Usuario", nombreActual);

            if (string.IsNullOrWhiteSpace(nuevoNombre)) return;

            // Pedir nuevo rol
            string nuevoRolStr = Microsoft.VisualBasic.Interaction.InputBox(
                "Rol (1=Admin, 2=Cajero, 3=Farmacéutico, 4=Auditor):",
                "Editar Usuario", rolActual);

            if (!char.TryParse(nuevoRolStr, out char nuevoRol) ||
                nuevoRol is not ('1' or '2' or '3' or '4'))
            {
                MessageBox.Show("Rol inválido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO: obtener el ID del admin en sesión desde el contexto de la app


            var dto = new EditarUsuarioDTO
            {
                IdUsuario = idUsuario,
                NombreCompleto = nuevoNombre.Trim(),
                Rol = nuevoRol,
                Estado = estadoActual == "Activo" ? 'A' : 'I',
                IdAdministrador = _idAdministrador    // ← esta línea reemplaza a SesionActual
            };

            var resultado = _usuarioService.Actualizar(dto);

            if (resultado.Exitoso)
            {
                MessageBox.Show(resultado.Mensaje, "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarListaUsuarios();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActivarUsuario_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para activar/desactivar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string nombreUsuario = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString()!;
            string estadoActual = dgvUsuarios.CurrentRow.Cells["Estado"].Value.ToString()!;
            char nuevoEstado = estadoActual == "Activo" ? 'I' : 'A';

            DialogResult confirm = MessageBox.Show(
                $"¿Desea {(estadoActual == "Activo" ? "desactivar" : "activar")} al usuario '{nombreUsuario}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var resultado = _usuarioService.CambiarEstado(idUsuario, nuevoEstado, _idAdministrador);

            if (resultado.Exitoso)
            {
                MessageBox.Show(resultado.Mensaje, "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarListaUsuarios();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnResetearContraseña_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para resetear la contraseña.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string nombreUsuario = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString()!;

            // Pedir la nueva contraseña temporal
            string passwordNueva = Microsoft.VisualBasic.Interaction.InputBox(
                $"Ingrese la contraseña temporal para '{nombreUsuario}':",
                "Resetear Contraseña", "Temp1234");

            if (string.IsNullOrWhiteSpace(passwordNueva)) return;

            DialogResult confirm = MessageBox.Show(
                $"¿Confirma resetear la contraseña de '{nombreUsuario}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var resultado = _usuarioService.ResetearContrasena(idUsuario, passwordNueva, _idAdministrador);

            if (resultado.Exitoso)
            {
                MessageBox.Show(resultado.Mensaje, "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvUsuarios_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idUsuario = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value);
                MessageBox.Show($"Ver detalles del usuario ID: {idUsuario}\n\n" +
                    "En producción aquí se mostrarían todos los detalles.",
                    "Detalles", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefrescar_Click_1(object sender, EventArgs e)
        {
            CargarListaUsuarios();
        }

        private void dgvUsuarios_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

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
            lblRegistrarUsuario.ForeColor = Colores.ColorPrimario;
            lblTablaUsuarios.ForeColor = Colores.ColorPrimario;
            btnActivarUsuario.BackColor = Colores.ColorSecundario;
            btnEditarUsuario.BackColor = Colores.ColorSecundario;
            btnRegistrarUsuario.BackColor = Colores.ColorSecundario;
            btnResetearContraseña.BackColor = Colores.ColorSecundario;
        }

        private void CargarRoles()
        {
            cboxRoles.Items.Clear();
            cboxRoles.Items.Add(new RolItem('1', "Administrador"));
            cboxRoles.Items.Add(new RolItem('2', "Cajero"));
            cboxRoles.Items.Add(new RolItem('3', "Farmacéutico"));
            cboxRoles.Items.Add(new RolItem('4', "Auditor"));
            cboxRoles.SelectedIndex = 1; // Cajero por defecto
        }

        /// <summary>
        /// Carga la lista de usuarios desde el servicio y la muestra en el DataGridView.
        /// </summary>
        private void CargarListaUsuarios()
        {
            try
            {
                var resultado = _usuarioService.ObtenerTodos();

                if (!resultado.Exitoso)
                {
                    MessageBox.Show(resultado.Mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var usuarios = resultado.Datos as IEnumerable<Usuario>;
                if (usuarios == null || !usuarios.Any())
                {
                    _tablaUsuarios = new DataTable();
                    dgvUsuarios.DataSource = null;
                    MessageBox.Show("No hay usuarios registrados.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _tablaUsuarios = new DataTable();
                _tablaUsuarios.Columns.Add("IdUsuario", typeof(int));
                _tablaUsuarios.Columns.Add("NombreUsuario", typeof(string));
                _tablaUsuarios.Columns.Add("NombreCompleto", typeof(string));
                _tablaUsuarios.Columns.Add("DocumentoIdentidad", typeof(string));
                _tablaUsuarios.Columns.Add("Rol", typeof(string));
                _tablaUsuarios.Columns.Add("Estado", typeof(string));
                _tablaUsuarios.Columns.Add("EsAdministrador", typeof(bool));

                foreach (var usuario in usuarios)
                {
                    _tablaUsuarios.Rows.Add(
                        usuario.IdUsuario,
                        usuario.NombreUsuario,
                        usuario.NombreCompleto,
                        usuario.DocumentoIdentidad,
                        usuario.Rol,
                        usuario.Estado == 'A' ? "Activo" : "Inactivo",
                        usuario.EsAdministrador
                    );
                }

                dgvUsuarios.DataSource = _tablaUsuarios;
                dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia todos los campos del panel de registro.
        /// </summary>
        private void LimpiarCampos()
        {
            txt1erNombre.Clear();
            txt2doNombre.Clear();
            txt1erApellido.Clear();
            txt2doApellido.Clear();
            txtUsuario.Clear();
            txtNDocumento.Clear();
            txtContraseña.Clear();
            cboxRoles.SelectedIndex = 1;
            txt1erNombre.Focus();
        }



        // ── Clase auxiliar para el ComboBox de roles ───────────────────────────
        private class RolItem
        {
            public char Valor { get; }
            private string Nombre { get; }

            public RolItem(char valor, string nombre)
            {
                Valor = valor;
                Nombre = nombre;
            }

            public override string ToString() => Nombre;
        }

        
    }
}