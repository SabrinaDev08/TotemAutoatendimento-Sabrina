namespace TotemAutoatendimento
{
    public partial class frmTelaIncial : Form
    {
        public frmTelaIncial()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void lblNomeMarca_Click(object sender, EventArgs e)
        {

        }

        private void lblSubfrase_Click(object sender, EventArgs e)
        {

        }

        private void lblFrase_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {

        }

        private void picLanche_Click(object sender, EventArgs e)
        {

        }

        private void btnFazerPedido_Click(object sender, EventArgs e)
        {
            frmTelaPedidos pedidos = new frmTelaPedidos();

            pedidos.Show();

            this.Hide();
        }

        private void btnConsultarPedido_Click(object sender, EventArgs e)
        {

        }
    }
}
