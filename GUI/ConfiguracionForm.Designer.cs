namespace GUI
{
    partial class ConfiguracionForm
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
            components = new System.ComponentModel.Container();
            oracleCommand1 = new Oracle.ManagedDataAccess.Client.OracleCommand();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            txtMotivo = new System.Windows.Forms.TextBox();
            label7 = new System.Windows.Forms.Label();
            btnGuardarCambios = new System.Windows.Forms.Button();
            btnRestaurarCambios = new System.Windows.Forms.Button();
            label8 = new System.Windows.Forms.Label();
            nudDescuento = new System.Windows.Forms.NumericUpDown();
            nudDias = new System.Windows.Forms.NumericUpDown();
            dgvHistorial = new System.Windows.Forms.DataGridView();
            fechaCreacionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            valorAnteriorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            valorNuevoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            motivoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            idUsuarioDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            historialParametroBindingSource = new System.Windows.Forms.BindingSource(components);
            lblDescuentoActual = new System.Windows.Forms.Label();
            lblDiasActual = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudDescuento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)historialParametroBindingSource).BeginInit();
            SuspendLayout();
            // 
            // oracleCommand1
            // 
            oracleCommand1.RowsToFetchPerRoundTrip = 0L;
            oracleCommand1.Transaction = null;
            // 
            // label1
            // 
            label1.Location = new System.Drawing.Point(21, 52);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(470, 36);
            label1.TabIndex = 0;
            label1.Text = "Descuento por Vencimiento Actual:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(31, 75);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(74, 15);
            label2.TabIndex = 1;
            label2.Text = "Nuevo valor:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(31, 125);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(74, 15);
            label3.TabIndex = 3;
            label3.Text = "Nuevo valor:";
            // 
            // label4
            // 
            label4.Location = new System.Drawing.Point(21, 102);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(470, 36);
            label4.TabIndex = 2;
            label4.Text = "Días Ventana Crítica Actual:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(176, 121);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(0, 15);
            label5.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(21, 155);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(179, 15);
            label6.TabIndex = 5;
            label6.Text = "Motivo del cambio (obligatorio):";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new System.Drawing.Point(21, 189);
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new System.Drawing.Size(226, 122);
            txtMotivo.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new System.Drawing.Font("Segoe UI", 12F);
            label7.Location = new System.Drawing.Point(22, 27);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(188, 21);
            label7.TabIndex = 7;
            label7.Text = " CAMBIAR PARÁMETROS ";
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.Location = new System.Drawing.Point(214, 341);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new System.Drawing.Size(136, 49);
            btnGuardarCambios.TabIndex = 8;
            btnGuardarCambios.Text = "Guardar Cambios";
            btnGuardarCambios.UseVisualStyleBackColor = true;
            btnGuardarCambios.Click += btnGuardarCambios_Click;
            // 
            // btnRestaurarCambios
            // 
            btnRestaurarCambios.Location = new System.Drawing.Point(428, 341);
            btnRestaurarCambios.Name = "btnRestaurarCambios";
            btnRestaurarCambios.Size = new System.Drawing.Size(136, 49);
            btnRestaurarCambios.TabIndex = 9;
            btnRestaurarCambios.Text = "Restaurar Cambios";
            btnRestaurarCambios.UseVisualStyleBackColor = true;
            btnRestaurarCambios.Click += btnRestaurarCambios_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new System.Drawing.Font("Segoe UI", 12F);
            label8.Location = new System.Drawing.Point(428, 27);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(188, 21);
            label8.TabIndex = 10;
            label8.Text = " HISTORIAL DE CAMBIOS ";
            // 
            // nudDescuento
            // 
            nudDescuento.Location = new System.Drawing.Point(111, 76);
            nudDescuento.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDescuento.Name = "nudDescuento";
            nudDescuento.Size = new System.Drawing.Size(120, 23);
            nudDescuento.TabIndex = 11;
            nudDescuento.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudDias
            // 
            nudDias.Location = new System.Drawing.Point(111, 129);
            nudDias.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            nudDias.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDias.Name = "nudDias";
            nudDias.Size = new System.Drawing.Size(120, 23);
            nudDias.TabIndex = 12;
            nudDias.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AutoGenerateColumns = false;
            dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { fechaCreacionDataGridViewTextBoxColumn, valorAnteriorDataGridViewTextBoxColumn, valorNuevoDataGridViewTextBoxColumn, motivoDataGridViewTextBoxColumn, idUsuarioDataGridViewTextBoxColumn });
            dgvHistorial.DataSource = historialParametroBindingSource;
            dgvHistorial.Location = new System.Drawing.Point(251, 52);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.Size = new System.Drawing.Size(537, 259);
            dgvHistorial.TabIndex = 13;
            // 
            // fechaCreacionDataGridViewTextBoxColumn
            // 
            fechaCreacionDataGridViewTextBoxColumn.DataPropertyName = "FechaCreacion";
            fechaCreacionDataGridViewTextBoxColumn.HeaderText = "Fecha";
            fechaCreacionDataGridViewTextBoxColumn.Name = "fechaCreacionDataGridViewTextBoxColumn";
            fechaCreacionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // valorAnteriorDataGridViewTextBoxColumn
            // 
            valorAnteriorDataGridViewTextBoxColumn.DataPropertyName = "ValorAnterior";
            valorAnteriorDataGridViewTextBoxColumn.HeaderText = "Anterior";
            valorAnteriorDataGridViewTextBoxColumn.Name = "valorAnteriorDataGridViewTextBoxColumn";
            valorAnteriorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // valorNuevoDataGridViewTextBoxColumn
            // 
            valorNuevoDataGridViewTextBoxColumn.DataPropertyName = "ValorNuevo";
            valorNuevoDataGridViewTextBoxColumn.HeaderText = "Nuevo";
            valorNuevoDataGridViewTextBoxColumn.Name = "valorNuevoDataGridViewTextBoxColumn";
            valorNuevoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // motivoDataGridViewTextBoxColumn
            // 
            motivoDataGridViewTextBoxColumn.DataPropertyName = "Motivo";
            motivoDataGridViewTextBoxColumn.HeaderText = "Motivo";
            motivoDataGridViewTextBoxColumn.Name = "motivoDataGridViewTextBoxColumn";
            motivoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // idUsuarioDataGridViewTextBoxColumn
            // 
            idUsuarioDataGridViewTextBoxColumn.DataPropertyName = "IdUsuario";
            idUsuarioDataGridViewTextBoxColumn.HeaderText = "Usuario";
            idUsuarioDataGridViewTextBoxColumn.Name = "idUsuarioDataGridViewTextBoxColumn";
            idUsuarioDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // historialParametroBindingSource
            // 
            historialParametroBindingSource.DataSource = typeof(Entity.HistorialParametro);
            // 
            // lblDescuentoActual
            // 
            lblDescuentoActual.AutoSize = true;
            lblDescuentoActual.Location = new System.Drawing.Point(214, 52);
            lblDescuentoActual.Name = "lblDescuentoActual";
            lblDescuentoActual.Size = new System.Drawing.Size(38, 15);
            lblDescuentoActual.TabIndex = 14;
            lblDescuentoActual.Text = "label9";
            // 
            // lblDiasActual
            // 
            lblDiasActual.AutoSize = true;
            lblDiasActual.Location = new System.Drawing.Point(172, 102);
            lblDiasActual.Name = "lblDiasActual";
            lblDiasActual.Size = new System.Drawing.Size(38, 15);
            lblDiasActual.TabIndex = 15;
            lblDiasActual.Text = "label9";
            // 
            // ConfiguracionForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 412);
            Controls.Add(lblDiasActual);
            Controls.Add(lblDescuentoActual);
            Controls.Add(dgvHistorial);
            Controls.Add(nudDias);
            Controls.Add(nudDescuento);
            Controls.Add(label8);
            Controls.Add(btnRestaurarCambios);
            Controls.Add(btnGuardarCambios);
            Controls.Add(label7);
            Controls.Add(txtMotivo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ConfiguracionForm";
            Text = "ConfiguracionForm";
            ((System.ComponentModel.ISupportInitialize)nudDescuento).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ((System.ComponentModel.ISupportInitialize)historialParametroBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Oracle.ManagedDataAccess.Client.OracleCommand oracleCommand1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Button btnGuardarCambios;
        private System.Windows.Forms.Button btnRestaurarCambios;
        private System.Windows.Forms.NumericUpDown nudDescuento;
        private System.Windows.Forms.NumericUpDown nudDias;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.BindingSource historialParametroBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaCreacionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorAnteriorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorNuevoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn motivoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idUsuarioDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label lblDescuentoActual;
        private System.Windows.Forms.Label lblDiasActual;
    }
}