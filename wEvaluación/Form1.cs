using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wEvaluación
{
    public partial class frmActividadEvaluativa : Form
    {
        public frmActividadEvaluativa()
        {
            InitializeComponent();
        }

        private void btnProbar_Click(object sender, EventArgs e)
        {
            lstResumen.Items.Clear();

            //Se realizan validaciones basicas
            if (!double.TryParse(txtCosto.Text, out double costo))
            {
                MessageBox.Show("Por favor ingresa un costo válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = txtNombre.Text.ToLower().Trim();
            if (nombre != "laptop" && nombre != "celular" && nombre != "tablet")
            {
                MessageBox.Show("Se debe ingresar un nombre valido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Se crea el dispositivo y se calcula el costo de su mantenimiento
            // Antes para crear cada dispositivo no se usaba el patron de diseño factory, lo que hacia que el codigo
            // se viera desorganizado y menos legible.
            // Aunque el formulario tenga un listbox, este solo muestra un resultado, seria mas adecuado un label o textbox en readonly.
            Dispositivo dispositivo = DispositivoFactory.CrearDispositivo(nombre, costo);

            double mantenimiento = dispositivo.CalcularMantenimiento();
            lstResumen .Items.Add("Costo de mantenimiento de " + nombre + ": " + mantenimiento);
        }
    }
}
