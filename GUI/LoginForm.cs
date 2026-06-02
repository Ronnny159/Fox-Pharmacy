using BLL.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace GUI
{
    [SupportedOSPlatform("windows")]
    public partial class LoginForm : Form
    {
        private readonly IUsuarioService _usuarioService;

        // Constructor con DI - recibe el servicio del contenedor
        public LoginForm(IUsuarioService usuarioService)
        {
            InitializeComponent();
            _usuarioService = usuarioService;
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtUsuario_Click(object sender, EventArgs e)
        {
            txtUsuario.BackColor = Color.White;
            panelUsuario.BackColor = Color.White;
            panelContraseña.BackColor = Color.GhostWhite;
            txtContraseña.BackColor = Color.GhostWhite;
        }

        private void txtContraseña_Click(object sender, EventArgs e)
        {
            txtUsuario.BackColor = Color.GhostWhite;
            panelUsuario.BackColor = Color.GhostWhite;
            panelContraseña.BackColor = Color.White;
            txtContraseña.BackColor = Color.White;
        }

        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            txtContraseña.UseSystemPasswordChar = false;
        }

        private void pictureBox3_MouseUp(object sender, MouseEventArgs e)
        {
            txtContraseña.UseSystemPasswordChar = true;
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            // Funcionalidad pendiente
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Funcionalidad pendiente
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones de entrada
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    MessageBox.Show("Ingrese su nombre de usuario.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContraseña.Text))
                {
                    MessageBox.Show("Ingrese su contraseña.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Autenticar mediante el servicio inyectado
                var resultado = _usuarioService.Autenticar(
                    txtUsuario.Text,
                    txtContraseña.Text);

                if (!resultado.Exitoso)
                {
                    MessageBox.Show(resultado.Mensaje, "Error de acceso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var datos = resultado.Datos;

                var propiedad = datos.GetType().GetProperty("IdUsuario");

                if (propiedad == null)
                {
                    MessageBox.Show("No se encontró IdUsuario");
                    return;
                }

                int usuarioId = (int)propiedad.GetValue(datos);

                // Crear nuevo scope para resolver MainForm (evita dispose del scope actual)
                var mainForm = Program.ServiceProvider
                    .CreateScope()
                    .ServiceProvider
                    .GetRequiredService < MainForm > ();

                mainForm.SetUsuarioId(usuarioId);

                mainForm.Show();
                this.Hide();
            }
            catch (Oracle.ManagedDataAccess.Client.OracleException ex) when (ex.Number == 1017)
            {
                MessageBox.Show(
                    "Error ORA-01017: Usuario o contraseña de Oracle incorrectos.\n\n" +
                    "Verifique:\n" +
                    "1. Que ejecutó el Script 01 como SYSDBA\n" +
                    "2. Que el usuario PHARMA_USER existe en la base de datos\n" +
                    "3. Que App.config tiene: User Id=PHARMA_USER;Password=Pharma123\n" +
                    "4. Que el SERVICE_NAME coincide con su PDB (XEPDB1 u ORCLPDB1)",
                    "Error de conexión a Oracle", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Oracle.ManagedDataAccess.Client.OracleException ex) when (ex.Number == 12541 || ex.Number == 12543)
            {
                MessageBox.Show(
                    "Error ORA-" + ex.Number + ": No se puede conectar al servidor Oracle.\n\n" +
                    "Verifique:\n" +
                    "1. Que el servicio OracleServiceXE (o OracleOraDB...) está iniciado\n" +
                    "2. Que el listener de Oracle está activo (lsnrctl status)\n" +
                    "3. Que el HOST y PORT en App.config son correctos",
                    "Servidor Oracle no disponible", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}\n\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt1erNombre_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }
    }
}