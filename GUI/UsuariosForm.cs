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
        public UsuariosForm(IUsuarioService usuarioService)
        {
            InitializeComponent();
            _usuarioService = usuarioService;
            CargarColores();
            CargarListaUsuarios(); // Cargar usuarios al iniciar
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

        /// <summary>
        /// Carga la lista de usuarios desde el servicio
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

                // Convertir la lista de usuarios a DataTable para mostrar en DataGridView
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
        /// Botón para registrar nuevo usuario
        /// </summary>
        private void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            // Abrir formulario de registro (debes crearlo)
            // Por ahora mostramos un mensaje demo
            MessageBox.Show("Funcionalidad de registro - Modo Demo\n\n" +
                "En producción aquí se abriría el formulario RegistrarUsuarioForm",
                "Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Cuando tengas el formulario de registro:
            // var registroForm = Program.ServiceProvider.GetRequiredService<RegistrarUsuarioForm>();
            // registroForm.ShowDialog();
            // CargarListaUsuarios(); // Recargar después de registrar
        }

        /// <summary>
        /// Botón para editar usuario seleccionado
        /// </summary>
        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);

            MessageBox.Show($"Funcionalidad de edición - Modo Demo\n\n" +
                $"Usuario seleccionado ID: {idUsuario}\n\n" +
                "En producción aquí se abriría el formulario EditarUsuarioForm",
                "Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Botón para activar/desactivar usuario
        /// </summary>
        private void btnActivarUsuario_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para activar/desactivar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string nombreUsuario = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString();
            string estadoActual = dgvUsuarios.CurrentRow.Cells["Estado"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"¿Desea {(estadoActual == "Activo" ? "desactivar" : "activar")} al usuario '{nombreUsuario}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Aquí llamarías al servicio para cambiar estado
                MessageBox.Show($"Modo Demo: Usuario '{nombreUsuario}' {(estadoActual == "Activo" ? "desactivado" : "activado")}.\n\n" +
                    "En producción se actualizaría en la base de datos.",
                    "Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar lista para reflejar cambios
                CargarListaUsuarios();
            }
        }

        /// <summary>
        /// Botón para resetear contraseña
        /// </summary>
        private void btnResetearContraseña_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para resetear la contraseña.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreUsuario = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"¿Desea resetear la contraseña del usuario '{nombreUsuario}'?\n\n" +
                "Se establecerá una contraseña temporal.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Aquí llamarías al servicio para resetear contraseña
                MessageBox.Show($"Modo Demo: Contraseña de '{nombreUsuario}' reseteada a 'Temp123'.\n\n" +
                    "En producción se actualizaría en la base de datos.",
                    "Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Manejar clic en el botón de refrescar (si tienes uno)
        /// </summary>
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarListaUsuarios();
        }

        /// <summary>
        /// Evento para doble clic en el DataGridView (ver detalles)
        /// </summary>
        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idUsuario = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value);
                MessageBox.Show($"Ver detalles del usuario ID: {idUsuario}\n\n" +
                    "En producción aquí se mostrarían todos los detalles.",
                    "Detalles", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}