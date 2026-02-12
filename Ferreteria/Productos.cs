using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ferreteria
{
    public partial class Productos : Form
    {
        public Productos()
        {
            InitializeComponent();
            DisplayProductos();
        }


        SqlConnection con = new SqlConnection(@"Server=localhost\SQLEXPRESS; Database=Ferreteria; Trusted_Connection=True; TrustServerCertificate=True;");
        private int selectedId = -1;
        private void DisplayProductos()
        {
            try
            {
                if (con.State == ConnectionState.Open) con.Close();
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Productos", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProductos.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lbClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            clientes.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Ventas ventas = new Ventas();
            ventas.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)

        {
            Login entrar = new Login();
            entrar.Show();
            this.Hide();
        }
        private void ResetFields()
        {
            txtNombreDelProducto.Clear();
            cmbCategoria.Items.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
            selectedId = -1;

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (con.State == ConnectionState.Open) con.Close();
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Productos (NombreDelProducto, Categoria, Cantidad, Precio) VALUES (@NombreDelProducto, @Categoria, @Cantidad, @Precio)", con);
                cmd.Parameters.AddWithValue("@NombreDelProducto", txtNombreDelProducto.Text);
                cmd.Parameters.AddWithValue("@Categoria", cmbCategoria.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidad.Text));
                cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Producto insertado correctamente");
                DisplayProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProductos.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombreDelProducto.Text = row.Cells["NombreDelProducto"].Value.ToString();
                cmbCategoria.Text = row.Cells["Categoria"].Value.ToString();
                txtCantidad.Text = row.Cells["Cantidad"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
            }
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (selectedId == -1) return;
            try
            {
                if (con.State == ConnectionState.Open) con.Close();
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Productos SET NombreDelProducto = @NombreDelProducto, Categoria = @Categoria, Cantidad = @Cantidad, Precio = @Precio WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@NombreDelProducto", txtNombreDelProducto.Text);
                cmd.Parameters.AddWithValue("@Categoria", cmbCategoria.Text);
                cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidad.Text));
                cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                cmd.Parameters.AddWithValue("@Id", selectedId);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Producto actualizado correctamente");
                DisplayProductos();
                selectedId = -1;
                ResetFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;
            DialogResult result = MessageBox.Show("¿Está seguro de que desea eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (con.State == ConnectionState.Open) con.Close();
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Productos WHERE Id = @Id", con);
                    cmd.Parameters.AddWithValue("@Id", selectedId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Producto eliminado correctamente");
                    DisplayProductos();
                    selectedId = -1;
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
    }
}
