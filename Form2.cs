using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Ejercicio5_19881837
{
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarC_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string insertCliente;
                insertCliente = "INSERT INTO CLIENTES(NombreCliente)";
                insertCliente += "VALUES (@nombreCliente)";
                insert1 = new SqlCommand(insertCliente, conn);
                insert1.Parameters.Add(
                    new SqlParameter("@nombreCliente", SqlDbType.VarChar));
                insert1.Parameters["@nombreCliente"].Value = txtCliente.Text;
                insert1.ExecuteNonQuery();
                txtCliente.Clear();
                MessageBox.Show("Registro ingresado...", "Ingresar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro no fue ingresado...",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarC_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
        }

        private void btnVolverC_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string buscarCliente = "SELECT NombreCliente FROM CLIENTES WHERE NombreCliente = @NombreCliente";
                SqlCommand cmd = new SqlCommand(buscarCliente, conn);

                cmd.Parameters.Add(new SqlParameter("@NombreCliente", SqlDbType.VarChar, 100));
                cmd.Parameters["@NombreCliente"].Value = txtCliente.Text.Trim();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtCliente.Text = dr["NombreCliente"].ToString().Trim();
                    MessageBox.Show("Cliente encontrado en la base de datos.", "Búsqueda",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró ningún cliente con ese nombre.", "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                dr.Close();
                conn.Close();
            }
            catch
            {
                MessageBox.Show("Error al realizar la búsqueda", "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string deleteCliente = "DELETE FROM CLIENTES WHERE NombreCliente = @NombreCliente";
                SqlCommand deleteCmd = new SqlCommand(deleteCliente, conn);

                deleteCmd.Parameters.Add(new SqlParameter("@NombreCliente", SqlDbType.VarChar, 100));
                deleteCmd.Parameters["@NombreCliente"].Value = txtCliente.Text.Trim();

                int filasAfectadas = deleteCmd.ExecuteNonQuery();
                conn.Close();

                if (filasAfectadas > 0)
                {
                    txtCliente.Clear();

                    MessageBox.Show("Cliente eliminado correctamente.", "Eliminar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró ningún cliente con ese nombre para eliminar.", "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show("No se pudo eliminar el cliente. Verifique si tiene pedidos.", "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}