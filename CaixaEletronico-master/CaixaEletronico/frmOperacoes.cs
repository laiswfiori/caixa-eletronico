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
    public partial class frmOperacoes : Form
    {
        Singleton s;
        Conta conta;
        bool sucesso;
        int tipo;
        public frmOperacoes(Conta c, int op)
        {
            InitializeComponent();
            conta = c;
            tipo = op;

            if (tipo == 1)
            {
                pnlOperacoes.Visible = true;
                pnlTransferir.Visible = false;
                pnlTransferir.Visible = false;
                lblOp.Text = "Depósito";
            }
            else if (tipo == 2)
            {
                pnlOperacoes.Visible = true;
                pnlTransferir.Visible = false;
                pnlTransferir.Visible = false;
                lblOp.Text = "Saque";
            }
            else if (tipo == 3)
            {
                pnlOperacoes.Visible = true;
                pnlTransferir.Visible = true;
                pnlExtrato.Visible = false;
                lblOp.Text = "Transferência";
            }
            else
            {
                pnlOperacoes.Visible = false;
                pnlExtrato.Visible = true;
                lblOp.Text = "Consulta de Extrato";
                Recarregar();
            }
        }

        private void frmOperacoes_Load(object sender, EventArgs e)
        {
            s = Singleton.Instance;
        }

        public void Recarregar()
        {
            var source = new BindingSource();
            source.DataSource = conta.Transacoes;
            dgvTransacoes.DataSource = source;
        }

        private void numValor_ValueChanged(object sender, EventArgs e)
        {
            if (numValor.Value == 0)
                btnRealizar.Enabled = false;
            else
            {
                btnRealizar.Enabled = true;
            }
        }

        private void btnRealizar_Click(object sender, EventArgs e)
        {
            if (tipo == 1)
            {
                sucesso = conta.Depositar((double)numValor.Value);
                if (sucesso)
                    MessageBox.Show("Depósito realizado com sucesso!");
                else
                    MessageBox.Show("Depósito não realizado");
            }
            else if (tipo == 2)
            {
                sucesso = conta.Sacar((double)numValor.Value);
                if (sucesso)
                    MessageBox.Show("Saque realizado com sucesso!");
                else
                    MessageBox.Show("Saque não realizado");
            }
            else if (tipo == 3)
            {
                Conta x = s.BuscarConta(txtContaD.Text);
                if (x != null)
                    sucesso = conta.Transferir(x, (double)numValor.Value);
                else
                    MessageBox.Show("Conta destino não existe.");

                if (sucesso)
                    MessageBox.Show("Transferência realizada com sucesso!");
                else
                    MessageBox.Show("Transferência não realizada");
            }

        }
    }
}
