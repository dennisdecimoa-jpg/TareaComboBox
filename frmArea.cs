using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ConversionArea
{
    public partial class frmArea : Form
    {
        public frmArea()
        {
            InitializeComponent();
        }

        private void frmArea_Load(object sender, EventArgs e)
        {
            cmbforma.Items.Add("Cuadrado");
            cmbforma.Items.Add("Rectangulo");
            cmbforma.Items.Add("Triangulo");
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double Base = Convert.ToDouble(txtbase.Text);
            double altura = Convert.ToDouble(txtaltura.Text);
            double resultado = Base * altura;
            double tr = (Base * altura) / 2;


            if (cmbforma.Text == "Cuadrado")
            {
                txtresultado.Text = Convert.ToString(resultado);
            }

            else if (cmbforma.Text == "Rectangulo")
            {
                txtresultado.Text = Convert.ToString(resultado);
            }

            else
            {
                txtresultado.Text = Convert.ToString(tr);
            }
        }

        private void txtbase_TextChanged(object sender, EventArgs e)
        {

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
