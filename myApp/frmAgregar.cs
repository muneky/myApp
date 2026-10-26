using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myApp
{
    
    public partial class frmAgregar : Form
    {
        bool updateMode = false;
        int idBueno;
        Datos datos;
        public frmAgregar()
        {
            InitializeComponent();
        }

        public frmAgregar(int id, string nombre, int idEstado)
        {
            InitializeComponent();

            txtId.Text = id.ToString();
            txtNombre.Text = nombre;
            txtIdEstado.Text = idEstado.ToString();

            btnAgregar.Text = "Actualizar";
            updateMode = true;
            this.idBueno = id; 
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            datos = new Datos();

            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtIdEstado.Text))
            {
                MessageBox.Show("Primero llena todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (updateMode == true)
            {
                // ACTUALIZAR MUNICIPIO EXISTENTE en la tabla 'municipios'
                SqlCommand comando = new SqlCommand("UPDATE municipios SET id = @idNuevo, nombre = @nombre, " +
                    "idestado = @idestado WHERE id = @idBueno");
                comando.Parameters.AddWithValue("@idNuevo", Convert.ToInt32(txtId.Text));
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text);
                comando.Parameters.AddWithValue("@idestado", Convert.ToInt32(txtIdEstado.Text));
                comando.Parameters.AddWithValue("@idBueno", this.idBueno);

                bool f = datos.ejecutar(comando);

                if (f)
                {
                    MessageBox.Show("Municipio actualizado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el municipio");
                }
            }
        }
    }
    }

