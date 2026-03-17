using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_4845347
{
    public partial class Form1 : Form
    {
        OleDbConnection conexion = new OleDbConnection(
        @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:C:\Users\n8804\OneDrive\Desktop\3º\ARCIDES\PRACTICA3_A\CRUDS\XD.accdb");
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double Base, Altura, Perimetro, Superficie;

            Base = Convert.ToDouble(txtBase.Text);
            Altura = Convert.ToDouble(txtAltura.Text);

            Perimetro = 2 * (Base + Altura);
            Superficie = Base * Altura;

            txtPerimetro.Text = Perimetro.ToString();
            txtSuperficie.Text = Superficie.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBase.Clear();
            txtAltura.Clear();
            txtPerimetro.Clear();
            txtSuperficie.Clear();

            txtBase.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            conexion.Open();

            string consulta = "INSERT INTO Rectangulo (Base,Altura,Perimetro,Superficie) VALUES (@Base,@Altura,@Perimetro,@Superficie)";

            OleDbCommand comando = new OleDbCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@Base", txtBase.Text);
            comando.Parameters.AddWithValue("@Altura", txtAltura.Text);
            comando.Parameters.AddWithValue("@Perimetro", txtPerimetro.Text);
            comando.Parameters.AddWithValue("@Superficie", txtSuperficie.Text);

            comando.ExecuteNonQuery();

            MessageBox.Show("Datos guardados");

            conexion.Close();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            conexion.Open();

            string consulta = "SELECT * FROM Rectangulo WHERE Base=@Base";

            OleDbCommand comando = new OleDbCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@Base", txtBase.Text);

            OleDbDataReader lector = comando.ExecuteReader();

            if (lector.Read())
            {
                txtAltura.Text = lector["Altura"].ToString();
                txtPerimetro.Text = lector["Perimetro"].ToString();
                txtSuperficie.Text = lector["Superficie"].ToString();
            }

            conexion.Close();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            conexion.Open();

            string consulta = "UPDATE Rectangulo SET Altura=@Altura,Perimetro=@Perimetro,Superficie=@Superficie WHERE Base=@Base";

            OleDbCommand comando = new OleDbCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@Altura", txtAltura.Text);
            comando.Parameters.AddWithValue("@Perimetro", txtPerimetro.Text);
            comando.Parameters.AddWithValue("@Superficie", txtSuperficie.Text);
            comando.Parameters.AddWithValue("@Base", txtBase.Text);

            comando.ExecuteNonQuery();

            MessageBox.Show("Datos modificados");

            conexion.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            conexion.Open();

            string consulta = "DELETE FROM Rectangulo WHERE Base=@Base";

            OleDbCommand comando = new OleDbCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@Base", txtBase.Text);

            comando.ExecuteNonQuery();

            MessageBox.Show("Registro eliminado");

            conexion.Close();
        }
    }
}
