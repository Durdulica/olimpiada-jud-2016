using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace olimpiada_jud_2016
{
    public partial class Creare_Cont_Client : Form
    {
        public Creare_Cont_Client()
        {
            InitializeComponent();
        }

        private void Creare_Cont_Client_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnCreareCont_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show("Campul email nu poate fi gol!","Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            if (txtNume.Text == "")

            {
                MessageBox.Show("Campul nume nu poate fi gol!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNume.Focus();
                return;
            }

            if (txtPrenume.Text == "")
            {
                MessageBox.Show("Campul prenume nu poate fi gol!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrenume.Focus();
                return;
            }

            if (txtAdresa.Text == "")
            {
                MessageBox.Show("Campul confirmare parola nu poate fi gol!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAdresa.Focus();
                return;
            }

            if (txtParola.Text == "")
            {
                MessageBox.Show("Campul parola nu poate fi gol!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtParola.Focus();
                return;
            }

            if (txtParola.Text == "")
            {
                MessageBox.Show("Campul confirmare parola nu poate fi gol!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtParola2.Focus();
                return;
            }

            if(txtParola.Text != txtParola2.Text)
            {
                MessageBox.Show("Parolele nu coincid!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtParola2.Focus();
                txtParola2.Text = "";
                return;
            }

            //creare cont, validare email, email nu se repeta
            //Start.ActiveForm.Show();
            Close();
        }
    }
}
