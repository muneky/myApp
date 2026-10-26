using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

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
                ActualizaGrid();
        }


private void ActualizaGrid()
        {

            datos = new Datos();
            DataSet ds = datos.Informacion("Select * from dbo.Datos");

            if (ds != null)
            {

                //dgvInformacion.Rows.Clear();

                dgvInformacion.AutoGenerateColumns = false;
                dgvInformacion.Columns[0].DataPropertyName = "id";
                dgvInformacion.Columns[1].DataPropertyName = "nombre";
                dgvInformacion.Columns[2].DataPropertyName = "paterno";
                dgvInformacion.Columns[3].DataPropertyName = "materno";
                dgvInformacion.Columns[4].DataPropertyName = "telefono";
                dgvInformacion.Columns[5].DataPropertyName = "correo";

                dgvInformacion.DataSource = ds.Tables[0];
                dgvInformacion.CurrentCell = null;
                dgvInformacion.DataSource = null;
                dgvInformacion.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("No se pudo obtener la informacion de la base de datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            frmAgregar agregar = new frmAgregar();
            agregar.Show();
        }

         private void frmInformacion_Activated(object sender, EventArgs e){ ActualizaGrid();}

        private void dgvInformacion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                int id = Convert.ToInt32(dgvInformacion.Rows[e.RowIndex].Cells[0].Value);
                string nombre = dgvInformacion.Rows[e.RowIndex].Cells[1].Value.ToString();
                string paterno = dgvInformacion.Rows[e.RowIndex].Cells[2].Value.ToString();
                string materno = dgvInformacion.Rows[e.RowIndex].Cells[3].Value.ToString();
                string telefono = dgvInformacion.Rows[e.RowIndex].Cells[4].Value.ToString();
                string correo = dgvInformacion.Rows[e.RowIndex].Cells[5].Value.ToString();

                frmAgregar actualizar = new frmAgregar(id, nombre, paterno, materno, telefono, correo);
                actualizar.ShowDialog();
                ActualizaGrid();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInformacion.SelectedRows.Count > 0)
            {
                int rowIndex = dgvInformacion.SelectedRows[0].Index;
                int id = Convert.ToInt32(dgvInformacion.Rows[rowIndex].Cells[0].Value);
                string nombre = dgvInformacion.Rows[rowIndex].Cells[1].Value.ToString();
                string paterno = dgvInformacion.Rows[rowIndex].Cells[2].Value.ToString();
                string materno = dgvInformacion.Rows[rowIndex].Cells[3].Value.ToString();
                string telefono = dgvInformacion.Rows[rowIndex].Cells[4].Value.ToString();
                string correo = dgvInformacion.Rows[rowIndex].Cells[5].Value.ToString();

                frmAgregar actualizar = new frmAgregar(id, nombre, paterno, materno, telefono, correo);
                actualizar.ShowDialog();
                ActualizaGrid(); 
            }
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInformacion.SelectedRows.Count > 0)
            {
                int rowIndex = dgvInformacion.SelectedRows[0].Index;
                int id = Convert.ToInt32(dgvInformacion.Rows[rowIndex].Cells[0].Value);

                DialogResult resultado = MessageBox.Show("Desea eliminar este registro?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    datos = new Datos();
                    bool eliminado = datos.ejecutar("Delete from dbo.Datos where id = " + id);

                    if (eliminado)
                    {
                        MessageBox.Show("Registro eliminado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ActualizaGrid(); // Vuelve a cargar el dgvInformacion en automatico
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el registro de la base de datos.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dgvInformacion_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvInformacion.ClearSelection();
                dgvInformacion.Rows[e.RowIndex].Selected = true;
                dgvInformacion.CurrentCell = dgvInformacion.Rows[e.RowIndex].Cells[0];
            }
        }
    }
}
