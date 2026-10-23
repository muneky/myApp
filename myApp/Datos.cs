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
        string cadenaConexion = "Server=localhost,1433;Database=Agenda;Integrated Security=false;"
        + "User Id=sa;Password=L12345678!;TrustServerCertificate=True;";

        public Datos()
        {
            
        }
        private SqlConnection conexionOpen()
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al abrir conexion: " + ex.ToString());
                return null;
            }
        }

        private void conexionClose(SqlConnection conexion)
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

        public bool ejecutar(string command)
        {
            try {
                SqlConnection conectar = conexionOpen();
                SqlCommand sqlCommand = new SqlCommand(command, conectar);
                sqlCommand.ExecuteNonQuery();
                conexionClose(conectar);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.ToString());
                return false;
            }
            }

        public bool ejecutar(SqlCommand command)
        {
            try
            {
                SqlConnection conectar = conexionOpen();
                command.Connection = conectar;
                command.ExecuteNonQuery();
                conexionClose(conectar);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.ToString());
                return false;
            }
        }
            
        public DataSet Informacion(string comando)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlConnection conecta = conexionOpen();
                SqlDataAdapter da = new SqlDataAdapter(comando, conecta);
                da.Fill(ds);
                conexionClose(conecta);
                return ds;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error real de SQL: " + ex.ToString());
                return null;
            }
        }

        }
    }
