namespace CaixaEletronico
{
    partial class frmInicial
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btAdm = new Button();
            btCaixa = new Button();
            SuspendLayout();
            // 
            // btAdm
            // 
            btAdm.BackColor = Color.White;
            btAdm.Font = new Font("Gill Sans MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btAdm.ForeColor = Color.RoyalBlue;
            btAdm.Location = new Point(240, 94);
            btAdm.Margin = new Padding(3, 4, 3, 4);
            btAdm.Name = "btAdm";
            btAdm.Size = new Size(356, 103);
            btAdm.TabIndex = 0;
            btAdm.Text = "Acesso Administrativo";
            btAdm.UseVisualStyleBackColor = false;
            btAdm.Click += btAdm_Click;
            // 
            // btCaixa
            // 
            btCaixa.Font = new Font("Gill Sans MT", 16.2F, FontStyle.Bold);
            btCaixa.ForeColor = Color.RoyalBlue;
            btCaixa.Location = new Point(240, 245);
            btCaixa.Margin = new Padding(3, 4, 3, 4);
            btCaixa.Name = "btCaixa";
            btCaixa.Size = new Size(356, 103);
            btCaixa.TabIndex = 1;
            btCaixa.Text = "Caixa Eletrônico";
            btCaixa.UseVisualStyleBackColor = true;
            btCaixa.Click += btCaixa_Click;
            // 
            // frmInicial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(803, 461);
            Controls.Add(btCaixa);
            Controls.Add(btAdm);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmInicial";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CTIBank";
            ResumeLayout(false);
        }

        #endregion

        private Button btAdm;
        private Button btCaixa;
    }
}
