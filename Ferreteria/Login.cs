namespace Ferreteria
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsuario.Text == "admin" && txtContrasenia.Text == "admin")
                {
                    MessageBox.Show("Bienvenido al sistema de ferretería", "Inicio de sesión exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Productos productos = new Productos();
                    this.Hide();
                    productos.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos. Inténtalo de nuevo.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtContrasenia.Text = "";
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
