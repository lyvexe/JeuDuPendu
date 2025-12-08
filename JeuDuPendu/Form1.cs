using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JeuDuPendu
{
    public partial class Jeu_Du_Pendu : Form
    {
        private string mot;


        public Jeu_Du_Pendu()
        {
            InitializeComponent();
            PreparationPhase1();

            Lettre();
        }

        private void PreparationPhase1()
        {
            // désactive combo lettres + btn Rejouer
            grbLettres.Enabled = false;
            btnRestart.Enabled = false;
            //supprimer le message éventuel (gagné | perdu)
            //lblResultat.Text = "";
            //active, vide, se positionne sur la zone de saisie du mot
            txtMot.Enabled = true;
            txtMot.Clear();
            txtMot.Focus();
        }

        private void Lettre()
        {
            for (int i = 0; i < 26; i++)
            {
                char Lettre = 'A';
                cboLettre.Items.Add((char)(Lettre + i));
            }
        }

        private void frmPendu_Closing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("etes vous sure de vouloir quitter ? ", "demande de confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;

            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close(); 

        }
        private void txtMot_KeyPress(object sender, KeyPressEventArgs e)
        { // validation de la saisie (touche ENTREE) => fin de la saisie du mot
            if (e.KeyChar == (char)Keys.Enter)
            {
                // vérifie qu'un mot a été tapé et qu'il est correct (uniquement lettres)
                if (!txtMot.Text.Equals("") && MotCorrect(txtMot.Text))
                {
                    // met le mot en majuscule et le mémorise dans la variable globale mot (à déclarer)
                    mot = txtMot.Text.ToUpper();
                    // annule l'affichage du mot dans la zone de texte
                    txtMot.Clear();
                    // préparation des objets graphiques pour la phase 2 (recherche du mot)
                    PreparationPhase2();
                }
                else
                {
                    // le mot n'est pas correct : message + efface la zone
                    MessageBox.Show("Le mot ne doit comporter que des lettres alphabétiques (pas d'espace, pas d'accent)", "Erreur", 
                   
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMot.Clear();
                    txtMot.Focus();
                }
            }

        }
        private bool MotCorrect(string unMot)
        { //Mettre le mot en lettres majuscules
            unMot = unMot.ToUpper();
            //Initialisation drapeau 
            bool correct = true;
            //l = position de la lettre testée dans le mot <=> tableau
            int l = 0;
            //tant que tout est OK et l < nb car. du mot
            while (correct && l < unMot.Length)
            {
                //Si la lettre plus petite que A et plus grande Z => erreur
                if (char.Parse(unMot.Substring(l, 1)) < 'A' || char.Parse(unMot.Substring(l, 1)) > 'Z')
                { correct = false; }
                l++;
            }
            return correct;
        }
        private void PreparationPhase2()
        { // effacer lettres utilisées
            lblLettreFausse.Text = "";
            // active la zone de la phase 2 (proposition de lettres) + bouton relancer
            grbLettres.Enabled = true;
            btnRestart.Enabled = true;
            // positionne le focus sur le combo des lettres
            cboLettre.Focus();
            // afficher autant de - qu'il y a de lettres dans le mot à trouver
            for (int i = 0; i < mot.Length; i++)
            {
                txtMot.Text += '-';
            }
            // désactive la zone de texte contenant le mot
            txtMot.Enabled = false;
        }

       
    }
}
    