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
    public partial class frmInformacion : Form
    {
        Datos datos;
        public frmInformacion()
        {
            InitializeComponent();
        }

        private void frmInformacion_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }
            datos = new Datos();
            DataSet ds = datos.Informacion("Select * from Datos");
            if(ds!=null)
            {
                //dgvInformacion.DataSource = ds.Tables[0];
                ActualizaDatos(ds);
            }
            else
            {
                MessageBox.Show("Error al cargar la informacion", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizaDatos(DataSet ds)
        {
            dgvInformacion.Rows.Clear();

            dgvInformacion.AutoGenerateColumns = false;
            dgvInformacion.Columns[0].DataPropertyName = "id";
            dgvInformacion.Columns[1].DataPropertyName = "nombre";
            dgvInformacion.Columns[2].DataPropertyName = "paterno";
            dgvInformacion.Columns[3].DataPropertyName = "materno";
            dgvInformacion.Columns[4].DataPropertyName = "telefono";
            dgvInformacion.Columns[5].DataPropertyName = "correo";

            dgvInformacion.DataSource = ds.Tables[0];
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            frmAgregar agregar = new frmAgregar();
            agregar.Show();
        }

        private void frmInformacion_Activated(object sender, EventArgs e)
        {
            datos = new Datos();
            DataSet ds = datos.Informacion("Select * from Datos");
            ActualizaDatos(ds);
        }
    }
}
