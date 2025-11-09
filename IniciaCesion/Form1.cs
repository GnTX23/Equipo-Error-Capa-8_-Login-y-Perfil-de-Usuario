namespace IniciaCesion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btningresar_Click(object sender, EventArgs e)
        {
            string usuario = txtusuario.Text ?? string.Empty;
            string password = txtcontraseña.Text ?? string.Empty;

            if (usuario == "Error Capa 8" && password == "1234")
            {
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Los datos son incorrectos, inténtelo nuevamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtusuario.Text = "";
            txtcontraseña.Text = "";
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
