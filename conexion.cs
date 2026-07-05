using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punto.Forms
{
    internal class conexion
    {

        private readonly string cadena;

        public conexion()
        {
            cadena = "Server=Localhost; Database=puntodb; Uid=root; Pwd=; Port=3306";
        }

        public MySqlConnection getConection()
        {
            try
            {
                MySqlConnection con = new MySqlConnection(cadena);
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de coneccion : " + ex.Message);
                return null;
            }
        }
    }
}