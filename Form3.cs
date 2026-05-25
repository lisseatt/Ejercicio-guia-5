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
    public partial class Form3 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        private SqlDataAdapter da1;
        private SqlDataReader dr1;

        public Form3()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        public void llenar()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT id_Cliente FROM CLIENTES", conn);
            da.Fill(ds, "CLIENTES");
            cbCliente.DataSource = ds.Tables[0].DefaultView;
            cbCliente.ValueMember = "id_Cliente";
        }

        private void btnIngresarP_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string insertPedido;
                insertPedido = "INSERT INTO PEDIDOS(id_Cliente, CantidadPedido, FechaPedido)";
                insertPedido += "VALUES (@id_Cliente, @CantidadPedido, @FechaPedido)";
                insert1 = new SqlCommand(insertPedido, conn);
                insert1.Parameters.Add(new SqlParameter("@id_Cliente", SqlDbType.Int));
                insert1.Parameters["@id_Cliente"].Value = cbCliente.Text;
                insert1.Parameters.Add(new SqlParameter("@CantidadPedido", SqlDbType.Int));
                insert1.Parameters["@CantidadPedido"].Value = nUDCant.Value;
                insert1.Parameters.Add(new SqlParameter("@FechaPedido", SqlDbType.VarChar, 200));
                insert1.Parameters["@FechaPedido"].Value = dTime1.Text;
                insert1.ExecuteNonQuery();
                cbCliente.Text = "";
                nUDCant.Value = 0;
                dTime1.Text = "";
                MessageBox.Show("Registro agregado...",
                    "Pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro no fue agregado...",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            llenar();
        }

        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            int numero;
            if (!Int32.TryParse(this.cbCliente.Text, out numero))
            {
            }
            else
            {
                try
                {
                    conn.Open();
                    int num1 = int.Parse(cbCliente.Text);
                    string seleccion;
                    seleccion = "SELECT * FROM CLIENTES WHERE Id_Cliente = " + num1;
                    da1 = new SqlDataAdapter(seleccion, conn);
                    SqlParameter prm = new SqlParameter("Id_Cliente", SqlDbType.Int);
                    prm.Value = num1;
                    da1.SelectCommand.Parameters.Add(prm);
                    dr1 = da1.SelectCommand.ExecuteReader();
                    while (dr1.Read())
                    {
                        lbNombreC.Visible = true;
                        lbNombreC.Text = dr1["NombreCliente"].ToString().Trim();
                    }
                    conn.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex + "");
                }
                if (dr1 != null)
                {
                    dr1.Close();
                }
            }
        }

        private void btnLimpiarP_Click(object sender, EventArgs e)
        {
            cbCliente.Text = "";
            nUDCant.Value = 0;
            dTime1.Text = "";
            lbNombreC.Text = "";
        }

        private void btnVolverP_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }

        private void btnEliminarP_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbCliente.Text))
                {
                    MessageBox.Show("Seleccione el ID de Cliente cuyo pedido desea eliminar.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn.Open();
                string deletePedido = "DELETE FROM PEDIDOS WHERE id_Cliente = @id_Cliente";
                SqlCommand deleteCmd = new SqlCommand(deletePedido, conn);

                deleteCmd.Parameters.Add(new SqlParameter("@id_Cliente", SqlDbType.Int));
                deleteCmd.Parameters["@id_Cliente"].Value = Convert.ToInt32(cbCliente.Text);

                int filasAfectadas = deleteCmd.ExecuteNonQuery();
                conn.Close();

                if (filasAfectadas > 0)
                {
                    cbCliente.Text = "";
                    nUDCant.Value = 0;
                    dTime1.Text = "";
                    lbNombreC.Text = "";

                    MessageBox.Show("El historial de pedidos del cliente ha sido eliminado.", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró ningún registro de pedido para eliminarr.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show("No se pudo eliminar el pedido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbCliente.Text))
                {
                    MessageBox.Show("Por favor, seleccione un ID de Cliente para buscar.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn.Open();
                string buscarPedido = "SELECT TOP 1 CantidadPedido, FechaPedido FROM PEDIDOS WHERE id_Cliente = @id_Cliente ORDER BY FechaPedido DESC";
                SqlCommand cmd = new SqlCommand(buscarPedido, conn);

                cmd.Parameters.Add(new SqlParameter("@id_Cliente", SqlDbType.Int));
                cmd.Parameters["@id_Cliente"].Value = Convert.ToInt32(cbCliente.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    nUDCant.Value = Convert.ToInt32(dr["CantidadPedido"]);
                    dTime1.Text = dr["FechaPedido"].ToString();
                    MessageBox.Show("Pedido localizado con éxito.", "Búsqueda",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontraron pedidos registrados para este cliente.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                dr.Close();
                conn.Close();
            }
            catch
            {
                MessageBox.Show("Error al intentar buscar el pedido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
