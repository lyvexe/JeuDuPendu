namespace JeuDuPendu
{
    partial class Jeu_Du_Pendu
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.cboLettre = new System.Windows.Forms.ComboBox();
            this.picStart = new System.Windows.Forms.PictureBox();
            this.picRestart = new System.Windows.Forms.PictureBox();
            this.picPendu = new System.Windows.Forms.PictureBox();
            this.lblLettreFausse = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRestart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPendu)).BeginInit();
            this.SuspendLayout();
            // 
            // cboLettre
            // 
            this.cboLettre.FormattingEnabled = true;
            this.cboLettre.Location = new System.Drawing.Point(308, 370);
            this.cboLettre.Name = "cboLettre";
            this.cboLettre.Size = new System.Drawing.Size(187, 21);
            this.cboLettre.TabIndex = 0;
            // 
            // picStart
            // 
            this.picStart.Image = global::JeuDuPendu.Properties.Resources.pic_Start;
            this.picStart.Location = new System.Drawing.Point(619, 302);
            this.picStart.Name = "picStart";
            this.picStart.Size = new System.Drawing.Size(120, 39);
            this.picStart.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStart.TabIndex = 4;
            this.picStart.TabStop = false;
            // 
            // picRestart
            // 
            this.picRestart.Image = global::JeuDuPendu.Properties.Resources.playagain;
            this.picRestart.Location = new System.Drawing.Point(833, 12);
            this.picRestart.Name = "picRestart";
            this.picRestart.Size = new System.Drawing.Size(47, 46);
            this.picRestart.TabIndex = 3;
            this.picRestart.TabStop = false;
            // 
            // picPendu
            // 
            this.picPendu.Image = global::JeuDuPendu.Properties.Resources.pendu9;
            this.picPendu.Location = new System.Drawing.Point(198, 33);
            this.picPendu.Name = "picPendu";
            this.picPendu.Size = new System.Drawing.Size(297, 266);
            this.picPendu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPendu.TabIndex = 2;
            this.picPendu.TabStop = false;
            // 
            // lblLettreFausse
            // 
            this.lblLettreFausse.AutoSize = true;
            this.lblLettreFausse.Location = new System.Drawing.Point(52, 370);
            this.lblLettreFausse.Name = "lblLettreFausse";
            this.lblLettreFausse.Size = new System.Drawing.Size(71, 13);
            this.lblLettreFausse.TabIndex = 5;
            this.lblLettreFausse.Text = "Lettre Fausse";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(536, 276);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(297, 20);
            this.textBox1.TabIndex = 6;
            // 
            // Jeu_Du_Pendu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 513);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblLettreFausse);
            this.Controls.Add(this.picStart);
            this.Controls.Add(this.picRestart);
            this.Controls.Add(this.picPendu);
            this.Controls.Add(this.cboLettre);
            this.Name = "Jeu_Du_Pendu";
            this.Text = "Jeu_Du_Pendu";
            ((System.ComponentModel.ISupportInitialize)(this.picStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRestart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPendu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboLettre;
        private System.Windows.Forms.PictureBox picPendu;
        private System.Windows.Forms.PictureBox picRestart;
        private System.Windows.Forms.PictureBox picStart;
        private System.Windows.Forms.Label lblLettreFausse;
        private System.Windows.Forms.TextBox textBox1;
    }
}

