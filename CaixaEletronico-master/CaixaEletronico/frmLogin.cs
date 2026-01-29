using CaixaEletronico.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaixaEletronico
{
    public partial class frmLogin : Form
    {
        private Singleton s;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;
        }

        private void txtConta_TextChanged(object sender, EventArgs e)
        {
            if (txtConta.Text.Equals(""))
                btnAcessar.Enabled = false;
            else
                btnAcessar.Enabled = true;
        }

        private void btnAcessar_Click(object sender, EventArgs e)
        {
            string numero = txtConta.Text;
            Conta c = s.BuscarConta(numero);
            if (c != null)
            {
                frmCaixaEletronico ce = new frmCaixaEletronico(c);
                ce.Show();
                this.Hide();
            }
            else
                MessageBox.Show("Conta não existe!");
        }
    }
}
