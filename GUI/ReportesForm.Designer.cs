namespace GUI
{
    partial class ReportesForm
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
            btnGenerarReporte = new System.Windows.Forms.Button();
            gridReporte = new System.Windows.Forms.DataGridView();
            txtFechaFinal = new System.Windows.Forms.TextBox();
            txtFechaInicio = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            lblReportesTitulo = new System.Windows.Forms.Label();
            cboxTipoReporte = new System.Windows.Forms.ComboBox();
            label1 = new System.Windows.Forms.Label();
            lblReporte = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)gridReporte).BeginInit();
            SuspendLayout();
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.FlatAppearance.BorderSize = 0;
            btnGenerarReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGenerarReporte.Location = new System.Drawing.Point(136, 172);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new System.Drawing.Size(121, 33);
            btnGenerarReporte.TabIndex = 17;
            btnGenerarReporte.Text = "Generar";
            btnGenerarReporte.UseVisualStyleBackColor = true;
            btnGenerarReporte.Click += btnGenerarReporte_Click_1;
            // 
            // gridReporte
            // 
            gridReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridReporte.Location = new System.Drawing.Point(400, 59);
            gridReporte.Name = "gridReporte";
            gridReporte.Size = new System.Drawing.Size(426, 390);
            gridReporte.TabIndex = 16;
            // 
            // txtFechaFinal
            // 
            txtFechaFinal.Location = new System.Drawing.Point(247, 120);
            txtFechaFinal.Name = "txtFechaFinal";
            txtFechaFinal.Size = new System.Drawing.Size(115, 23);
            txtFechaFinal.TabIndex = 15;
            txtFechaFinal.Enter += txtFechaFinal_Enter;
            txtFechaFinal.Leave += txtFechaFinal_Leave;
            // 
            // txtFechaInicio
            // 
            txtFechaInicio.Location = new System.Drawing.Point(66, 120);
            txtFechaInicio.Name = "txtFechaInicio";
            txtFechaInicio.Size = new System.Drawing.Size(115, 23);
            txtFechaInicio.TabIndex = 14;
            txtFechaInicio.Enter += txtFechaInicio_Enter;
            txtFechaInicio.Leave += txtFechaInicio_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(203, 123);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(40, 15);
            label4.TabIndex = 13;
            label4.Text = "Hasta:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(22, 123);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(42, 15);
            label3.TabIndex = 12;
            label3.Text = "Desde:";
            // 
            // lblReportesTitulo
            // 
            lblReportesTitulo.AutoSize = true;
            lblReportesTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblReportesTitulo.Location = new System.Drawing.Point(22, 22);
            lblReportesTitulo.Name = "lblReportesTitulo";
            lblReportesTitulo.Size = new System.Drawing.Size(106, 17);
            lblReportesTitulo.TabIndex = 11;
            lblReportesTitulo.Text = "Generar Reporte";
            // 
            // cboxTipoReporte
            // 
            cboxTipoReporte.FormattingEnabled = true;
            cboxTipoReporte.Location = new System.Drawing.Point(136, 75);
            cboxTipoReporte.Name = "cboxTipoReporte";
            cboxTipoReporte.Size = new System.Drawing.Size(164, 23);
            cboxTipoReporte.TabIndex = 10;
            cboxTipoReporte.SelectedIndexChanged += cboxTipoReporte_SelectedIndexChanged_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(38, 78);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(90, 15);
            label1.TabIndex = 9;
            label1.Text = "Tipo de Reporte";
            // 
            // lblReporte
            // 
            lblReporte.AutoSize = true;
            lblReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblReporte.Location = new System.Drawing.Point(400, 24);
            lblReporte.Name = "lblReporte";
            lblReporte.Size = new System.Drawing.Size(55, 17);
            lblReporte.TabIndex = 18;
            lblReporte.Text = "Reporte";
            // 
            // ReportesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ControlLightLight;
            ClientSize = new System.Drawing.Size(860, 470);
            Controls.Add(lblReporte);
            Controls.Add(btnGenerarReporte);
            Controls.Add(gridReporte);
            Controls.Add(txtFechaFinal);
            Controls.Add(txtFechaInicio);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblReportesTitulo);
            Controls.Add(cboxTipoReporte);
            Controls.Add(label1);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "ReportesForm";
            Text = "ReportesForm";
            ((System.ComponentModel.ISupportInitialize)gridReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerarReporte;
        private System.Windows.Forms.DataGridView gridReporte;
        private System.Windows.Forms.TextBox txtFechaFinal;
        private System.Windows.Forms.TextBox txtFechaInicio;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblReportesTitulo;
        private System.Windows.Forms.ComboBox cboxTipoReporte;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblReporte;
    }
}