using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArbolBinario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        FuncionArbolB arbol = new FuncionArbolB();

        private void buttonInsertar_Click(object sender, EventArgs e)
        {
            using (CapturaForm frm = new CapturaForm("Ingrese un valor para insertar"))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    int valor = int.Parse(frm.ValorCapturado);
                    arbol.Insertar(valor);
                    Resultado.Text = $"Insertado: {valor}";
                }
            }
        }



        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            using (CapturaForm frm = new CapturaForm("Ingrese un valor para buscar"))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    int valor = int.Parse(frm.ValorCapturado);
                    bool existe = arbol.Buscar(valor);
                    Resultado.Text = existe ? "Sí está en el árbol" : "No existe";
                }
            }
        }

        private void buttonInorden_Click(object sender, EventArgs e)
        {
            Resultado.Text = arbol.InOrden();
        }

        private void buttonHojas_Click(object sender, EventArgs e)
        {
           Resultado.Text = $"Nodos hoja: {arbol.ContarHojas()}";
        }

        private void buttonNiveles_Click(object sender, EventArgs e)
        {
            Resultado.Text = arbol.RecorridoPorNiveles();
        }

        private void buttonAltura_Click(object sender, EventArgs e)
        {
            Resultado.Text = $"Altura del árbol: {arbol.Altura()}";
        }

    }
}




