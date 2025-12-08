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
            this.lblLettreFausse = new System.Windows.Forms.Label();
            this.txtMot = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.picPendu = new System.Windows.Forms.PictureBox();
            this.grbLettres = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPendu)).BeginInit();
            this.grbLettres.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboLettre
            // 
            this.cboLettre.FormattingEnabled = true;
            this.cboLettre.Location = new System.Drawing.Point(264, 68);
            this.cboLettre.Name = "cboLettre";
            this.cboLettre.Size = new System.Drawing.Size(187, 21);
            this.cboLettre.TabIndex = 0;
            // 
            // lblLettreFausse
            // 
            this.lblLettreFausse.AutoSize = true;
            this.lblLettreFausse.Location = new System.Drawing.Point(6, 16);
            this.lblLettreFausse.Name = "lblLettreFausse";
            this.lblLettreFausse.Size = new System.Drawing.Size(71, 13);
            this.lblLettreFausse.TabIndex = 5;
            this.lblLettreFausse.Text = "Lettre Fausse";
            // 
            // txtMot
            // 
            this.txtMot.Location = new System.Drawing.Point(536, 276);
            this.txtMot.Name = "txtMot";
            this.txtMot.Size = new System.Drawing.Size(297, 20);
            this.txtMot.TabIndex = 6;
            this.txtMot.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMot_KeyPress);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = global::JeuDuPendu.Properties.Resources.pic_exit;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.Location = new System.Drawing.Point(697, -1);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(136, 58);
            this.btnExit.TabIndex = 9;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.BackgroundImage = global::JeuDuPendu.Properties.Resources.playagain;
            this.btnRestart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRestart.Location = new System.Drawing.Point(829, -1);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(75, 58);
            this.btnRestart.TabIndex = 8;
            this.btnRestart.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.BackgroundImage = global::JeuDuPendu.Properties.Resources.pic_Start;
            this.btnStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStart.Location = new System.Drawing.Point(563, 302);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(241, 89);
            this.btnStart.TabIndex = 7;
            this.btnStart.UseVisualStyleBackColor = true;
            // 
            // picPendu
            // 
            this.picPendu.Image = global::JeuDuPendu.Properties.Resources.pendu9;
            this.picPendu.Location = new System.Drawing.Point(198, 30);
            this.picPendu.Name = "picPendu";
            this.picPendu.Size = new System.Drawing.Size(297, 266);
            this.picPendu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPendu.TabIndex = 2;
            this.picPendu.TabStop = false;
            // 
            // grbLettres
            // 
            this.grbLettres.Controls.Add(this.cboLettre);
            this.grbLettres.Controls.Add(this.lblLettreFausse);
            this.grbLettres.Location = new System.Drawing.Point(12, 302);
            this.grbLettres.Name = "grbLettres";
            this.grbLettres.Size = new System.Drawing.Size(483, 130);
            this.grbLettres.TabIndex = 10;
            this.grbLettres.TabStop = false;
            // 
            // Jeu_Du_Pendu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 513);
            this.Controls.Add(this.grbLettres);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtMot);
            this.Controls.Add(this.picPendu);
            this.Name = "Jeu_Du_Pendu";
            this.Text = "Jeu_Du_Pendu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPendu_Closing);
            ((System.ComponentModel.ISupportInitialize)(this.picPendu)).EndInit();
            this.grbLettres.ResumeLayout(false);
            this.grbLettres.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboLettre;
        private System.Windows.Forms.PictureBox picPendu;
        private System.Windows.Forms.Label lblLettreFausse;
        private System.Windows.Forms.TextBox txtMot;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.GroupBox grbLettres;
    }
}

