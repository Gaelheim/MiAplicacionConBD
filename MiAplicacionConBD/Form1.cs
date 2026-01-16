using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;

namespace MiAplicacionConBD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            ConexionBD conexionDB = new ConexionBD();
            bool exito = conexionDB.ProbarConexion();
            if (exito)
            {
                lblResultado.Text = "✅ Conexión exitosa"; lblResultado.ForeColor = System.Drawing.Color.Green;
                MessageBox.Show("¡Conexión exitosa a la base de datos!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblResultado.Text = "❌ Error en conexión"; lblResultado.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show("No se pudo conectar a la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
