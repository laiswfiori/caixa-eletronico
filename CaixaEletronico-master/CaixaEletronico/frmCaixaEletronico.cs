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
    public partial class frmCaixaEletronico : Form
    {
        Singleton s;
        Conta conta;
        public frmCaixaEletronico(Conta c)
        {
            InitializeComponent();
            conta = c;
            lblSaldo.Text = conta.Saldo.ToString("c");
        }
        private void frmCaixaEletronico_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            frmInicial i = new frmInicial();
            i.Show();
            this.Hide();
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            frmOperacoes d = new frmOperacoes(conta, 1);
            this.Hide();
            d.ShowDialog();
            this.Show();
            lblSaldo.Text = conta.Saldo.ToString("c");
        }

        private void btnSacar_Click(object sender, EventArgs e)
        {
            frmOperacoes s = new frmOperacoes(conta, 2);
            this.Hide();
            s.ShowDialog();
            this.Show();
            lblSaldo.Text = conta.Saldo.ToString("c");
        }

        private void btnTransferir_Click(object sender, EventArgs e)
        {
            frmOperacoes s = new frmOperacoes(conta, 3);
            this.Hide();
            s.ShowDialog();
            this.Show();
            lblSaldo.Text = conta.Saldo.ToString("c");
        }

        private void btnExtrato_Click(object sender, EventArgs e)
        {
            frmOperacoes s = new frmOperacoes(conta, 4);
            this.Hide();
            s.ShowDialog();
            this.Show();
            lblSaldo.Text = conta.Saldo.ToString("c");
        }
    }
}
