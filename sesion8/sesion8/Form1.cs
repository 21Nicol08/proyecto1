namespace sesion8
{
    using System;
    using System.Globalization;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtIvaPorc.Text = "19";
            txtSubtotal.Text = "0.00";
            txtIvaValor.Text = "0.00";
            txtTotal.Text = "0.00";

            dgvItems.CellEndEdit += DgvItems_CellEndEdit;
        }

        private void DgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
         {
            CalcularTotalFila(e.RowIndex);
            CalcularTotales();
         }

        private void CalcularTotalFila(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvItems.Rows.Count) return;

            var fila = dgvItems.Rows[rowIndex];
            if (fila.IsNewRow) return;

            decimal cant = Convert.ToDecimal(fila.Cells["colCantidad"].Value ?? 0);
            decimal valorUnit = Convert.ToDecimal(fila.Cells["colValorUnitario"].Value ?? 0);

            decimal totalItem = cant * valorUnit;
            fila.Cells["colTotalItem"].Value = totalItem.ToString("F2");
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataGridViewRow fila in dgvItems.Rows)
            {
                if (fila.IsNewRow) continue;

                decimal totalItem = Convert.ToDecimal(fila.Cells["colTotalItem"].Value ?? 0);
                subtotal += totalItem;
            }

            txtSubtotal.Text = subtotal.ToString("F2");

            decimal porcIva = Convert.ToDecimal(txtIvaPorc.Text);
            decimal valorIva = subtotal * porcIva / 100;
            txtIvaValor.Text = valorIva.ToString("F2");

            txtTotal.Text = (subtotal + valorIva).ToString("F2");
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDocumento.Clear();
            txtDireccion.Clear();

            dgvItems.Rows.Clear();

            txtSubtotal.Text = "0.00";
            txtIvaValor.Text = "0.00";
            txtTotal.Text = "0.00";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupCliente_Enter(object sender, EventArgs e)
        {

        }
    }
}
