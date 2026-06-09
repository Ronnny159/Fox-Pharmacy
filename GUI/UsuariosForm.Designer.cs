namespace GUI
{
    partial class UsuariosForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsuariosForm));
            lblRegistrarUsuario = new System.Windows.Forms.Label();
            dgvUsuarios = new System.Windows.Forms.DataGridView();
            lblTablaUsuarios = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            txtContraseña = new System.Windows.Forms.TextBox();
            txtUsuario = new System.Windows.Forms.TextBox();
            txtNDocumento = new System.Windows.Forms.TextBox();
            txt2doApellido = new System.Windows.Forms.TextBox();
            txt1erApellido = new System.Windows.Forms.TextBox();
            txt2doNombre = new System.Windows.Forms.TextBox();
            txt1erNombre = new System.Windows.Forms.TextBox();
            btnRegistrarUsuario = new System.Windows.Forms.Button();
            label10 = new System.Windows.Forms.Label();
            cboxRoles = new System.Windows.Forms.ComboBox();
            btnEditarUsuario = new System.Windows.Forms.Button();
            btnActivarUsuario = new System.Windows.Forms.Button();
            btnResetearContraseña = new System.Windows.Forms.Button();
            btnRefrescar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // lblRegistrarUsuario
            // 
            lblRegistrarUsuario.AutoSize = true;
            lblRegistrarUsuario.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblRegistrarUsuario.Location = new System.Drawing.Point(30, 22);
            lblRegistrarUsuario.Name = "lblRegistrarUsuario";
            lblRegistrarUsuario.Size = new System.Drawing.Size(110, 17);
            lblRegistrarUsuario.TabIndex = 0;
            lblRegistrarUsuario.Text = "Registrar Usuario";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new System.Drawing.Point(399, 56);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Size = new System.Drawing.Size(420, 335);
            dgvUsuarios.TabIndex = 1;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellContentClick_1;
            dgvUsuarios.CellDoubleClick += dgvUsuarios_CellDoubleClick_1;
            // 
            // lblTablaUsuarios
            // 
            lblTablaUsuarios.AutoSize = true;
            lblTablaUsuarios.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblTablaUsuarios.Location = new System.Drawing.Point(399, 22);
            lblTablaUsuarios.Name = "lblTablaUsuarios";
            lblTablaUsuarios.Size = new System.Drawing.Size(59, 17);
            lblTablaUsuarios.TabIndex = 2;
            lblTablaUsuarios.Text = "Usuarios";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(30, 287);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(67, 15);
            label9.TabIndex = 35;
            label9.Text = "Contraseña";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(30, 174);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(47, 15);
            label8.TabIndex = 34;
            label8.Text = "Usuario";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(30, 231);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(103, 15);
            label7.TabIndex = 33;
            label7.Text = "N° de Documento";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(202, 111);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(101, 15);
            label6.TabIndex = 32;
            label6.Text = "Segundo Apellido";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(30, 113);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(89, 15);
            label5.TabIndex = 31;
            label5.Text = "Primer Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(202, 52);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(101, 15);
            label3.TabIndex = 30;
            label3.Text = "Segundo Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(30, 52);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(89, 15);
            label4.TabIndex = 29;
            label4.Text = "Primer Nombre";
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new System.Drawing.Point(30, 311);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new System.Drawing.Size(293, 23);
            txtContraseña.TabIndex = 28;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new System.Drawing.Point(30, 197);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new System.Drawing.Size(293, 23);
            txtUsuario.TabIndex = 27;
            // 
            // txtNDocumento
            // 
            txtNDocumento.Location = new System.Drawing.Point(30, 254);
            txtNDocumento.Name = "txtNDocumento";
            txtNDocumento.Size = new System.Drawing.Size(293, 23);
            txtNDocumento.TabIndex = 26;
            // 
            // txt2doApellido
            // 
            txt2doApellido.Location = new System.Drawing.Point(202, 138);
            txt2doApellido.Name = "txt2doApellido";
            txt2doApellido.Size = new System.Drawing.Size(121, 23);
            txt2doApellido.TabIndex = 25;
            // 
            // txt1erApellido
            // 
            txt1erApellido.Location = new System.Drawing.Point(30, 138);
            txt1erApellido.Name = "txt1erApellido";
            txt1erApellido.Size = new System.Drawing.Size(121, 23);
            txt1erApellido.TabIndex = 24;
            // 
            // txt2doNombre
            // 
            txt2doNombre.Location = new System.Drawing.Point(202, 76);
            txt2doNombre.Name = "txt2doNombre";
            txt2doNombre.Size = new System.Drawing.Size(121, 23);
            txt2doNombre.TabIndex = 23;
            // 
            // txt1erNombre
            // 
            txt1erNombre.Location = new System.Drawing.Point(30, 77);
            txt1erNombre.Name = "txt1erNombre";
            txt1erNombre.Size = new System.Drawing.Size(121, 23);
            txt1erNombre.TabIndex = 22;
            // 
            // btnRegistrarUsuario
            // 
            btnRegistrarUsuario.FlatAppearance.BorderSize = 0;
            btnRegistrarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRegistrarUsuario.Location = new System.Drawing.Point(116, 413);
            btnRegistrarUsuario.Name = "btnRegistrarUsuario";
            btnRegistrarUsuario.Size = new System.Drawing.Size(125, 33);
            btnRegistrarUsuario.TabIndex = 36;
            btnRegistrarUsuario.Text = "Registrar";
            btnRegistrarUsuario.UseVisualStyleBackColor = true;
            btnRegistrarUsuario.Click += btnRegistrarUsuario_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new System.Drawing.Point(30, 345);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(24, 15);
            label10.TabIndex = 37;
            label10.Text = "Rol";
            // 
            // cboxRoles
            // 
            cboxRoles.FormattingEnabled = true;
            cboxRoles.Location = new System.Drawing.Point(30, 368);
            cboxRoles.Name = "cboxRoles";
            cboxRoles.Size = new System.Drawing.Size(293, 23);
            cboxRoles.TabIndex = 38;
            // 
            // btnEditarUsuario
            // 
            btnEditarUsuario.FlatAppearance.BorderSize = 0;
            btnEditarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEditarUsuario.Location = new System.Drawing.Point(399, 413);
            btnEditarUsuario.Name = "btnEditarUsuario";
            btnEditarUsuario.Size = new System.Drawing.Size(128, 33);
            btnEditarUsuario.TabIndex = 39;
            btnEditarUsuario.Text = "Editar";
            btnEditarUsuario.UseVisualStyleBackColor = true;
            btnEditarUsuario.Click += btnEditarUsuario_Click;
            // 
            // btnActivarUsuario
            // 
            btnActivarUsuario.FlatAppearance.BorderSize = 0;
            btnActivarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnActivarUsuario.Location = new System.Drawing.Point(546, 413);
            btnActivarUsuario.Name = "btnActivarUsuario";
            btnActivarUsuario.Size = new System.Drawing.Size(128, 33);
            btnActivarUsuario.TabIndex = 40;
            btnActivarUsuario.Text = "Activar Usuario";
            btnActivarUsuario.UseVisualStyleBackColor = true;
            btnActivarUsuario.Click += btnActivarUsuario_Click;
            // 
            // btnResetearContraseña
            // 
            btnResetearContraseña.FlatAppearance.BorderSize = 0;
            btnResetearContraseña.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnResetearContraseña.Location = new System.Drawing.Point(691, 413);
            btnResetearContraseña.Name = "btnResetearContraseña";
            btnResetearContraseña.Size = new System.Drawing.Size(128, 33);
            btnResetearContraseña.TabIndex = 41;
            btnResetearContraseña.Text = "Resetear Contraseña";
            btnResetearContraseña.UseVisualStyleBackColor = true;
            btnResetearContraseña.Click += btnResetearContraseña_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.FlatAppearance.BorderSize = 0;
            btnRefrescar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefrescar.Image = (System.Drawing.Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new System.Drawing.Point(797, 20);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new System.Drawing.Size(22, 23);
            btnRefrescar.TabIndex = 42;
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click_1;
            // 
            // UsuariosForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ControlLightLight;
            ClientSize = new System.Drawing.Size(860, 470);
            Controls.Add(btnRefrescar);
            Controls.Add(btnResetearContraseña);
            Controls.Add(btnActivarUsuario);
            Controls.Add(btnEditarUsuario);
            Controls.Add(cboxRoles);
            Controls.Add(label10);
            Controls.Add(btnRegistrarUsuario);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(txtNDocumento);
            Controls.Add(txt2doApellido);
            Controls.Add(txt1erApellido);
            Controls.Add(txt2doNombre);
            Controls.Add(txt1erNombre);
            Controls.Add(lblTablaUsuarios);
            Controls.Add(dgvUsuarios);
            Controls.Add(lblRegistrarUsuario);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "UsuariosForm";
            Text = "UsuarioForm";
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRegistrarUsuario;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.Label lblTablaUsuarios;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtNDocumento;
        private System.Windows.Forms.TextBox txt2doApellido;
        private System.Windows.Forms.TextBox txt1erApellido;
        private System.Windows.Forms.TextBox txt2doNombre;
        private System.Windows.Forms.TextBox txt1erNombre;
        private System.Windows.Forms.Button btnRegistrarUsuario;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cboxRoles;
        private System.Windows.Forms.Button btnEditarUsuario;
        private System.Windows.Forms.Button btnActivarUsuario;
        private System.Windows.Forms.Button btnResetearContraseña;
        private System.Windows.Forms.Button btnRefrescar;
    }
}