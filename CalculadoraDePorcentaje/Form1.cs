using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraDePorcentaje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Declaración de variables
            double baseValue;
            double percentage;
            double result;

            // Verificación de que los valores ingresados son válidos
            if (double.TryParse(txtBase.Text, out baseValue) && double.TryParse(txtPorcentaje.Text, out percentage))
            {
                // Cálculo del porcentaje
                result = (baseValue * percentage) / 100;

                // Mostrar el resultado
                lblResultado.Text = $"El {percentage}% de {baseValue} es {result}";
            }
            else
            {
                // Si los valores ingresados no son válidos
                MessageBox.Show("Por favor ingrese valores numéricos válidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
