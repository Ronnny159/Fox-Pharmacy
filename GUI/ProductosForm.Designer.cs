namespace GUI
{
    partial class ProductosForm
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
            dgvProductos = new System.Windows.Forms.DataGridView();
            lblAgregarProductos = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblTablaProductos = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            txtDescripcion = new System.Windows.Forms.TextBox();
            label6 = new System.Windows.Forms.Label();
            txtStock = new System.Windows.Forms.TextBox();
            btnAgregarProducto = new System.Windows.Forms.Button();
            btnDetallesProducto = new System.Windows.Forms.Button();
            btnEliminarProductos = new System.Windows.Forms.Button();
            txtDescuentoPersonalizado = new System.Windows.Forms.TextBox();
            btnBuscarPorCodigo = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            txtCodigo = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            chkDescuentoPersonalizado = new System.Windows.Forms.RadioButton();
            lblCantidad = new System.Windows.Forms.Label();
            btnLimpiarBusqueda = new System.Windows.Forms.Button();
            grpControlado = new System.Windows.Forms.GroupBox();
            chkControladoNo = new System.Windows.Forms.RadioButton();
            chkControlado = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            grpControlado.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new System.Drawing.Point(370, 58);
            dgvProductos.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new System.Drawing.Size(476, 317);
            dgvProductos.TabIndex = 0;
            // 
            // lblAgregarProductos
            // 
            lblAgregarProductos.AutoSize = true;
            lblAgregarProductos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblAgregarProductos.Location = new System.Drawing.Point(50, 36);
            lblAgregarProductos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblAgregarProductos.Name = "lblAgregarProductos";
            lblAgregarProductos.Size = new System.Drawing.Size(119, 17);
            lblAgregarProductos.TabIndex = 1;
            lblAgregarProductos.Text = "Agregar Productos";
            // 
            // txtNombre
            // 
            txtNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtNombre.Location = new System.Drawing.Point(135, 114);
            txtNombre.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(186, 25);
            txtNombre.TabIndex = 2;
            // 
            // lblTablaProductos
            // 
            lblTablaProductos.AutoSize = true;
            lblTablaProductos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTablaProductos.Location = new System.Drawing.Point(370, 22);
            lblTablaProductos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTablaProductos.Name = "lblTablaProductos";
            lblTablaProductos.Size = new System.Drawing.Size(128, 17);
            lblTablaProductos.TabIndex = 3;
            lblTablaProductos.Text = "Productos Existentes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label3.Location = new System.Drawing.Point(46, 121);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(48, 13);
            label3.TabIndex = 4;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label4.Location = new System.Drawing.Point(46, 192);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(67, 13);
            label4.TabIndex = 6;
            label4.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDescripcion.Location = new System.Drawing.Point(135, 185);
            txtDescripcion.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new System.Drawing.Size(186, 70);
            txtDescripcion.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label6.Location = new System.Drawing.Point(46, 156);
            label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(35, 13);
            label6.TabIndex = 10;
            label6.Text = "Stock";
            // 
            // txtStock
            // 
            txtStock.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtStock.Location = new System.Drawing.Point(135, 150);
            txtStock.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtStock.Name = "txtStock";
            txtStock.Size = new System.Drawing.Size(186, 25);
            txtStock.TabIndex = 9;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.FlatAppearance.BorderSize = 0;
            btnAgregarProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAgregarProducto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnAgregarProducto.Location = new System.Drawing.Point(120, 406);
            btnAgregarProducto.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new System.Drawing.Size(125, 30);
            btnAgregarProducto.TabIndex = 11;
            btnAgregarProducto.Text = "Agregar";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // btnDetallesProducto
            // 
            btnDetallesProducto.FlatAppearance.BorderSize = 0;
            btnDetallesProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDetallesProducto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnDetallesProducto.Location = new System.Drawing.Point(373, 399);
            btnDetallesProducto.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDetallesProducto.Name = "btnDetallesProducto";
            btnDetallesProducto.Size = new System.Drawing.Size(125, 45);
            btnDetallesProducto.TabIndex = 12;
            btnDetallesProducto.Text = "Ver Detalles";
            btnDetallesProducto.UseVisualStyleBackColor = true;
            btnDetallesProducto.Click += btnDetallesProducto_Click;
            // 
            // btnEliminarProductos
            // 
            btnEliminarProductos.FlatAppearance.BorderSize = 0;
            btnEliminarProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminarProductos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnEliminarProductos.Location = new System.Drawing.Point(721, 399);
            btnEliminarProductos.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEliminarProductos.Name = "btnEliminarProductos";
            btnEliminarProductos.Size = new System.Drawing.Size(125, 45);
            btnEliminarProductos.TabIndex = 13;
            btnEliminarProductos.Text = "Eliminar";
            btnEliminarProductos.UseVisualStyleBackColor = true;
            btnEliminarProductos.Click += btnEliminarProductos_Click;
            // 
            // txtDescuentoPersonalizado
            // 
            txtDescuentoPersonalizado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDescuentoPersonalizado.Location = new System.Drawing.Point(135, 330);
            txtDescuentoPersonalizado.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtDescuentoPersonalizado.Name = "txtDescuentoPersonalizado";
            txtDescuentoPersonalizado.Size = new System.Drawing.Size(186, 25);
            txtDescuentoPersonalizado.TabIndex = 15;
            // 
            // btnBuscarPorCodigo
            // 
            btnBuscarPorCodigo.FlatAppearance.BorderSize = 0;
            btnBuscarPorCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBuscarPorCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnBuscarPorCodigo.Location = new System.Drawing.Point(547, 399);
            btnBuscarPorCodigo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnBuscarPorCodigo.Name = "btnBuscarPorCodigo";
            btnBuscarPorCodigo.Size = new System.Drawing.Size(125, 45);
            btnBuscarPorCodigo.TabIndex = 16;
            btnBuscarPorCodigo.Text = "Buscar";
            btnBuscarPorCodigo.UseVisualStyleBackColor = true;
            btnBuscarPorCodigo.Click += btnBuscarPorCodigo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(46, 85);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(45, 13);
            label1.TabIndex = 17;
            label1.Text = "Codigo";
            // 
            // txtCodigo
            // 
            txtCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtCodigo.Location = new System.Drawing.Point(135, 78);
            txtCodigo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new System.Drawing.Size(186, 25);
            txtCodigo.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(50, 270);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(86, 15);
            label2.TabIndex = 19;
            label2.Text = "Es Controlado?";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(50, 302);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(233, 15);
            label7.TabIndex = 21;
            label7.Text = "Descuento por Proximidad de Vencimiento";
            // 
            // chkDescuentoPersonalizado
            // 
            chkDescuentoPersonalizado.AutoSize = true;
            chkDescuentoPersonalizado.Location = new System.Drawing.Point(50, 333);
            chkDescuentoPersonalizado.Name = "chkDescuentoPersonalizado";
            chkDescuentoPersonalizado.Size = new System.Drawing.Size(63, 19);
            chkDescuentoPersonalizado.TabIndex = 22;
            chkDescuentoPersonalizado.TabStop = true;
            chkDescuentoPersonalizado.Text = "Aplica?";
            chkDescuentoPersonalizado.UseVisualStyleBackColor = true;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new System.Drawing.Point(721, 24);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new System.Drawing.Size(10, 15);
            lblCantidad.TabIndex = 23;
            lblCantidad.Text = " ";
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLimpiarBusqueda.Location = new System.Drawing.Point(585, 20);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new System.Drawing.Size(75, 23);
            btnLimpiarBusqueda.TabIndex = 24;
            btnLimpiarBusqueda.Text = "Limpiar";
            btnLimpiarBusqueda.UseVisualStyleBackColor = true;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // grpControlado
            // 
            grpControlado.BackColor = System.Drawing.Color.Transparent;
            grpControlado.Controls.Add(chkControladoNo);
            grpControlado.Controls.Add(chkControlado);
            grpControlado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            grpControlado.Location = new System.Drawing.Point(142, 255);
            grpControlado.Name = "grpControlado";
            grpControlado.Size = new System.Drawing.Size(179, 38);
            grpControlado.TabIndex = 25;
            grpControlado.TabStop = false;
            // 
            // chkControladoNo
            // 
            chkControladoNo.AutoSize = true;
            chkControladoNo.Location = new System.Drawing.Point(105, 13);
            chkControladoNo.Name = "chkControladoNo";
            chkControladoNo.Size = new System.Drawing.Size(43, 19);
            chkControladoNo.TabIndex = 27;
            chkControladoNo.TabStop = true;
            chkControladoNo.Text = "NO";
            chkControladoNo.UseVisualStyleBackColor = true;
            // 
            // chkControlado
            // 
            chkControlado.AutoSize = true;
            chkControlado.Location = new System.Drawing.Point(30, 13);
            chkControlado.Name = "chkControlado";
            chkControlado.Size = new System.Drawing.Size(34, 19);
            chkControlado.TabIndex = 26;
            chkControlado.TabStop = true;
            chkControlado.Text = "SI";
            chkControlado.UseVisualStyleBackColor = true;
            // 
            // ProductosForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ControlLightLight;
            ClientSize = new System.Drawing.Size(860, 470);
            Controls.Add(grpControlado);
            Controls.Add(btnLimpiarBusqueda);
            Controls.Add(lblCantidad);
            Controls.Add(chkDescuentoPersonalizado);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Controls.Add(btnBuscarPorCodigo);
            Controls.Add(txtDescuentoPersonalizado);
            Controls.Add(btnEliminarProductos);
            Controls.Add(btnDetallesProducto);
            Controls.Add(btnAgregarProducto);
            Controls.Add(label6);
            Controls.Add(txtStock);
            Controls.Add(label4);
            Controls.Add(txtDescripcion);
            Controls.Add(label3);
            Controls.Add(lblTablaProductos);
            Controls.Add(txtNombre);
            Controls.Add(lblAgregarProductos);
            Controls.Add(dgvProductos);
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "ProductosForm";
            Text = "ProductosForm";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            grpControlado.ResumeLayout(false);
            grpControlado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Label lblAgregarProductos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTablaProductos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnAgregarProducto;
        private System.Windows.Forms.Button btnDetallesProducto;
        private System.Windows.Forms.Button btnEliminarProductos;
        private System.Windows.Forms.TextBox txtDescuentoPersonalizado;
        private System.Windows.Forms.Button btnBuscarPorCodigo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton chkDescuentoPersonalizado;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Button btnLimpiarBusqueda;
        private System.Windows.Forms.GroupBox grpControlado;
        private System.Windows.Forms.RadioButton chkControladoNo;
        private System.Windows.Forms.RadioButton chkControlado;
    }
}