using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace GUI
{
    [SupportedOSPlatform("windows")]
    public partial class ReportesForm : Form
    {
        public ReportesForm()
        {
            InitializeComponent();
            CargarColores();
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
            // Aqui asignale a cada cosa que le vayas a cambiar el color, el color que quieras, por ejemplo:
            // lable5.ForeColor = Colores.ColorPrimario;
            //
        }
    }
}
