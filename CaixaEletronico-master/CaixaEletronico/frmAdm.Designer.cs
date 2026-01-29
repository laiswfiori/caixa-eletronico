namespace CaixaEletronico
{
    partial class frmAdm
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
            dgvContas = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            chbEspecial = new CheckBox();
            chbStatus = new CheckBox();
            txtNumero = new TextBox();
            numSaldo = new NumericUpDown();
            numLimite = new NumericUpDown();
            cbxTipo = new ComboBox();
            btVoltar = new Button();
            btCancelar = new Button();
            btCadastrar = new Button();
            btSalvar = new Button();
            btExcluir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSaldo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLimite).BeginInit();
            SuspendLayout();
            // 
            // dgvContas
            // 
            dgvContas.AllowUserToAddRows = false;
            dgvContas.AllowUserToDeleteRows = false;
            dgvContas.AllowUserToOrderColumns = true;
            dgvContas.BackgroundColor = Color.SteelBlue;
            dgvContas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContas.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvContas.Location = new Point(14, 16);
            dgvContas.Margin = new Padding(3, 4, 3, 4);
            dgvContas.Name = "dgvContas";
            dgvContas.RowHeadersWidth = 51;
            dgvContas.Size = new Size(297, 396);
            dgvContas.TabIndex = 0;
            dgvContas.CellClick += dgvContas_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(336, 55);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 1;
            label1.Text = "Número da conta:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(416, 96);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 2;
            label2.Text = "Tipo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(409, 157);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 3;
            label3.Text = "Saldo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(405, 213);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 4;
            label4.Text = "Limite:";
            // 
            // chbEspecial
            // 
            chbEspecial.AutoSize = true;
            chbEspecial.Location = new Point(481, 280);
            chbEspecial.Margin = new Padding(3, 4, 3, 4);
            chbEspecial.Name = "chbEspecial";
            chbEspecial.Size = new Size(85, 24);
            chbEspecial.TabIndex = 5;
            chbEspecial.Text = "Especial";
            chbEspecial.UseVisualStyleBackColor = true;
            // 
            // chbStatus
            // 
            chbStatus.AutoSize = true;
            chbStatus.Enabled = false;
            chbStatus.Location = new Point(481, 325);
            chbStatus.Margin = new Padding(3, 4, 3, 4);
            chbStatus.Name = "chbStatus";
            chbStatus.Size = new Size(71, 24);
            chbStatus.TabIndex = 6;
            chbStatus.Text = "Status";
            chbStatus.UseVisualStyleBackColor = true;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(481, 44);
            txtNumero.Margin = new Padding(3, 4, 3, 4);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(138, 27);
            txtNumero.TabIndex = 1;
            // 
            // numSaldo
            // 
            numSaldo.Enabled = false;
            numSaldo.Location = new Point(481, 157);
            numSaldo.Margin = new Padding(3, 4, 3, 4);
            numSaldo.Name = "numSaldo";
            numSaldo.Size = new Size(138, 27);
            numSaldo.TabIndex = 3;
            // 
            // numLimite
            // 
            numLimite.Location = new Point(481, 213);
            numLimite.Margin = new Padding(3, 4, 3, 4);
            numLimite.Name = "numLimite";
            numLimite.Size = new Size(138, 27);
            numLimite.TabIndex = 4;
            // 
            // cbxTipo
            // 
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Items.AddRange(new object[] { "Conta Corrente", "Conta Poupança" });
            cbxTipo.Location = new Point(481, 96);
            cbxTipo.Margin = new Padding(3, 4, 3, 4);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(138, 28);
            cbxTipo.TabIndex = 2;
            cbxTipo.SelectedIndexChanged += cbxTipo_SelectedIndexChanged;
            // 
            // btVoltar
            // 
            btVoltar.Location = new Point(14, 420);
            btVoltar.Margin = new Padding(3, 4, 3, 4);
            btVoltar.Name = "btVoltar";
            btVoltar.Size = new Size(86, 31);
            btVoltar.TabIndex = 7;
            btVoltar.Text = "&Voltar";
            btVoltar.UseVisualStyleBackColor = true;
            btVoltar.Click += btVoltar_Click;
            // 
            // btCancelar
            // 
            btCancelar.Location = new Point(106, 420);
            btCancelar.Margin = new Padding(3, 4, 3, 4);
            btCancelar.Name = "btCancelar";
            btCancelar.Size = new Size(86, 31);
            btCancelar.TabIndex = 8;
            btCancelar.Text = "&Cancelar";
            btCancelar.UseVisualStyleBackColor = true;
            btCancelar.Click += btCancelar_Click;
            // 
            // btCadastrar
            // 
            btCadastrar.Location = new Point(405, 381);
            btCadastrar.Margin = new Padding(3, 4, 3, 4);
            btCadastrar.Name = "btCadastrar";
            btCadastrar.Size = new Size(86, 31);
            btCadastrar.TabIndex = 9;
            btCadastrar.Text = "C&adastrar";
            btCadastrar.UseVisualStyleBackColor = true;
            btCadastrar.Click += btCadastrar_Click;
            // 
            // btSalvar
            // 
            btSalvar.Location = new Point(497, 381);
            btSalvar.Margin = new Padding(3, 4, 3, 4);
            btSalvar.Name = "btSalvar";
            btSalvar.Size = new Size(86, 31);
            btSalvar.TabIndex = 10;
            btSalvar.Text = "&Salvar";
            btSalvar.UseVisualStyleBackColor = true;
            btSalvar.Click += btSalvar_Click;
            // 
            // btExcluir
            // 
            btExcluir.Location = new Point(590, 381);
            btExcluir.Margin = new Padding(3, 4, 3, 4);
            btExcluir.Name = "btExcluir";
            btExcluir.Size = new Size(86, 31);
            btExcluir.TabIndex = 11;
            btExcluir.Text = "&Excluir";
            btExcluir.UseVisualStyleBackColor = true;
            btExcluir.Click += btExcluir_Click;
            // 
            // frmAdm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(803, 461);
            Controls.Add(btExcluir);
            Controls.Add(btSalvar);
            Controls.Add(btCadastrar);
            Controls.Add(btCancelar);
            Controls.Add(btVoltar);
            Controls.Add(cbxTipo);
            Controls.Add(numLimite);
            Controls.Add(numSaldo);
            Controls.Add(txtNumero);
            Controls.Add(chbStatus);
            Controls.Add(chbEspecial);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvContas);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAdm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CTIBank - Painel Administrativo";
            Load += frmAdm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSaldo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLimite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvContas;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox chbEspecial;
        private CheckBox chbStatus;
        private TextBox txtNumero;
        private NumericUpDown numSaldo;
        private NumericUpDown numLimite;
        private ComboBox cbxTipo;
        private Button btVoltar;
        private Button btCancelar;
        private Button btCadastrar;
        private Button btSalvar;
        private Button btExcluir;
    }
}