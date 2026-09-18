using System;
using System.IO; 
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
        // Variables para la ruta del archivo y el temporizador
        private string rutaArchivo = string.Empty;
        private Timer timerAutoguardado;

        public Form1()
        {
            InitializeComponent();
            ConfigurarAutoguardado();
        }

        private void tmrReloj_Tick(object sender, EventArgs e)
        {
        }

        private void ConfigurarAutoguardado()
        {
            timerAutoguardado = new Timer();
            timerAutoguardado.Interval = 30000; // 30 segundos
            timerAutoguardado.Tick += TimerAutoguardado_Tick;
        }

        // Evento al hacer clic en Guardar como
        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sfdGuardar.Filter = "Archivos de texto (.txt)|.txt|Todos los archivos (.)|.";
            sfdGuardar.Title = "Guardar como...";

            if (sfdGuardar.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = sfdGuardar.FileName;
                File.WriteAllText(rutaArchivo, txtContenido.Text);

                // AVISO 1: Confirmación de primer guardado y activación del autoguardado
                MessageBox.Show("Archivo guardado con exito. Autoguardado activado cada 30 segundos.",
                                "Guardado Inicial", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Inicia el temporizador de 30 segundos
                timerAutoguardado.Start();
            }
        }

        // Evento al hacer clic en Guardar
        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rutaArchivo))
            {
                File.WriteAllText(rutaArchivo, txtContenido.Text);

                // AVISO 2: Confirma el guardado manual
                MessageBox.Show("Archivo guardado correctamente.",
                                "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);

                timerAutoguardado.Start();
            }
            else
            {
                guardarComoToolStripMenuItem_Click(sender, e);
            }
        }

        private void archivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // Evento que se ejecuta cada 30 segundos
        private void TimerAutoguardado_Tick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rutaArchivo))
            {
                try
                {
                    File.WriteAllText(rutaArchivo, txtContenido.Text);

                    // AVISO 3: Notificacion del autoguardado 
                    MessageBox.Show($"Autoguardado realizado con exito a las {DateTime.Now:HH:mm:ss}",
                                    "Autoguardado Automatico", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al autoguardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ofpAbrir.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (ofpAbrir.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofpAbrir.FileName;
                txtContenido.Text = System.IO.File.ReadAllText(rutaArchivo);
                timerAutoguardado.Start();
            }
        }

        private void sfdGuardar_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Limpia el texto
            txtContenido.Clear();

            // Reinicia la ruta del archivo activo
            rutaArchivo = string.Empty;

            // Detiene el temporizador de autoguardado para no sobreescribir el archivo anterior
            if (timerAutoguardado != null)
            {
                timerAutoguardado.Stop();
            }
        }

        
        private void label1_Click(object sender, EventArgs e) 
        {
            
        }
        private void label1_Click_1(object sender, EventArgs e)
        {
            
        }
        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) 
        {
            
        }
    }
}



    
