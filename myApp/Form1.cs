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
    public partial class Form1 : Form
    {
        List<persona> personas = new List<persona>();
        public Form1()
        {
            InitializeComponent();
            personas.Add(new persona("Daniela Torres", "8714739512", 1));

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }

        private void dgvInformacion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (var persona in personas)
            {
                dgvInformacion.Rows.Add();
                dgvInformacion[2, dgvInformacion.Rows.Count - 1].Value = persona.Numero;
                dgvInformacion[0, dgvInformacion.Rows.Count - 1].Value = persona.Nombree;
                dgvInformacion[1, dgvInformacion.Rows.Count - 1].Value = persona.Telefono;


            }
        }
    }
}
