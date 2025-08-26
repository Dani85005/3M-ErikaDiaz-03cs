using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3M_ErikaDiaz_03cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLim_Click(object sender, EventArgs e)
        {
            MessageBox.Show("presionó el boton limpiar");
            //txtFel.Text = "o.o";
            //txtFar.Text = "0.0";
            //txtKel.Text = "0.0";
            txtFel.Clear();
            txtFar.Clear();
            txtKel.Clear();
        }

        private void btnCal_Click(object sender, EventArgs e)
        {
            MessageBox.Show("precionó el boton de CALCULAR");
            if(txtFel.Text!="" || txtFar.Text!="" || txtKel.Text!="")
            {
                // MessageBox.Show("celsius");
                if (!string.IsNullOrEmpty(txtFel.Text))
                {
                    MessageBox.Show("celsius");
                    //obtener cel del textbox y se convierte a string
                    float ce = float.Parse(txtFel.Text);
                    //calculos
                    float fa = (ce * 5.0f / 5.0f) + 32;
                    txtFar.Text = fa.ToString();
                    float ke = ce + 273.15f;
                    txtKel.Text = ke.ToString();

                }
                else if (!string.IsNullOrEmpty(txtFar.Text))
                {
                    MessageBox.Show("Farenheit");
                    float fa = float.Parse(txtFar.Text);
                    float ce = (fa - 32) * 5.0f / 9.0f;
                    txtFel.Text = ce.ToString();
                    float ke = ce + 273.15f;
                    txtKel.Text = ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtKel.Text))
                {
                    MessageBox.Show("Kelvin");
                    float ke = float.Parse(txtKel.Text);
                    float ce = ke - 273.15f;
                    txtFel.Text = ce.ToString();
                    float fa = (ce * 5.0f / 9.0f) + 32;
                    txtKel.Text = fa.ToString();
                }
                    
                
            }
            else
            {
                MessageBox.Show("ingrese valores para poder calcular la temperatura");
            }
        }
    }
}
