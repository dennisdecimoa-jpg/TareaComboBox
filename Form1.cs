namespace ConversionArea
{
    public partial class frmconversion : Form
    {
        public frmconversion()
        {
            InitializeComponent();
        }

        private void frmconversion_Load(object sender, EventArgs e)
        {
            cmbconversion.Items.Add("De lempiras a dolar");
            cmbconversion.Items.Add("De dolar a lempiras");
        }

        private void btnconversion_Click(object sender, EventArgs e)
        {
            double es = Convert.ToDouble(txtmoneda.Text);
            double ro = Convert.ToDouble(txtmoneda.Text);
            double ra = Convert.ToDouble(txtmoneda.Text);

            es = (ro * 26.57);
            ra = (ro / 26.57);

            if (cmbconversion.Text == "De dolar a lempiras")
            {
                txtresultado.Text = Convert.ToString(es);
            }

            else
            {
                txtresultado.Text = Convert.ToString(ra);
            }
        }

        private void txtresultado_TextChanged(object sender, EventArgs e)
        {
            txtresultado.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
       "¿Seguro que quieres salir?", "Confirmacion",
       MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (salir == DialogResult.Yes)
                this.Close();
        }
    }
}
