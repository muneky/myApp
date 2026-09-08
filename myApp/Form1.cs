using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myApp
{
    public partial class Form1 : Form
    {
        bool save = false;
        string path;
        int contador = 0;
        int minutos = 0;
        bool bandera = false;
        public Form1()
        {
           
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            contador++;
            DateTime tiempo = DateTime.Now;
            lblReloj.Text = DateTime.Now.ToString("HH:mm:ss");
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            if (contador == 60)
            {
                minutos++;
                contador = 0;

            }
                
            lblEjecucion.Text = "Tiempo en ejecucion " + minutos.ToString();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tmrReloj_Tick_Tick(object sender, EventArgs e)
        {
            contador++;
            DateTime tiempo = DateTime.Now;
            lblReloj.Text = tiempo.ToString("HH:mm:ss");
            lblFecha.Text = tiempo.ToString("dd/MM/yyyy");
            if (contador == 60)
            {
                minutos++;
                contador = 0;

            }

            lblEjecucion.Text = "Tiempo en ejecucion " + minutos.ToString();S
        }

        private void btnEncender_Click(object sender, EventArgs e)
        {
            if (bandera == false)
            {
                bandera = true;
                tmrReloj.Enabled = true;
                btnEncender.Text = "Apagar";
            }

            {
                bandera = false;
                tmrReloj.Enabled = false;
                btnEncender.Text = "Encender";
            }
        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }
    }
    }

