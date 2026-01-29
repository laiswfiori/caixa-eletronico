namespace CaixaEletronico
{
    partial class frmOperacoes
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
            lblOp = new Label();
            label2 = new Label();
            numValor = new NumericUpDown();
            btnRealizar = new Button();
            label1 = new Label();
            txtContaD = new TextBox();
            pnlTransferir = new Panel();
            pnlOperacoes = new Panel();
            pnlExtrato = new Panel();
            lblExtrato = new Label();
            dgvTransacoes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numValor).BeginInit();
            pnlTransferir.SuspendLayout();
            pnlOperacoes.SuspendLayout();
            pnlExtrato.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransacoes).BeginInit();
            SuspendLayout();
            // 
            // lblOp
            // 
            lblOp.AutoSize = true;
            lblOp.Font = new Font("Gill Sans MT", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOp.ForeColor = Color.SteelBlue;
            lblOp.Location = new Point(116, 45);
            lblOp.Name = "lblOp";
            lblOp.Size = new Size(0, 27);
            lblOp.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 84);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Valor:";
            // 
            // numValor
            // 
            numValor.DecimalPlaces = 2;
            numValor.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numValor.Location = new Point(116, 82);
            numValor.Margin = new Padding(3, 2, 3, 2);
            numValor.Maximum = new decimal(new int[] { -559939584, 902409669, 54, 0 });
            numValor.Name = "numValor";
            numValor.Size = new Size(131, 23);
            numValor.TabIndex = 2;
            // 
            // btnRealizar
            // 
            btnRealizar.Location = new Point(121, 152);
            btnRealizar.Margin = new Padding(3, 2, 3, 2);
            btnRealizar.Name = "btnRealizar";
            btnRealizar.Size = new Size(107, 22);
            btnRealizar.TabIndex = 3;
            btnRealizar.Text = "Realizar";
            btnRealizar.UseVisualStyleBackColor = true;
            btnRealizar.Click += btnRealizar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 5;
            label1.Text = "Conta Destino:";
            // 
            // txtContaD
            // 
            txtContaD.Location = new Point(103, 11);
            txtContaD.Name = "txtContaD";
            txtContaD.Size = new Size(131, 23);
            txtContaD.TabIndex = 6;
            // 
            // pnlTransferir
            // 
            pnlTransferir.Controls.Add(txtContaD);
            pnlTransferir.Controls.Add(label1);
            pnlTransferir.Location = new Point(11, 107);
            pnlTransferir.Name = "pnlTransferir";
            pnlTransferir.Size = new Size(263, 40);
            pnlTransferir.TabIndex = 7;
            pnlTransferir.Visible = false;
            // 
            // pnlOperacoes
            // 
            pnlOperacoes.Controls.Add(pnlTransferir);
            pnlOperacoes.Controls.Add(btnRealizar);
            pnlOperacoes.Controls.Add(numValor);
            pnlOperacoes.Controls.Add(label2);
            pnlOperacoes.Controls.Add(lblOp);
            pnlOperacoes.Location = new Point(196, 62);
            pnlOperacoes.Name = "pnlOperacoes";
            pnlOperacoes.Size = new Size(286, 200);
            pnlOperacoes.TabIndex = 8;
            pnlOperacoes.Visible = false;
            // 
            // pnlExtrato
            // 
            pnlExtrato.Controls.Add(lblExtrato);
            pnlExtrato.Controls.Add(dgvTransacoes);
            pnlExtrato.Location = new Point(206, 25);
            pnlExtrato.Name = "pnlExtrato";
            pnlExtrato.Size = new Size(267, 273);
            pnlExtrato.TabIndex = 9;
            pnlExtrato.Visible = false;
            // 
            // lblExtrato
            // 
            lblExtrato.AutoSize = true;
            lblExtrato.Font = new Font("Gill Sans MT", 13.8F, FontStyle.Bold);
            lblExtrato.ForeColor = Color.SteelBlue;
            lblExtrato.Location = new Point(44, 9);
            lblExtrato.Name = "lblExtrato";
            lblExtrato.Size = new Size(173, 27);
            lblExtrato.TabIndex = 10;
            lblExtrato.Text = "Consultar Extrato";
            // 
            // dgvTransacoes
            // 
            dgvTransacoes.BackgroundColor = Color.SteelBlue;
            dgvTransacoes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransacoes.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvTransacoes.Location = new Point(14, 44);
            dgvTransacoes.Name = "dgvTransacoes";
            dgvTransacoes.RowHeadersWidth = 51;
            dgvTransacoes.Size = new Size(239, 220);
            dgvTransacoes.TabIndex = 0;
            // 
            // frmOperacoes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(703, 346);
            Controls.Add(pnlExtrato);
            Controls.Add(pnlOperacoes);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmOperacoes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CTI Bank - Caixa Eletrônico - Operações";
            Load += frmOperacoes_Load;
            ((System.ComponentModel.ISupportInitialize)numValor).EndInit();
            pnlTransferir.ResumeLayout(false);
            pnlTransferir.PerformLayout();
            pnlOperacoes.ResumeLayout(false);
            pnlOperacoes.PerformLayout();
            pnlExtrato.ResumeLayout(false);
            pnlExtrato.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransacoes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblOp;
        private Label label2;
        private NumericUpDown numValor;
        private Button btnRealizar;
        private Label label1;
        private TextBox txtContaD;
        private Panel pnlTransferir;
        private Panel pnlOperacoes;
        private Panel pnlExtrato;
        private DataGridView dgvTransacoes;
        private Label lblExtrato;
    }
}