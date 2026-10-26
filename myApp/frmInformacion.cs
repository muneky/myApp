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
using System.IO;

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
            string consulta = @"SELECT M.id, M.nombre AS Municipio, M.idestado, E.nombre AS Estado 
                                FROM municipios M 
                                INNER JOIN estados E ON M.idestado = E.id";

            DataSet ds = datos.Informacion(consulta);

            if (ds != null && ds.Tables.Count > 0)
            {
                dgvInformacion.AutoGenerateColumns = false;

                if (dgvInformacion.Columns.Count >= 4)
                {
                    dgvInformacion.Columns[0].DataPropertyName = "id";
                    dgvInformacion.Columns[1].DataPropertyName = "Municipio";
                    dgvInformacion.Columns[2].DataPropertyName = "idestado";
                    dgvInformacion.Columns[3].DataPropertyName = "Estado";
                }

                dgvInformacion.DataSource = ds.Tables[0];
                dgvInformacion.CurrentCell = null;
            }
            else
            {
                MessageBox.Show("No se pudo obtener la información de los municipios.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos CSV (.csv)|.csv|Todos los archivos (.)|.";
            openFileDialog.Title = "Seleccionar archivo CSV de Municipios";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog.FileName;
                datos = new Datos();

                try
                {
                    int cont = 0;
                    using (StreamReader sr = new StreamReader(rutaArchivo, Encoding.UTF8))
                    {
                        string linea;
                        bool linea1 = true;

                        while ((linea = sr.ReadLine()) != null)
                        {
                            if (linea1)
                            {
                                linea1 = false;
                                if (linea.ToLower().Contains("id") || linea.ToLower().Contains("nombre"))
                                    continue;
                            }

                            string[] val = linea.Split(',');
                            if (val.Length >= 3)
                            {
                                string idMun = val[0].Trim();
                                string nombreMun = val[1].Trim();
                                string idEstadoMun = val[2].Trim();

                                string consulta = $"INSERT INTO municipios (id, nombre, idestado) VALUES ({idMun}, '{nombreMun}', {idEstadoMun})";
                                if (datos.ejecutar(consulta))
                                {
                                    cont++;
                                }
                            }
                        }
                    }

                    MessageBox.Show($"Se importaron {cont} municipios correctamente desde el archivo CSV.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizaGrid(); // Refresca la tabla automáticamente
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo CSV: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

         private void frmInformacion_Activated(object sender, EventArgs e)
        { 
            ActualizaGrid();
        }

        private void dgvInformacion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dgvInformacion.Rows[e.RowIndex].Cells[0].Value);
                string municipio = dgvInformacion.Rows[e.RowIndex].Cells[1].Value.ToString();
                int idEstado = Convert.ToInt32(dgvInformacion.Rows[e.RowIndex].Cells[2].Value);

                frmAgregar actualizar = new frmAgregar(id, municipio, idEstado);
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
            if (dgvInformacion.CurrentRow != null)
            {
                int rowIndex = dgvInformacion.CurrentRow.Index;
                int id = Convert.ToInt32(dgvInformacion.Rows[rowIndex].Cells[0].Value);
                string municipio = dgvInformacion.Rows[rowIndex].Cells[1].Value.ToString();
                int idEstado = Convert.ToInt32(dgvInformacion.Rows[rowIndex].Cells[2].Value);

                frmAgregar actualizar = new frmAgregar(id, municipio, idEstado);
                actualizar.ShowDialog();

                ActualizaGrid();
            }
            else
            {
                MessageBox.Show("Primero selecciona un registro.", "Aviso", MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInformacion.CurrentRow != null)
            {
                int rowIndex = dgvInformacion.CurrentRow.Index;
                int id = Convert.ToInt32(dgvInformacion.Rows[rowIndex].Cells[0].Value);
                string municipioNombre = dgvInformacion.Rows[rowIndex].Cells[1].Value.ToString();

                DialogResult res = MessageBox.Show($"¿Desea eliminar el municipio de {municipioNombre}?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    datos = new Datos();
                    bool del = datos.ejecutar("DELETE FROM municipios WHERE id = " + id);

                    if (del)
                    {
                        MessageBox.Show("Municipio eliminado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ActualizaGrid();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el municipio de la base de datos.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Primero selecciona un registro.", "Aviso", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvInformacion_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvInformacion.ClearSelection();
                dgvInformacion.Rows[e.RowIndex].Selected = true;
                dgvInformacion.CurrentCell = dgvInformacion.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
        }
    }
}
