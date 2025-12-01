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
        public Jeu_Du_Pendu()
        {
            InitializeComponent();


            Lettre();
        }


        private void Lettre()
        {
            for (int i = 0; i < 26; i++)
            {
                char Lettre = 'A';
                cboLettre.Items.Add((char)(Lettre + i));
            }
        }

    }
}
