using CaixaEletronico.Classes;
using CaixaEletronico;

namespace CaixaEletronico
{
    public partial class frmInicial : Form
    {
        public frmInicial()
        {
            InitializeComponent();
        }

        private void FrmInicial_Load(object sender, EventArgs e)
        {
            Singleton s = Singleton.Instance;

        }

        private void btAdm_Click(object sender, EventArgs e)
        {
            frmAdm adm = new frmAdm();
            adm.Show();
            this.Hide();
        }

        private void FrmInicial_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btCaixa_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}
