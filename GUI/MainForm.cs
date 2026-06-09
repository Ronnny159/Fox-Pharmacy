using BLL.Interfaces;
using Entity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class MainForm : Form
    {
        private Button currentButton;
        private Random random;
        private int tempIndex;
        private Form activeForm;
        private int _usuarioId;
        private readonly IServiceProvider _serviceProvider;

        [SupportedOSPlatform("windows")]
        public MainForm(IServiceProvider serviceProvider, int usuarioId)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            random = new Random();
            _usuarioId = usuarioId;  // ✅ Guarda el ID
            btnCerrarFormHijo.Visible = false;
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        // Método llamado después del login exitoso para establecer el ID
        public void SetUsuarioId(int usuarioId)
        {
            _usuarioId = usuarioId;
            MessageBox.Show($"VentasForm recibió usuarioId: {_usuarioId}"); // ✅ Depuración
        }

        //Metodos y dlls
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private Color SelectThemeColor()
        {
            int index = random.Next(Colores.ListaColores.Count);
            while (tempIndex == index)
            {
                index = random.Next(Colores.ListaColores.Count);
            }
            tempIndex = index;
            string color = Colores.ListaColores[index];
            return ColorTranslator.FromHtml(color);
        }

        [SupportedOSPlatform("windows")]
        private void ActivateButton(object senderBtn)
        {
            if (senderBtn != null)
            {
                if (currentButton != (Button)senderBtn)
                {
                    DisableButton();
                    Color color = SelectThemeColor();
                    currentButton = (Button)senderBtn;
                    currentButton.BackColor = color;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Segoe UI Semilight", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    panelTitulo.BackColor = color;
                    panelLogo.BackColor = Colores.ChangeColorBrightness(color, -0.2f);
                    Colores.ColorPrimario = color;
                    Colores.ColorSecundario = Colores.ChangeColorBrightness(color, -0.2f);
                    btnCerrarFormHijo.Visible = true;
                }
            }
        }

        [SupportedOSPlatform("windows")]
        private void DisableButton()
        {
            foreach (Control previousBtn in panelMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(51, 51, 76);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new System.Drawing.Font("Segoe UI Semilight", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }

        }

        [SupportedOSPlatform("windows")]
        private void AbrirFormHijo(Form childForm, object senderBtn)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            ActivateButton(senderBtn);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panelInicio.Controls.Add(childForm);
            this.panelInicio.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitulo.Text = childForm.Text.Substring(0, childForm.Text.Length - 4).ToUpper();
        }

        [SupportedOSPlatform("windows")]
        private void Reset()
        {
            DisableButton();
            lblTitulo.Text = "INICIO";
            panelTitulo.BackColor = Color.FromArgb(0, 120, 215);
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            currentButton = null;
            btnCerrarFormHijo.Visible = false;
        }

        //buttons para forms
        [SupportedOSPlatform("windows")]
        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(_serviceProvider.GetRequiredService<ProductosForm>(), sender);
        }

        [SupportedOSPlatform("windows")]
        private void btnInventario_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(_serviceProvider.GetRequiredService < InventarioForm > (), sender);
        }

        [SupportedOSPlatform("windows6.1")]
        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(_serviceProvider.GetRequiredService < ClientesForm > (), sender);
        }

        [SupportedOSPlatform("windows")]
        private void btnVentas_Click(object sender, EventArgs e)
        {
            var ventasForm = _serviceProvider.GetRequiredService<VentasForm>();
            ventasForm.SetUsuarioId(_usuarioId);  // ✅ Pasar el ID del usuario
            AbrirFormHijo(ventasForm, sender);
        }

        [SupportedOSPlatform("windows")]
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            var usuarioService = _serviceProvider.GetRequiredService<IUsuarioService>();
            var usuariosForm = new UsuariosForm(usuarioService, _usuarioId);
            AbrirFormHijo(usuariosForm, sender);
        }

        [SupportedOSPlatform("windows")]
        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(_serviceProvider.GetRequiredService < ReportesForm > (), sender);
        }

        [SupportedOSPlatform("windows")]
        private void btnAlertas_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(_serviceProvider.GetRequiredService < AlertasForm > (), sender);
        }

        [SupportedOSPlatform("windows")]
        private void btnConfiguracion_Click(object sender, EventArgs e)
        {

            // Opción 2: Crear con ActivatorUtilities (pasa el parámetro manualmente)

            var configForm = new ConfiguracionForm(_usuarioId);

            AbrirFormHijo(configForm, sender);

        }
        

        [SupportedOSPlatform("windows")]
        private void btnCerrarFormHijo_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
                activeForm.Close();
            Reset();
        }

        [SupportedOSPlatform("windows")]
        private void panelTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        [SupportedOSPlatform("windows")]
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        [SupportedOSPlatform("windows")]
        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        [SupportedOSPlatform("windows")]
        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}