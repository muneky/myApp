using CsvHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myApp
{
    public partial class Form1 : Form
    {
        List<Persona> registros = new List<Persona>();

        public Form1()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {

        }

        private void dgvInformacion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 3)
            {
                var confirmacion = MessageBox.Show("¿Deseas eliminar este registro?",
                                                   "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    dgvRegistros.Rows.RemoveAt(e.RowIndex);
                    GuardarEnDisco();
                    lblEstado.Text = "Registro eliminado y cambios guardados en disco.";
                }
            }

            if (e.ColumnIndex == 4)
            {
                string nombreActual = dgvRegistros.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
                string correoActual = dgvRegistros.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";

                Form2 editar = new Form2(nombreActual, correoActual);

                if (editar.ShowDialog() == DialogResult.OK)
                {
                    dgvRegistros.Rows[e.RowIndex].Cells[1].Value = editar.ActualizaNombre;
                    dgvRegistros.Rows[e.RowIndex].Cells[2].Value = editar.ActualizaCorreo;

                    GuardarEnDisco();

                    lblEstado.Text = "Registro actualizado.";
                }
            }
        } 

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (ofdCSV.ShowDialog() == DialogResult.OK)
            {
                dgvRegistros.Rows.Clear();

                using (var reader = new StreamReader(ofdCSV.FileName, Encoding.UTF8))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    registros = csv.GetRecords<Persona>().ToList();
                }

                foreach (var registro in registros)
                {
                    dgvRegistros.Rows.Add(registro.id, registro.name, registro.email);
                }

                lblEstado.Text = $"Archivo cargado correctamente. Total de registros: {registros.Count}";
            }
        } 

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void GuardarEnDisco()
        {
            if (string.IsNullOrEmpty(ofdCSV.FileName)) return;

            registros.Clear();

            foreach (DataGridViewRow fila in dgvRegistros.Rows)
            {
                if (!fila.IsNewRow) 
                {
                    Persona p = new Persona();
                    p.id = Convert.ToInt32(fila.Cells[0].Value);
                    p.name = fila.Cells[1].Value?.ToString();
                    p.email = fila.Cells[2].Value?.ToString();

                    registros.Add(p);
                }
            }

            using (var writer = new StreamWriter(ofdCSV.FileName, false, Encoding.UTF8))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(registros);
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ofdCSV.FileName))
            {
                lblEstado.Text = "Advertencia: Primero debes cargar un archivo CSV.";
                return;
            }

            GuardarEnDisco();
            lblEstado.Text = "El archivo CSV se ha guardado.";
        }
    } 
}     
