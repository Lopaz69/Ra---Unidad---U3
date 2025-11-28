using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ra___Unidad___U3
{
    public partial class Categorias : Form
    {
        public Tipo CategoriaVuelo { get; private set; }
        public Categorias()
        {
            InitializeComponent();
        }

        private void Categorias_Load(object sender, EventArgs e)
        {

        }

        private void butConfirmar_Click(object sender, EventArgs e)
        {
            if (RButTurista.Checked)//clase turista
            {
                CategoriaVuelo = new ClaseTurista(1);
            }
            else if (RButPrimera.Checked)
            {
                CategoriaVuelo = new ClasePrimera(1);
            }

            this.DialogResult = DialogResult.OK;
            new Registrar().Show();
            this.Close();
        }
    }
}
