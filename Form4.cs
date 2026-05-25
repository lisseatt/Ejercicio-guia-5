using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio5_19881837
{
    public partial class Form4 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form4()
        {
            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string insertLibro;
                insertLibro = "INSERT INTO LIBROS(id_Libro, Titulo, Autor) VALUES (@id_Libro, @Titulo, @Autor)";
                insert1 = new SqlCommand(insertLibro, conn);

                insert1.Parameters.Add(new SqlParameter("@id_Libro", SqlDbType.Int));
                insert1.Parameters["@id_Libro"].Value = txtIdLibro.Text;

                insert1.Parameters.Add(new SqlParameter("@Titulo", SqlDbType.VarChar, 200));
                insert1.Parameters["@Titulo"].Value = txtTitulo.Text;

                insert1.Parameters.Add(new SqlParameter("@Autor", SqlDbType.VarChar, 200));
                insert1.Parameters["@Autor"].Value = txtAutor.Text;

                insert1.ExecuteNonQuery();

                txtIdLibro.Clear();
                txtTitulo.Clear();
                txtAutor.Clear();

                MessageBox.Show("Libro registrado con éxito...", "Ingresar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro del libro no fue ingresado...",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string deleteLibro = "DELETE FROM LIBROS WHERE id_Libro = @id_Libro";
                SqlCommand deleteCmd = new SqlCommand(deleteLibro, conn);

                deleteCmd.Parameters.Add(new SqlParameter("@id_Libro", SqlDbType.Int));
                deleteCmd.Parameters["@id_Libro"].Value = txtIdLibro.Text;

                int filasAfectadas = deleteCmd.ExecuteNonQuery();
                conn.Close();

                if (filasAfectadas > 0)
                {
                    txtIdLibro.Clear();
                    MessageBox.Show("Libro eliminado correctamente.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró ningún libro con ese ID.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show("No se pudo eliminar el libro seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarL_Click(object sender, EventArgs e)
        {
            txtIdLibro.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
        }

        private void btnVolverL_Click(object sender, EventArgs e)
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
                string buscarLibro = "SELECT Titulo, Autor FROM LIBROS WHERE id_Libro = @id_Libro";
                SqlCommand cmd = new SqlCommand(buscarLibro, conn);

                cmd.Parameters.Add(new SqlParameter("@id_Libro", SqlDbType.Int));
                cmd.Parameters["@id_Libro"].Value = Convert.ToInt32(txtIdLibro.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtTitulo.Text = dr["Titulo"].ToString().Trim();
                    txtAutor.Text = dr["Autor"].ToString().Trim();
                }
                else
                {
                    MessageBox.Show("No se encontró ningún libro con ese ID.", "Advertencia",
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
    }
}
