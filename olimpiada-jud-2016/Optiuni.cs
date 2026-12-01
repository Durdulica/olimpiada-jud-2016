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
    public partial class Optiuni : Form
    {
        public Optiuni()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if(!Int32.TryParse(txtVarsta.Text, out int val))
            {
                MessageBox.Show("Varsta trebuie sa fie un numar!", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);   
                txtVarsta.Focus();
                return;
            }

            if (!Int32.TryParse(txtInaltime.Text, out val))
            {
                MessageBox.Show("Inaltimea trebuie sa fie un numar!", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtInaltime.Focus();
                return;
            }

            if (!Int32.TryParse(txtGreutate.Text, out val))
            {
                MessageBox.Show("Greutatea trebuie sa fie un numar!", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtGreutate.Focus();
                return;
            }

            int suma = Int32.Parse(txtVarsta.Text) + Int32.Parse(txtVarsta.Text) + Int32.Parse(txtVarsta.Text);
            if (suma < 250)
            {
                txtNecesar.Text = "1800";
                txtNecesarCom.Text = "1800";
                txtNecesarMeniu.Text = "1800";
            }
            else if (suma >= 250 && suma <= 275)
            {
                txtNecesar.Text = "2200";
                txtNecesarCom.Text = "2200";
                txtNecesarMeniu.Text = "2200";
            }
            else
            {
                txtNecesar.Text = "2500";
                txtNecesarCom.Text = "2500";
                txtNecesarMeniu.Text = "2500";
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Optiuni_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
