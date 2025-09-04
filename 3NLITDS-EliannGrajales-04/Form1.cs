using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLITDS_EliannGrajales_04
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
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
                genero = "no seleccionado";
            }
            string datos = $"nombre:{nombre}\r\n Apellidos:{apellidos}\r\n telefono:{telefono}\r\n estatura:{estatura}\r\n edad:{edad}\r\n" +
                $"genero: {genero}\r\n";
            MessageBox.Show(datos, "valores guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //aa
            //ss
        }
    }
}
