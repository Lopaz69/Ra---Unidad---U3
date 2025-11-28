using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Ra___Unidad___U3
{
    public partial class Registrar : Form
    {
        public Registrar()
        {
            InitializeComponent();
        }

        private void Registrar_Load(object sender, EventArgs e)
        {

        }

        private void butRegresar_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            new Categorias().Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            DataBase db = new DataBase();
            using (MySqlConnection conn = db.GetConnection())
            { 
               conn.Open();
               string query = "INSERT INTO venta_boletos(Nombre, Edad, Partida, Destino, Tarifa) VALUES (@Nombre,@Edad,@Partida,@Destino,[value-5])";
               MySqlCommand cmd = new MySqlCommand(query, conn);
               cmd.Parameters.AddWithValue("@Nombre", txtBoxNombre.Text);











































               cmd.Parameters.AddWithValue("@Edad", int.Parse(txtBoxEdad.Text));
               cmd.Parameters.AddWithValue("@Partida", txtBoxOrigen.Text);
               cmd.Parameters.AddWithValue("@Destino", txtBoxDestino.Text);
               cmd.ExecuteNonQuery();
               MessageBox.Show("Felisidades papu te has Registro exitoso");
            }

        }
    }
}
