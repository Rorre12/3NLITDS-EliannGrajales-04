using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _3NLITDS_EliannGrajales_04
{
    public partial class Form1: Form
    {
        string ConexionSQL = "Server=localhost;Port=3306;Database=3nlitdselianngrajales07;Uid=root;Pwd=1234;";
        public Form1()
        {
            InitializeComponent();
            tbnombre.TextChanged += validarNombre;
            tbapellidos.TextChanged += validarApellido;
            tbedad.TextChanged += validarEdad;
            tbestatura.TextChanged += validarEstatura;
            tbtelefono.Leave += validarTelefono;
        }

        private void insertarregistro(string nombre, string apellidos, string telefono, decimal estatura, int edad, string genero)
        {
                using (MySqlConnection conexion = new MySqlConnection(ConexionSQL))
                {
                    conexion.Open();
                    string insertquery = "INSERT INTO registros (nombre, apellidos, telefono, estatura, edad, genero) VALUES (@nombre, @apellidos, @telefono, @estatura, @edad, @genero)";
                    using (MySqlCommand comando = new MySqlCommand(insertquery, conexion))
                    {
                        comando.Parameters.AddWithValue("@nombre", nombre);
                        comando.Parameters.AddWithValue("@apellidos", apellidos);
                        comando.Parameters.AddWithValue("@edad", edad);
                        comando.Parameters.AddWithValue("@genero", genero);
                        comando.Parameters.AddWithValue("@estatura", estatura);
                        comando.Parameters.AddWithValue("@telefono", telefono);
                        comando.ExecuteNonQuery();
                    }
                    conexion.Close();
                }            
           
        }

        private bool esenterovalido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private bool edadvalida(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private bool telefonovalida(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esenterovalido(textBox.Text))
            {
                MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                textBox.Clear();
            
            }
        }
        private void validarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esenterovalido(textBox.Text))
            {
                MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                textBox.Clear();
            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!edadvalida(textBox.Text))
            {
                MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                textBox.Clear();
            }
        }
        private void validarEstatura(object sender, EventArgs e)
        {
            
        }
        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!telefonovalida(textBox.Text))
            {
                MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                textBox.Clear();
            }
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbtelefono.Clear();
            tbestatura.Clear();
            tbedad.Clear();
            rbhombre.Checked = false;
            rbmujer.Checked = false;

        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            string nombre = tbnombre.Text;
            string apellidos = tbapellidos.Text;
            string telefono = tbtelefono.Text;
            string estatura = tbestatura.Text;
            string edad = tbedad.Text;
            string genero = "";
            if (rbhombre.Checked)
            {
                genero = "masculino";
            }else if (rbmujer.Checked)
            {
                genero = "femenino";
            }
            else
            {
                genero = "NULL";
            }

            insertarregistro(nombre, apellidos, telefono, Convert.ToDecimal(estatura), Convert.ToInt32(edad), genero);

            string datos = $"nombre:{nombre}\n Apellidos:{apellidos}\r\n telefono:{telefono}\r\n estatura:{estatura}\r\n edad:{edad}\r\n genero: {genero}\r\n";
            //MessageBox.Show(datos, "valores guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MessageBox.Show("Registro insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
