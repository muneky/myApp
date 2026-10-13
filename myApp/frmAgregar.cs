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
    public partial class frmAgregar : Form
    {

        Datos datos;
        public frmAgregar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            try { 
            datos = new Datos();
            bool f = datos.Insertar(txtNombre.Text, txtPaterno.Text,
                txtMaterno.Text, txtTelefono.Text, txtCorreo.Text);
            if (f)
            {
                MessageBox.Show("Registro agregado correctamente");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al agregar el registro");
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
