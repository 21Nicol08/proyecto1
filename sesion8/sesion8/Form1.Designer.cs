namespace sesion8
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDocumento = new Label();
            txtDocumento = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            groupCliente = new GroupBox();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            txtTotal = new TextBox();
            label1 = new Label();
            txtIvaValor = new TextBox();
            lblIvaValor = new Label();
            txtIvaPorc = new TextBox();
            lbliva = new Label();
            txtSubtotal = new TextBox();
            lblSub = new Label();
            dgvItems = new DataGridView();
            ColDescripcion = new DataGridViewTextBoxColumn();
            ColCantidad = new DataGridViewTextBoxColumn();
            ColValorUnitario = new DataGridViewTextBoxColumn();
            ColTotalItem = new DataGridViewTextBoxColumn();
            groupCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(100, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(20, 50);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(73, 15);
            lblDocumento.TabIndex = 2;
            lblDocumento.Text = "Documento:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(100, 50);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(100, 23);
            txtDocumento.TabIndex = 3;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(20, 80);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(63, 15);
            lblDireccion.TabIndex = 4;
            lblDireccion.Text = "Direccion: ";
            lblDireccion.Click += label3_Click;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(100, 80);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(100, 23);
            txtDireccion.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 110);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(44, 15);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "Fecha: ";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(100, 110);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(211, 23);
            dtpFecha.TabIndex = 7;
            // 
            // groupCliente
            // 
            groupCliente.Controls.Add(btnLimpiar);
            groupCliente.Controls.Add(btnCalcular);
            groupCliente.Controls.Add(txtTotal);
            groupCliente.Controls.Add(label1);
            groupCliente.Controls.Add(txtIvaValor);
            groupCliente.Controls.Add(lblIvaValor);
            groupCliente.Controls.Add(txtIvaPorc);
            groupCliente.Controls.Add(lbliva);
            groupCliente.Controls.Add(txtSubtotal);
            groupCliente.Controls.Add(lblSub);
            groupCliente.Controls.Add(dgvItems);
            groupCliente.Controls.Add(lblNombre);
            groupCliente.Controls.Add(dtpFecha);
            groupCliente.Controls.Add(txtNombre);
            groupCliente.Controls.Add(lblFecha);
            groupCliente.Controls.Add(lblDocumento);
            groupCliente.Controls.Add(txtDireccion);
            groupCliente.Controls.Add(txtDocumento);
            groupCliente.Controls.Add(lblDireccion);
            groupCliente.Location = new Point(10, 10);
            groupCliente.Name = "groupCliente";
            groupCliente.Size = new Size(865, 270);
            groupCliente.TabIndex = 8;
            groupCliente.TabStop = false;
            groupCliente.Text = "Datos del cliente:";
            groupCliente.Enter += groupCliente_Enter;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(170, 170);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(60, 170);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 17;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(596, 226);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(496, 226);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 15;
            label1.Text = "Total General:";
            // 
            // txtIvaValor
            // 
            txtIvaValor.Location = new Point(596, 196);
            txtIvaValor.Name = "txtIvaValor";
            txtIvaValor.ReadOnly = true;
            txtIvaValor.Size = new Size(100, 23);
            txtIvaValor.TabIndex = 14;
            // 
            // lblIvaValor
            // 
            lblIvaValor.AutoSize = true;
            lblIvaValor.Location = new Point(496, 196);
            lblIvaValor.Name = "lblIvaValor";
            lblIvaValor.Size = new Size(56, 15);
            lblIvaValor.TabIndex = 13;
            lblIvaValor.Text = "Valor IVA:";
            // 
            // txtIvaPorc
            // 
            txtIvaPorc.Location = new Point(596, 166);
            txtIvaPorc.Name = "txtIvaPorc";
            txtIvaPorc.Size = new Size(100, 23);
            txtIvaPorc.TabIndex = 12;
            txtIvaPorc.Text = "19";
            // 
            // lbliva
            // 
            lbliva.AutoSize = true;
            lbliva.Location = new Point(496, 166);
            lbliva.Name = "lbliva";
            lbliva.Size = new Size(48, 15);
            lbliva.TabIndex = 11;
            lbliva.Text = "IVA (%):";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(596, 136);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(100, 23);
            txtSubtotal.TabIndex = 10;
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Location = new Point(496, 136);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(55, 15);
            lblSub.TabIndex = 9;
            lblSub.Text = "SubTotal:";
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { ColDescripcion, ColCantidad, ColValorUnitario, ColTotalItem });
            dgvItems.Location = new Point(350, 20);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(500, 100);
            dgvItems.TabIndex = 8;
            // 
            // ColDescripcion
            // 
            ColDescripcion.HeaderText = "Descripcion";
            ColDescripcion.Name = "ColDescripcion";
            // 
            // ColCantidad
            // 
            ColCantidad.HeaderText = "Cantidad";
            ColCantidad.Name = "ColCantidad";
            // 
            // ColValorUnitario
            // 
            ColValorUnitario.HeaderText = "Valor Unitario";
            ColValorUnitario.Name = "ColValorUnitario";
            // 
            // ColTotalItem
            // 
            ColTotalItem.HeaderText = "Total Item";
            ColTotalItem.Name = "ColTotalItem";
            ColTotalItem.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 291);
            Controls.Add(groupCliente);
            Name = "Form1";
            Text = "Form1";
            groupCliente.ResumeLayout(false);
            groupCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDocumento;
        private TextBox txtDocumento;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private GroupBox groupCliente;
        private DataGridView dgvItems;
        private DataGridViewTextBoxColumn ColDescripcion;
        private DataGridViewTextBoxColumn ColCantidad;
        private DataGridViewTextBoxColumn ColValorUnitario;
        private DataGridViewTextBoxColumn ColTotalItem;
        private Label lblSub;
        private Label lbliva;
        private TextBox txtSubtotal;
        private TextBox txtIvaPorc;
        private Label lblIvaValor;
        private Label label1;
        private TextBox txtIvaValor;
        private Button btnCalcular;
        private TextBox txtTotal;
        private Button btnLimpiar;
    }
}
