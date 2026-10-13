using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices.WindowsRuntime;
namespace myApp
{
    internal class Datos
    {
        SqlConnection conexion;
        string cadenaConexion = "Server=localhost;Integrated Security=false;"
        + "User=sa;password=L12345678! ;initial catalog=Agenda;";

        public Datos()
        {
            
        }
        private void conexionOpen()
        {
            try
            {
                conexion = new SqlConnection(cadenaConexion);
                conexion.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.ToString());
            }
        }

        private void conexionClose()
        {
        try
            {
                conexion.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public bool Insertar(string nombre, string paterno, string materno,
            string telefono, string correo)
        {
            try {
                conexionOpen();
            string comando = "Insert Into Datos(nombre, paterno, materno, telefono, " +
                    "correo)Values('" + nombre + "','" + paterno + 
                    "','" + materno + "','" + telefono + "','" + correo + "')";
                SqlCommand sqlCommand = new SqlCommand(comando, conexion);
                sqlCommand.ExecuteNonQuery();
                conexionClose();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error SQL: " + ex.ToString());
                return false;
            }
            }
            
        public DataSet Informacion(string comando)
        {
            DataSet ds = new DataSet();
            try 
            {
                conexionOpen();
                SqlDataAdapter da = new SqlDataAdapter(comando, conexion);
                da.Fill(ds);
                conexionClose();
                return ds;
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Error: " + ex.ToString());
                return null;
            }
        }

        }
    }
