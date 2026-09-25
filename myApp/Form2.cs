using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myApp
{
    public partial class Form2 : Form
    {
        public string ActualizaNombre { get; set; }
        public string ActualizaCorreo { get; set; }

        public Form2(string nombre, string correo)
        {
            InitializeComponent();
            txtNombre.Text = nombre;
            txtCorreo.Text = correo;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizaNombre = txtNombre.Text;
            ActualizaCorreo = txtCorreo.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
