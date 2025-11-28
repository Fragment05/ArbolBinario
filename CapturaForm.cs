using System;
using System.Windows.Forms;

namespace ArbolBinario
{
    public partial class CapturaForm : Form
    {
        public string ValorCapturado { get; private set; }

        public CapturaForm(string mensaje)
        {
            InitializeComponent();
            lblTitulo.Text = mensaje;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtValor.Text))
            {
                ValorCapturado = txtValor.Text.Trim();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Por favor ingrese un valor válido.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
