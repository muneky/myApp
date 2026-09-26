using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myApp
{


    public partial class Form1 : Form
    {
        String Nombre;
        String Edad;
        String Sexo;
        String Intereses;

        public Form1()
        {
            InitializeComponent();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Falta tu nombre.");
                return;
            }
            if (txtEdad.Text == "")
            {
                MessageBox.Show("Falta tu edad.");
                return;
            }

            Nombre = txtNombre.Text;
            Edad = txtEdad.Text;

            if (rbtnMasculino.Checked == false && rbtnFemenino.Checked == false && rbtnOtro.Checked == false)
            {
                MessageBox.Show("Falta tu sexo.");
                return;
            }
            if (cbxDeportes.Checked == false && cbxMusica.Checked == false && cbxLectura.Checked == false)
            {
                MessageBox.Show("Falta tu interes.");
                return;
            }

            Sexo = "Otro";
            if (rbtnMasculino.Checked)
            {
                Sexo = "Masculino";
               
            }
            if (rbtnFemenino.Checked)
            {
                Sexo = "Femenino";
            }
            if (rbtnOtro.Checked)
            {
                Sexo = "Otro";
            }

            Intereses = "";
            if (cbxDeportes.Checked)
            {
                Intereses = "Deportes ";
            }
            if (cbxMusica.Checked)
            {
                Intereses = "Musica ";
            }
            if (cbxLectura.Checked)
            {
                Intereses = "Lectura ";
            }


            lblFormulario.Text = txtNombre.Text + ", " + txtEdad.Text + ", " + "Sexo: " + Sexo + " Intereses: " + Intereses;
        }


        private void toolStripStatusLabel1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
