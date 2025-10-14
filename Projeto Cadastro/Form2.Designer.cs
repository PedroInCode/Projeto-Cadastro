namespace Projeto_Cadastro
{
    partial class Frm_Confirmacao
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
            this.Btn_Voltar = new System.Windows.Forms.Button();
            this.Lbl_Result_2 = new System.Windows.Forms.Label();
            this.Lbl_Confirmacao_2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Btn_Voltar
            // 
            this.Btn_Voltar.BackColor = System.Drawing.Color.LightGray;
            this.Btn_Voltar.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Voltar.ForeColor = System.Drawing.Color.Black;
            this.Btn_Voltar.Location = new System.Drawing.Point(1085, 29);
            this.Btn_Voltar.Name = "Btn_Voltar";
            this.Btn_Voltar.Size = new System.Drawing.Size(89, 30);
            this.Btn_Voltar.TabIndex = 27;
            this.Btn_Voltar.Text = "Voltar";
            this.Btn_Voltar.UseVisualStyleBackColor = false;
            this.Btn_Voltar.Click += new System.EventHandler(this.Btn_Voltar_Click);
            // 
            // Lbl_Result_2
            // 
            this.Lbl_Result_2.AutoSize = true;
            this.Lbl_Result_2.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Result_2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Lbl_Result_2.Location = new System.Drawing.Point(29, 70);
            this.Lbl_Result_2.Name = "Lbl_Result_2";
            this.Lbl_Result_2.Size = new System.Drawing.Size(104, 25);
            this.Lbl_Result_2.TabIndex = 29;
            this.Lbl_Result_2.Text = "Resultado:";
            // 
            // Lbl_Confirmacao_2
            // 
            this.Lbl_Confirmacao_2.AutoSize = true;
            this.Lbl_Confirmacao_2.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Confirmacao_2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Lbl_Confirmacao_2.Location = new System.Drawing.Point(29, 29);
            this.Lbl_Confirmacao_2.Name = "Lbl_Confirmacao_2";
            this.Lbl_Confirmacao_2.Size = new System.Drawing.Size(222, 25);
            this.Lbl_Confirmacao_2.TabIndex = 28;
            this.Lbl_Confirmacao_2.Text = "Confirmação dos Dados:";
            // 
            // Frm_Confirmacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1323, 836);
            this.Controls.Add(this.Btn_Voltar);
            this.Controls.Add(this.Lbl_Result_2);
            this.Controls.Add(this.Lbl_Confirmacao_2);
            this.Name = "Frm_Confirmacao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Confirmação";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Frm_Confirmacao_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_Voltar;
        private System.Windows.Forms.Label Lbl_Confirmacao_2;
        public System.Windows.Forms.Label Lbl_Result_2;
    }
}