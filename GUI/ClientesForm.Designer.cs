namespace GUI
{
    partial class ClientesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientesForm));
            dgvClientes = new System.Windows.Forms.DataGridView();
            btnEditarCliente = new System.Windows.Forms.Button();
            btnBuscarCliente = new System.Windows.Forms.Button();
            txt1erNombre = new System.Windows.Forms.TextBox();
            txt2doNombre = new System.Windows.Forms.TextBox();
            txt1erApellido = new System.Windows.Forms.TextBox();
            txt2doApellido = new System.Windows.Forms.TextBox();
            txtNDocumentoCliente = new System.Windows.Forms.TextBox();
            txtTelefonoCliente = new System.Windows.Forms.TextBox();
            txtEmailCliente = new System.Windows.Forms.TextBox();
            btnRegistrarCliente = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            lblRegistroCliente = new System.Windows.Forms.Label();
            lblTablaClientes = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            btnDesactivarCliente = new System.Windows.Forms.Button();
            lblTotalClientes = new System.Windows.Forms.Label();
            btnRefrescar = new System.Windows.Forms.Button();
            btnLimpiarBusqueda = new System.Windows.Forms.Button();
            chkActivo = new System.Windows.Forms.CheckBox();
            label3 = new System.Windows.Forms.Label();
            txtMedicamentoRecurrente = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new System.Drawing.Point(361, 56);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new System.Drawing.Size(474, 316);
            dgvClientes.TabIndex = 0;
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;
            // 
            // btnEditarCliente
            // 
            btnEditarCliente.FlatAppearance.BorderSize = 0;
            btnEditarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEditarCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnEditarCliente.Location = new System.Drawing.Point(441, 397);
            btnEditarCliente.Name = "btnEditarCliente";
            btnEditarCliente.Size = new System.Drawing.Size(121, 37);
            btnEditarCliente.TabIndex = 1;
            btnEditarCliente.Text = "Editar";
            btnEditarCliente.UseVisualStyleBackColor = true;
            btnEditarCliente.Click += btnEditarCliente_Click;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.FlatAppearance.BorderSize = 0;
            btnBuscarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBuscarCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnBuscarCliente.Location = new System.Drawing.Point(208, 397);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new System.Drawing.Size(121, 37);
            btnBuscarCliente.TabIndex = 2;
            btnBuscarCliente.Text = "Buscar";
            btnBuscarCliente.UseVisualStyleBackColor = true;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            // 
            // txt1erNombre
            // 
            txt1erNombre.Location = new System.Drawing.Point(36, 80);
            txt1erNombre.Name = "txt1erNombre";
            txt1erNombre.Size = new System.Drawing.Size(121, 23);
            txt1erNombre.TabIndex = 5;
            // 
            // txt2doNombre
            // 
            txt2doNombre.Location = new System.Drawing.Point(208, 80);
            txt2doNombre.Name = "txt2doNombre";
            txt2doNombre.Size = new System.Drawing.Size(121, 23);
            txt2doNombre.TabIndex = 6;
            // 
            // txt1erApellido
            // 
            txt1erApellido.Location = new System.Drawing.Point(36, 135);
            txt1erApellido.Name = "txt1erApellido";
            txt1erApellido.Size = new System.Drawing.Size(121, 23);
            txt1erApellido.TabIndex = 7;
            // 
            // txt2doApellido
            // 
            txt2doApellido.Location = new System.Drawing.Point(208, 135);
            txt2doApellido.Name = "txt2doApellido";
            txt2doApellido.Size = new System.Drawing.Size(121, 23);
            txt2doApellido.TabIndex = 8;
            // 
            // txtNDocumentoCliente
            // 
            txtNDocumentoCliente.Location = new System.Drawing.Point(36, 190);
            txtNDocumentoCliente.Name = "txtNDocumentoCliente";
            txtNDocumentoCliente.Size = new System.Drawing.Size(293, 23);
            txtNDocumentoCliente.TabIndex = 9;
            // 
            // txtTelefonoCliente
            // 
            txtTelefonoCliente.Location = new System.Drawing.Point(36, 244);
            txtTelefonoCliente.Name = "txtTelefonoCliente";
            txtTelefonoCliente.Size = new System.Drawing.Size(293, 23);
            txtTelefonoCliente.TabIndex = 10;
            // 
            // txtEmailCliente
            // 
            txtEmailCliente.Location = new System.Drawing.Point(36, 298);
            txtEmailCliente.Name = "txtEmailCliente";
            txtEmailCliente.Size = new System.Drawing.Size(293, 23);
            txtEmailCliente.TabIndex = 11;
            // 
            // btnRegistrarCliente
            // 
            btnRegistrarCliente.FlatAppearance.BorderSize = 0;
            btnRegistrarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRegistrarCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnRegistrarCliente.Location = new System.Drawing.Point(36, 397);
            btnRegistrarCliente.Name = "btnRegistrarCliente";
            btnRegistrarCliente.Size = new System.Drawing.Size(121, 37);
            btnRegistrarCliente.TabIndex = 12;
            btnRegistrarCliente.Text = "Registrar";
            btnRegistrarCliente.UseVisualStyleBackColor = true;
            btnRegistrarCliente.Click += btnRegistrarCliente_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(36, 56);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(89, 15);
            label1.TabIndex = 13;
            label1.Text = "Primer Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(208, 56);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(101, 15);
            label2.TabIndex = 14;
            label2.Text = "Segundo Nombre";
            // 
            // lblRegistroCliente
            // 
            lblRegistroCliente.AutoSize = true;
            lblRegistroCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblRegistroCliente.Location = new System.Drawing.Point(36, 18);
            lblRegistroCliente.Name = "lblRegistroCliente";
            lblRegistroCliente.Size = new System.Drawing.Size(119, 17);
            lblRegistroCliente.TabIndex = 15;
            lblRegistroCliente.Text = "Registro de Cliente";
            // 
            // lblTablaClientes
            // 
            lblTablaClientes.AutoSize = true;
            lblTablaClientes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTablaClientes.Location = new System.Drawing.Point(362, 18);
            lblTablaClientes.Name = "lblTablaClientes";
            lblTablaClientes.Size = new System.Drawing.Size(108, 17);
            lblTablaClientes.TabIndex = 16;
            lblTablaClientes.Text = "Cliente Existentes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(36, 111);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(89, 15);
            label5.TabIndex = 17;
            label5.Text = "Primer Apellido";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(208, 111);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(101, 15);
            label6.TabIndex = 18;
            label6.Text = "Segundo Apellido";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(36, 166);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(103, 15);
            label7.TabIndex = 19;
            label7.Text = "N° de Documento";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(36, 221);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(85, 15);
            label8.TabIndex = 20;
            label8.Text = "N° de Teléfono";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(36, 274);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(43, 15);
            label9.TabIndex = 21;
            label9.Text = "Correo";
            // 
            // btnDesactivarCliente
            // 
            btnDesactivarCliente.FlatAppearance.BorderSize = 0;
            btnDesactivarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDesactivarCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnDesactivarCliente.Location = new System.Drawing.Point(643, 397);
            btnDesactivarCliente.Name = "btnDesactivarCliente";
            btnDesactivarCliente.Size = new System.Drawing.Size(121, 37);
            btnDesactivarCliente.TabIndex = 22;
            btnDesactivarCliente.Text = "Eliminar";
            btnDesactivarCliente.UseVisualStyleBackColor = true;
            btnDesactivarCliente.Click += btnDesactivarCliente_Click;
            // 
            // lblTotalClientes
            // 
            lblTotalClientes.AutoSize = true;
            lblTotalClientes.Location = new System.Drawing.Point(722, 20);
            lblTotalClientes.Name = "lblTotalClientes";
            lblTotalClientes.Size = new System.Drawing.Size(0, 15);
            lblTotalClientes.TabIndex = 23;
            // 
            // btnRefrescar
            // 
            btnRefrescar.FlatAppearance.BorderSize = 0;
            btnRefrescar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefrescar.Image = (System.Drawing.Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new System.Drawing.Point(476, 16);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new System.Drawing.Size(22, 23);
            btnRefrescar.TabIndex = 24;
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLimpiarBusqueda.Location = new System.Drawing.Point(504, 18);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new System.Drawing.Size(108, 21);
            btnLimpiarBusqueda.TabIndex = 25;
            btnLimpiarBusqueda.Text = "Mostrar Todos";
            btnLimpiarBusqueda.UseVisualStyleBackColor = true;
            btnLimpiarBusqueda.Visible = false;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click_1;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new System.Drawing.Point(36, 343);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new System.Drawing.Size(65, 19);
            chkActivo.TabIndex = 26;
            chkActivo.Text = "Activo?";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(131, 328);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(194, 15);
            label3.TabIndex = 27;
            label3.Text = "Tiene un Medicamento Recurrente?\r\n";
            // 
            // txtMedicamentoRecurrente
            // 
            txtMedicamentoRecurrente.Location = new System.Drawing.Point(131, 349);
            txtMedicamentoRecurrente.Name = "txtMedicamentoRecurrente";
            txtMedicamentoRecurrente.Size = new System.Drawing.Size(198, 23);
            txtMedicamentoRecurrente.TabIndex = 28;
            // 
            // ClientesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ControlLightLight;
            ClientSize = new System.Drawing.Size(858, 462);
            Controls.Add(txtMedicamentoRecurrente);
            Controls.Add(label3);
            Controls.Add(chkActivo);
            Controls.Add(btnLimpiarBusqueda);
            Controls.Add(btnRefrescar);
            Controls.Add(lblTotalClientes);
            Controls.Add(btnDesactivarCliente);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lblTablaClientes);
            Controls.Add(lblRegistroCliente);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRegistrarCliente);
            Controls.Add(txtEmailCliente);
            Controls.Add(txtTelefonoCliente);
            Controls.Add(txtNDocumentoCliente);
            Controls.Add(txt2doApellido);
            Controls.Add(txt1erApellido);
            Controls.Add(txt2doNombre);
            Controls.Add(txt1erNombre);
            Controls.Add(btnBuscarCliente);
            Controls.Add(btnEditarCliente);
            Controls.Add(dgvClientes);
            ForeColor = System.Drawing.SystemColors.ControlText;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "ClientesForm";
            Text = "ClientesForm";
            Load += ClientesForm_Load;
            Click += ClientesForm_Click;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Button btnEditarCliente;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.TextBox txt1erNombre;
        private System.Windows.Forms.TextBox txt2doNombre;
        private System.Windows.Forms.TextBox txt1erApellido;
        private System.Windows.Forms.TextBox txt2doApellido;
        private System.Windows.Forms.TextBox txtNDocumentoCliente;
        private System.Windows.Forms.TextBox txtTelefonoCliente;
        private System.Windows.Forms.TextBox txtEmailCliente;
        private System.Windows.Forms.Button btnRegistrarCliente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblRegistroCliente;
        private System.Windows.Forms.Label lblTablaClientes;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnDesactivarCliente;
        private System.Windows.Forms.Label lblTotalClientes;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnLimpiarBusqueda;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMedicamentoRecurrente;
    }
}