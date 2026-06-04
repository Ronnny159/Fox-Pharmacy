namespace GUI
{
    partial class InventarioForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InventarioForm));
            lblCodigoLote = new System.Windows.Forms.Label();
            lblCodigoProducto = new System.Windows.Forms.Label();
            lblCantidadLote = new System.Windows.Forms.Label();
            txtCodLote = new System.Windows.Forms.TextBox();
            txtCantidad = new System.Windows.Forms.TextBox();
            cboxCodigoProd = new System.Windows.Forms.ComboBox();
            btnModificarLote = new System.Windows.Forms.Button();
            dgvLotes = new System.Windows.Forms.DataGridView();
            btnBuscarLote = new System.Windows.Forms.Button();
            btnEliminarLote = new System.Windows.Forms.Button();
            lblRegistroLote = new System.Windows.Forms.Label();
            btnAgregarLote = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            dtpFechaFabricacion = new System.Windows.Forms.DateTimePicker();
            dtpFechaVencimiento = new System.Windows.Forms.DateTimePicker();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            txtPrecioCompra = new System.Windows.Forms.TextBox();
            txtPrecioVenta = new System.Windows.Forms.TextBox();
            lblCantidadBusqueda = new System.Windows.Forms.Label();
            btnLimpiarBusqueda = new System.Windows.Forms.Button();
            label5 = new System.Windows.Forms.Label();
            cboxEstado = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvLotes).BeginInit();
            SuspendLayout();
            // 
            // lblCodigoLote
            // 
            lblCodigoLote.AutoSize = true;
            lblCodigoLote.Location = new System.Drawing.Point(54, 50);
            lblCodigoLote.Name = "lblCodigoLote";
            lblCodigoLote.Size = new System.Drawing.Size(88, 15);
            lblCodigoLote.TabIndex = 0;
            lblCodigoLote.Text = "Código del lote";
            // 
            // lblCodigoProducto
            // 
            lblCodigoProducto.AutoSize = true;
            lblCodigoProducto.Location = new System.Drawing.Point(54, 85);
            lblCodigoProducto.Name = "lblCodigoProducto";
            lblCodigoProducto.Size = new System.Drawing.Size(117, 15);
            lblCodigoProducto.TabIndex = 1;
            lblCodigoProducto.Text = "Código del producto";
            // 
            // lblCantidadLote
            // 
            lblCantidadLote.AutoSize = true;
            lblCantidadLote.Location = new System.Drawing.Point(54, 119);
            lblCantidadLote.Name = "lblCantidadLote";
            lblCantidadLote.Size = new System.Drawing.Size(55, 15);
            lblCantidadLote.TabIndex = 2;
            lblCantidadLote.Text = "Cantidad";
            // 
            // txtCodLote
            // 
            txtCodLote.Location = new System.Drawing.Point(196, 47);
            txtCodLote.Name = "txtCodLote";
            txtCodLote.Size = new System.Drawing.Size(141, 23);
            txtCodLote.TabIndex = 3;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new System.Drawing.Point(196, 116);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new System.Drawing.Size(141, 23);
            txtCantidad.TabIndex = 4;
            // 
            // cboxCodigoProd
            // 
            cboxCodigoProd.FormattingEnabled = true;
            cboxCodigoProd.Location = new System.Drawing.Point(196, 82);
            cboxCodigoProd.Name = "cboxCodigoProd";
            cboxCodigoProd.Size = new System.Drawing.Size(141, 23);
            cboxCodigoProd.TabIndex = 5;
            // 
            // btnModificarLote
            // 
            btnModificarLote.FlatAppearance.BorderSize = 0;
            btnModificarLote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnModificarLote.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnModificarLote.Location = new System.Drawing.Point(556, 403);
            btnModificarLote.Name = "btnModificarLote";
            btnModificarLote.Size = new System.Drawing.Size(102, 36);
            btnModificarLote.TabIndex = 6;
            btnModificarLote.Text = "Modificar";
            btnModificarLote.UseVisualStyleBackColor = true;
            btnModificarLote.Click += btnModificarLote_Click;
            // 
            // dgvLotes
            // 
            dgvLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLotes.Location = new System.Drawing.Point(387, 47);
            dgvLotes.Name = "dgvLotes";
            dgvLotes.Size = new System.Drawing.Size(442, 337);
            dgvLotes.TabIndex = 11;
            dgvLotes.SelectionChanged += dgvLotes_SelectionChanged;
            // 
            // btnBuscarLote
            // 
            btnBuscarLote.FlatAppearance.BorderSize = 0;
            btnBuscarLote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBuscarLote.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnBuscarLote.Location = new System.Drawing.Point(387, 403);
            btnBuscarLote.Name = "btnBuscarLote";
            btnBuscarLote.Size = new System.Drawing.Size(102, 36);
            btnBuscarLote.TabIndex = 12;
            btnBuscarLote.Text = "Buscar por ID";
            btnBuscarLote.UseVisualStyleBackColor = true;
            btnBuscarLote.Click += btnBuscarLote_Click;
            // 
            // btnEliminarLote
            // 
            btnEliminarLote.FlatAppearance.BorderSize = 0;
            btnEliminarLote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminarLote.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnEliminarLote.Location = new System.Drawing.Point(727, 403);
            btnEliminarLote.Name = "btnEliminarLote";
            btnEliminarLote.Size = new System.Drawing.Size(102, 36);
            btnEliminarLote.TabIndex = 13;
            btnEliminarLote.Text = "Eliminar";
            btnEliminarLote.UseVisualStyleBackColor = true;
            btnEliminarLote.Click += btnEliminarLote_Click;
            // 
            // lblRegistroLote
            // 
            lblRegistroLote.AutoSize = true;
            lblRegistroLote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblRegistroLote.Location = new System.Drawing.Point(45, 18);
            lblRegistroLote.Name = "lblRegistroLote";
            lblRegistroLote.Size = new System.Drawing.Size(105, 17);
            lblRegistroLote.TabIndex = 14;
            lblRegistroLote.Text = "Registro de Lote";
            // 
            // btnAgregarLote
            // 
            btnAgregarLote.FlatAppearance.BorderSize = 0;
            btnAgregarLote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAgregarLote.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnAgregarLote.Location = new System.Drawing.Point(217, 329);
            btnAgregarLote.Name = "btnAgregarLote";
            btnAgregarLote.Size = new System.Drawing.Size(100, 36);
            btnAgregarLote.TabIndex = 15;
            btnAgregarLote.Text = "Agregar Lote";
            btnAgregarLote.UseVisualStyleBackColor = true;
            btnAgregarLote.Click += btnAgregarLote_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(54, 147);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(118, 15);
            label1.TabIndex = 18;
            label1.Text = "Fecha de Fabricación";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(54, 185);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(123, 15);
            label2.TabIndex = 19;
            label2.Text = "Fecha de Vencimiento";
            // 
            // dtpFechaFabricacion
            // 
            dtpFechaFabricacion.Location = new System.Drawing.Point(196, 147);
            dtpFechaFabricacion.Name = "dtpFechaFabricacion";
            dtpFechaFabricacion.Size = new System.Drawing.Size(141, 23);
            dtpFechaFabricacion.TabIndex = 20;
            // 
            // dtpFechaVencimiento
            // 
            dtpFechaVencimiento.Location = new System.Drawing.Point(196, 181);
            dtpFechaVencimiento.Name = "dtpFechaVencimiento";
            dtpFechaVencimiento.Size = new System.Drawing.Size(141, 23);
            dtpFechaVencimiento.TabIndex = 21;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(54, 219);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(102, 15);
            label3.TabIndex = 22;
            label3.Text = "Precio de Compra";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(54, 254);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(88, 15);
            label4.TabIndex = 23;
            label4.Text = "Precio de Venta";
            // 
            // txtPrecioCompra
            // 
            txtPrecioCompra.Location = new System.Drawing.Point(196, 216);
            txtPrecioCompra.Name = "txtPrecioCompra";
            txtPrecioCompra.Size = new System.Drawing.Size(141, 23);
            txtPrecioCompra.TabIndex = 24;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new System.Drawing.Point(196, 251);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new System.Drawing.Size(141, 23);
            txtPrecioVenta.TabIndex = 25;
            // 
            // lblCantidadBusqueda
            // 
            lblCantidadBusqueda.AutoSize = true;
            lblCantidadBusqueda.Location = new System.Drawing.Point(387, 20);
            lblCantidadBusqueda.Name = "lblCantidadBusqueda";
            lblCantidadBusqueda.Size = new System.Drawing.Size(0, 15);
            lblCantidadBusqueda.TabIndex = 26;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.BackColor = System.Drawing.SystemColors.ControlLightLight;
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLimpiarBusqueda.Image = (System.Drawing.Image)resources.GetObject("btnLimpiarBusqueda.Image");
            btnLimpiarBusqueda.Location = new System.Drawing.Point(803, 16);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new System.Drawing.Size(26, 23);
            btnLimpiarBusqueda.TabIndex = 27;
            btnLimpiarBusqueda.UseVisualStyleBackColor = false;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(54, 290);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(42, 15);
            label5.TabIndex = 28;
            label5.Text = "Estado";
            // 
            // cboxEstado
            // 
            cboxEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboxEstado.Enabled = false;
            cboxEstado.FormattingEnabled = true;
            cboxEstado.Items.AddRange(new object[] { "A", "B", "V", "C" });
            cboxEstado.Location = new System.Drawing.Point(196, 287);
            cboxEstado.Name = "cboxEstado";
            cboxEstado.Size = new System.Drawing.Size(141, 23);
            cboxEstado.TabIndex = 29;
            // 
            // InventarioForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ControlLightLight;
            ClientSize = new System.Drawing.Size(841, 465);
            Controls.Add(cboxEstado);
            Controls.Add(label5);
            Controls.Add(btnLimpiarBusqueda);
            Controls.Add(lblCantidadBusqueda);
            Controls.Add(txtPrecioVenta);
            Controls.Add(txtPrecioCompra);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpFechaVencimiento);
            Controls.Add(dtpFechaFabricacion);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAgregarLote);
            Controls.Add(lblRegistroLote);
            Controls.Add(btnEliminarLote);
            Controls.Add(btnBuscarLote);
            Controls.Add(dgvLotes);
            Controls.Add(btnModificarLote);
            Controls.Add(cboxCodigoProd);
            Controls.Add(txtCantidad);
            Controls.Add(txtCodLote);
            Controls.Add(lblCantidadLote);
            Controls.Add(lblCodigoProducto);
            Controls.Add(lblCodigoLote);
            ForeColor = System.Drawing.SystemColors.ControlText;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "InventarioForm";
            Text = "InventarioForm";
            Click += InventarioForm_Click;
            ((System.ComponentModel.ISupportInitialize)dgvLotes).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodigoLote;
        private System.Windows.Forms.Label lblCodigoProducto;
        private System.Windows.Forms.Label lblCantidadLote;
        private System.Windows.Forms.TextBox txtCodLote;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.ComboBox cboxCodigoProd;
        private System.Windows.Forms.Button btnModificarLote;
        private System.Windows.Forms.DataGridView dgvLotes;
        private System.Windows.Forms.Button btnBuscarLote;
        private System.Windows.Forms.Button btnEliminarLote;
        private System.Windows.Forms.Label lblRegistroLote;
        private System.Windows.Forms.Button btnAgregarLote;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFechaFabricacion;
        private System.Windows.Forms.DateTimePicker dtpFechaVencimiento;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPrecioCompra;
        private System.Windows.Forms.TextBox txtPrecioVenta;
        private System.Windows.Forms.Label lblCantidadBusqueda;
        private System.Windows.Forms.Button btnLimpiarBusqueda;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboxEstado;
    }
}