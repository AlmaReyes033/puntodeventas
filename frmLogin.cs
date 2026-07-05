using MySql.Data.MySqlClient;
using puntodeventas;
using System;
using System.Windows.Forms;

namespace Punto.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUser.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Error, complete todos los campos ", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string usuario = txtUser.Text.Trim();
            string contrasena = txtPassword.Text.Trim();

            conexion acceso = new conexion();
            MySqlConnection conexionData = acceso.getConection();

            if (conexionData == null)
            {
                MessageBox.Show("Error al conectar a la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string consulta = "SELECT password, nombre_completo FROM usuarios WHERE BINARY username= @usuario";

                MySqlCommand comando = new MySqlCommand(consulta, conexionData);
                comando.Parameters.AddWithValue("@usuario", usuario);
                MySqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    string passwordBD = reader["password"].ToString();
                    string nombrePersona = reader["nombre_completo"].ToString();

                    if (contrasena == passwordBD)
                    {
                        reader.Close();
                        conexionData.Close();

                        MessageBox.Show("¡Bienvenido al sistema!\nAcceso concedido : " + nombrePersona, "Acceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        frmProductos pantallaProductos = new frmProductos();
                        pantallaProductos.Show();
                        this.Hide();
                    }
                    else
                    {
                        reader.Close();
                        conexionData.Close();
                        MessageBox.Show("Usuario o contraseña incorrectos", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
                else
                {
                    reader.Close();
                    conexionData.Close();
                    MessageBox.Show("Usuario o contraseña incorrectos", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
