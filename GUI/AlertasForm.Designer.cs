namespace GUI
{
    partial class AlertasForm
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
            gridLotesAVencer = new System.Windows.Forms.DataGridView();
            lblLotesAVencer = new System.Windows.Forms.Label();
            lblProductosAlMinimo = new System.Windows.Forms.Label();
            gridProdStockAlMinimo = new System.Windows.Forms.DataGridView();
            lblProductosAgotados = new System.Windows.Forms.Label();
            gridProdAgotados = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridLotesAVencer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridProdStockAlMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridProdAgotados).BeginInit();
            SuspendLayout();
            // 
            // gridLotesAVencer
            // 
            gridLotesAVencer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridLotesAVencer.Location = new System.Drawing.Point(56, 66);
            gridLotesAVencer.Name = "gridLotesAVencer";
            gridLotesAVencer.Size = new System.Drawing.Size(228, 421);
            gridLotesAVencer.TabIndex = 0;
            // 
            // lblLotesAVencer
            // 
            lblLotesAVencer.AutoSize = true;
            lblLotesAVencer.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblLotesAVencer.Location = new System.Drawing.Point(56, 34);
            lblLotesAVencer.Name = "lblLotesAVencer";
            lblLotesAVencer.Size = new System.Drawing.Size(151, 17);
            lblLotesAVencer.TabIndex = 1;
            lblLotesAVencer.Text = "Lotes Próximos a Vencer";
            // 
            // lblProductosAlMinimo
            // 
            lblProductosAlMinimo.AutoSize = true;
            lblProductosAlMinimo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblProductosAlMinimo.Location = new System.Drawing.Point(352, 33);
            lblProductosAlMinimo.Name = "lblProductosAlMinimo";
            lblProductosAlMinimo.Size = new System.Drawing.Size(189, 17);
            lblProductosAlMinimo.TabIndex = 3;
            lblProductosAlMinimo.Text = "Productos con Stock al Mínimo";
            // 
            // gridProdStockAlMinimo
            // 
            gridProdStockAlMinimo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridProdStockAlMinimo.Location = new System.Drawing.Point(352, 65);
            gridProdStockAlMinimo.Name = "gridProdStockAlMinimo";
            gridProdStockAlMinimo.Size = new System.Drawing.Size(228, 421);
            gridProdStockAlMinimo.TabIndex = 2;
            // 
            // lblProductosAgotados
            // 
            lblProductosAgotados.AutoSize = true;
            lblProductosAgotados.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblProductosAgotados.Location = new System.Drawing.Point(650, 34);
            lblProductosAgotados.Name = "lblProductosAgotados";
            lblProductosAgotados.Size = new System.Drawing.Size(128, 17);
            lblProductosAgotados.TabIndex = 5;
            lblProductosAgotados.Text = "Productos Agotados";
            // 
            // gridProdAgotados
            // 
            gridProdAgotados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridProdAgotados.Location = new System.Drawing.Point(650, 66);
            gridProdAgotados.Name = "gridProdAgotados";
            gridProdAgotados.Size = new System.Drawing.Size(228, 421);
            gridProdAgotados.TabIndex = 4;
            // 
            // AlertasForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 519);
            Controls.Add(lblProductosAgotados);
            Controls.Add(gridProdAgotados);
            Controls.Add(lblProductosAlMinimo);
            Controls.Add(gridProdStockAlMinimo);
            Controls.Add(lblLotesAVencer);
            Controls.Add(gridLotesAVencer);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "AlertasForm";
            Text = "AlertasForm";
            Load += AlertasForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridLotesAVencer).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridProdStockAlMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridProdAgotados).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridLotesAVencer;
        private System.Windows.Forms.Label lblLotesAVencer;
        private System.Windows.Forms.Label lblProductosAlMinimo;
        private System.Windows.Forms.DataGridView gridProdStockAlMinimo;
        private System.Windows.Forms.Label lblProductosAgotados;
        private System.Windows.Forms.DataGridView gridProdAgotados;
    }
}