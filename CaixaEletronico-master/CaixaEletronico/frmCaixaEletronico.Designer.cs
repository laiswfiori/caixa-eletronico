namespace CaixaEletronico
{
    partial class frmCaixaEletronico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnVoltar = new Button();
            label1 = new Label();
            lblSaldo = new Label();
            btnDepositar = new Button();
            btnSacar = new Button();
            btnTransferir = new Button();
            btnExtrato = new Button();
            SuspendLayout();
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(18, 15);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(94, 29);
            btnVoltar.TabIndex = 0;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(676, 19);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "Saldo:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(730, 19);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(61, 20);
            lblSaldo.TabIndex = 2;
            lblSaldo.Text = "R$00,00";
            // 
            // btnDepositar
            // 
            btnDepositar.Location = new Point(234, 107);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(351, 45);
            btnDepositar.TabIndex = 1;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = true;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // btnSacar
            // 
            btnSacar.Location = new Point(234, 175);
            btnSacar.Name = "btnSacar";
            btnSacar.Size = new Size(351, 44);
            btnSacar.TabIndex = 2;
            btnSacar.Text = "Sacar";
            btnSacar.UseVisualStyleBackColor = true;
            btnSacar.Click += btnSacar_Click;
            // 
            // btnTransferir
            // 
            btnTransferir.Location = new Point(234, 238);
            btnTransferir.Name = "btnTransferir";
            btnTransferir.Size = new Size(351, 51);
            btnTransferir.TabIndex = 3;
            btnTransferir.Text = "Transferir";
            btnTransferir.UseVisualStyleBackColor = true;
            btnTransferir.Click += btnTransferir_Click;
            // 
            // btnExtrato
            // 
            btnExtrato.Location = new Point(234, 303);
            btnExtrato.Name = "btnExtrato";
            btnExtrato.Size = new Size(351, 45);
            btnExtrato.TabIndex = 4;
            btnExtrato.Text = "Ver extrato";
            btnExtrato.UseVisualStyleBackColor = true;
            btnExtrato.Click += btnExtrato_Click;
            // 
            // frmCaixaEletronico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(803, 461);
            Controls.Add(btnExtrato);
            Controls.Add(btnTransferir);
            Controls.Add(btnSacar);
            Controls.Add(btnDepositar);
            Controls.Add(lblSaldo);
            Controls.Add(label1);
            Controls.Add(btnVoltar);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmCaixaEletronico";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CTI Bank - Caixa Eletrônico";
            Load += frmCaixaEletronico_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVoltar;
        private Label label1;
        private Label lblSaldo;
        private Button btnDepositar;
        private Button btnSacar;
        private Button btnTransferir;
        private Button btnExtrato;
    }
}