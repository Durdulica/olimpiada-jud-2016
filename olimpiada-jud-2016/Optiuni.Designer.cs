namespace olimpiada_jud_2016
{
    partial class Optiuni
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabCalcKcal = new System.Windows.Forms.TabPage();
            this.btnCalc = new System.Windows.Forms.Button();
            this.txtNecesar = new System.Windows.Forms.TextBox();
            this.txtInaltime = new System.Windows.Forms.TextBox();
            this.txtGreutate = new System.Windows.Forms.TextBox();
            this.txtVarsta = new System.Windows.Forms.TextBox();
            this.lblGreutate = new System.Windows.Forms.Label();
            this.lblNecesar = new System.Windows.Forms.Label();
            this.lblInaltime = new System.Windows.Forms.Label();
            this.lblVarsta = new System.Windows.Forms.Label();
            this.tabComanda = new System.Windows.Forms.TabPage();
            this.btnComanda = new System.Windows.Forms.Button();
            this.txtNecesarCom = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtKcal = new System.Windows.Forms.TextBox();
            this.lblKcal = new System.Windows.Forms.Label();
            this.dgvComanda = new System.Windows.Forms.DataGridView();
            this.tabMeniu = new System.Windows.Forms.TabPage();
            this.lblText = new System.Windows.Forms.Label();
            this.btnGenereaza = new System.Windows.Forms.Button();
            this.txtBuget = new System.Windows.Forms.TextBox();
            this.lblBuget = new System.Windows.Forms.Label();
            this.txtNecesarMeniu = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvMeniu = new System.Windows.Forms.DataGridView();
            this.tabGrafic = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.tabCalcKcal.SuspendLayout();
            this.tabComanda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComanda)).BeginInit();
            this.tabMeniu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeniu)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabCalcKcal);
            this.tabControl1.Controls.Add(this.tabComanda);
            this.tabControl1.Controls.Add(this.tabMeniu);
            this.tabControl1.Controls.Add(this.tabGrafic);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(762, 565);
            this.tabControl1.TabIndex = 0;
            // 
            // tabCalcKcal
            // 
            this.tabCalcKcal.Controls.Add(this.btnCalc);
            this.tabCalcKcal.Controls.Add(this.txtNecesar);
            this.tabCalcKcal.Controls.Add(this.txtInaltime);
            this.tabCalcKcal.Controls.Add(this.txtGreutate);
            this.tabCalcKcal.Controls.Add(this.txtVarsta);
            this.tabCalcKcal.Controls.Add(this.lblGreutate);
            this.tabCalcKcal.Controls.Add(this.lblNecesar);
            this.tabCalcKcal.Controls.Add(this.lblInaltime);
            this.tabCalcKcal.Controls.Add(this.lblVarsta);
            this.tabCalcKcal.Location = new System.Drawing.Point(4, 28);
            this.tabCalcKcal.Name = "tabCalcKcal";
            this.tabCalcKcal.Padding = new System.Windows.Forms.Padding(3);
            this.tabCalcKcal.Size = new System.Drawing.Size(754, 533);
            this.tabCalcKcal.TabIndex = 0;
            this.tabCalcKcal.Text = "CalculatorKcal";
            this.tabCalcKcal.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(85, 209);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(99, 37);
            this.btnCalc.TabIndex = 3;
            this.btnCalc.Text = "Calculeaza";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // txtNecesar
            // 
            this.txtNecesar.Enabled = false;
            this.txtNecesar.Location = new System.Drawing.Point(558, 93);
            this.txtNecesar.Name = "txtNecesar";
            this.txtNecesar.ReadOnly = true;
            this.txtNecesar.Size = new System.Drawing.Size(152, 27);
            this.txtNecesar.TabIndex = 5;
            this.txtNecesar.TabStop = false;
            // 
            // txtInaltime
            // 
            this.txtInaltime.Location = new System.Drawing.Point(179, 93);
            this.txtInaltime.Name = "txtInaltime";
            this.txtInaltime.Size = new System.Drawing.Size(152, 27);
            this.txtInaltime.TabIndex = 1;
            // 
            // txtGreutate
            // 
            this.txtGreutate.Location = new System.Drawing.Point(179, 142);
            this.txtGreutate.Name = "txtGreutate";
            this.txtGreutate.Size = new System.Drawing.Size(152, 27);
            this.txtGreutate.TabIndex = 2;
            // 
            // txtVarsta
            // 
            this.txtVarsta.Location = new System.Drawing.Point(179, 44);
            this.txtVarsta.Name = "txtVarsta";
            this.txtVarsta.Size = new System.Drawing.Size(152, 27);
            this.txtVarsta.TabIndex = 0;
            // 
            // lblGreutate
            // 
            this.lblGreutate.AutoSize = true;
            this.lblGreutate.Location = new System.Drawing.Point(37, 145);
            this.lblGreutate.Name = "lblGreutate";
            this.lblGreutate.Size = new System.Drawing.Size(95, 19);
            this.lblGreutate.TabIndex = 12;
            this.lblGreutate.Text = "Greutate (kg)";
            // 
            // lblNecesar
            // 
            this.lblNecesar.AutoSize = true;
            this.lblNecesar.Location = new System.Drawing.Point(440, 96);
            this.lblNecesar.Name = "lblNecesar";
            this.lblNecesar.Size = new System.Drawing.Size(99, 19);
            this.lblNecesar.TabIndex = 11;
            this.lblNecesar.Text = "Necesar zilnic";
            // 
            // lblInaltime
            // 
            this.lblInaltime.AutoSize = true;
            this.lblInaltime.Location = new System.Drawing.Point(37, 96);
            this.lblInaltime.Name = "lblInaltime";
            this.lblInaltime.Size = new System.Drawing.Size(95, 19);
            this.lblInaltime.TabIndex = 10;
            this.lblInaltime.Text = "Inaltime (cm)";
            // 
            // lblVarsta
            // 
            this.lblVarsta.AutoSize = true;
            this.lblVarsta.Location = new System.Drawing.Point(37, 47);
            this.lblVarsta.Name = "lblVarsta";
            this.lblVarsta.Size = new System.Drawing.Size(84, 19);
            this.lblVarsta.TabIndex = 9;
            this.lblVarsta.Text = "Varsta (ani)";
            // 
            // tabComanda
            // 
            this.tabComanda.Controls.Add(this.btnComanda);
            this.tabComanda.Controls.Add(this.txtNecesarCom);
            this.tabComanda.Controls.Add(this.label4);
            this.tabComanda.Controls.Add(this.txtTotal);
            this.tabComanda.Controls.Add(this.lblTotal);
            this.tabComanda.Controls.Add(this.txtKcal);
            this.tabComanda.Controls.Add(this.lblKcal);
            this.tabComanda.Controls.Add(this.dgvComanda);
            this.tabComanda.Location = new System.Drawing.Point(4, 28);
            this.tabComanda.Name = "tabComanda";
            this.tabComanda.Padding = new System.Windows.Forms.Padding(3);
            this.tabComanda.Size = new System.Drawing.Size(754, 533);
            this.tabComanda.TabIndex = 1;
            this.tabComanda.Text = "Comanda";
            this.tabComanda.UseVisualStyleBackColor = true;
            // 
            // btnComanda
            // 
            this.btnComanda.Location = new System.Drawing.Point(426, 441);
            this.btnComanda.Name = "btnComanda";
            this.btnComanda.Size = new System.Drawing.Size(113, 35);
            this.btnComanda.TabIndex = 3;
            this.btnComanda.Text = "Comanda";
            this.btnComanda.UseVisualStyleBackColor = true;
            // 
            // txtNecesarCom
            // 
            this.txtNecesarCom.Enabled = false;
            this.txtNecesarCom.Location = new System.Drawing.Point(186, 403);
            this.txtNecesarCom.Name = "txtNecesarCom";
            this.txtNecesarCom.ReadOnly = true;
            this.txtNecesarCom.Size = new System.Drawing.Size(152, 27);
            this.txtNecesarCom.TabIndex = 0;
            this.txtNecesarCom.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(68, 406);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 19);
            this.label4.TabIndex = 21;
            this.label4.Text = "Necesar zilnic";
            // 
            // txtTotal
            // 
            this.txtTotal.Enabled = false;
            this.txtTotal.Location = new System.Drawing.Point(186, 490);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(152, 27);
            this.txtTotal.TabIndex = 2;
            this.txtTotal.TabStop = false;
            this.txtTotal.Text = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(68, 493);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(71, 19);
            this.lblTotal.TabIndex = 19;
            this.lblTotal.Text = "Pret Total";
            // 
            // txtKcal
            // 
            this.txtKcal.Enabled = false;
            this.txtKcal.Location = new System.Drawing.Point(186, 446);
            this.txtKcal.Name = "txtKcal";
            this.txtKcal.ReadOnly = true;
            this.txtKcal.Size = new System.Drawing.Size(152, 27);
            this.txtKcal.TabIndex = 1;
            this.txtKcal.TabStop = false;
            this.txtKcal.Text = "0";
            // 
            // lblKcal
            // 
            this.lblKcal.AutoSize = true;
            this.lblKcal.Location = new System.Drawing.Point(68, 449);
            this.lblKcal.Name = "lblKcal";
            this.lblKcal.Size = new System.Drawing.Size(72, 19);
            this.lblKcal.TabIndex = 17;
            this.lblKcal.Text = "Total Kcal";
            // 
            // dgvComanda
            // 
            this.dgvComanda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComanda.Location = new System.Drawing.Point(17, 22);
            this.dgvComanda.Name = "dgvComanda";
            this.dgvComanda.Size = new System.Drawing.Size(722, 365);
            this.dgvComanda.TabIndex = 0;
            // 
            // tabMeniu
            // 
            this.tabMeniu.Controls.Add(this.lblText);
            this.tabMeniu.Controls.Add(this.btnGenereaza);
            this.tabMeniu.Controls.Add(this.txtBuget);
            this.tabMeniu.Controls.Add(this.lblBuget);
            this.tabMeniu.Controls.Add(this.txtNecesarMeniu);
            this.tabMeniu.Controls.Add(this.label1);
            this.tabMeniu.Controls.Add(this.dgvMeniu);
            this.tabMeniu.Location = new System.Drawing.Point(4, 28);
            this.tabMeniu.Name = "tabMeniu";
            this.tabMeniu.Padding = new System.Windows.Forms.Padding(3);
            this.tabMeniu.Size = new System.Drawing.Size(754, 533);
            this.tabMeniu.TabIndex = 2;
            this.tabMeniu.Text = "Generare Meniu";
            this.tabMeniu.UseVisualStyleBackColor = true;
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblText.Location = new System.Drawing.Point(34, 177);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(209, 19);
            this.lblText.TabIndex = 22;
            this.lblText.Text = "Meniurile optime pentru dvs:";
            // 
            // btnGenereaza
            // 
            this.btnGenereaza.Location = new System.Drawing.Point(206, 124);
            this.btnGenereaza.Name = "btnGenereaza";
            this.btnGenereaza.Size = new System.Drawing.Size(94, 29);
            this.btnGenereaza.TabIndex = 2;
            this.btnGenereaza.Text = "Genereaza";
            this.btnGenereaza.UseVisualStyleBackColor = true;
            // 
            // txtBuget
            // 
            this.txtBuget.Location = new System.Drawing.Point(206, 66);
            this.txtBuget.Name = "txtBuget";
            this.txtBuget.Size = new System.Drawing.Size(94, 27);
            this.txtBuget.TabIndex = 1;
            // 
            // lblBuget
            // 
            this.lblBuget.AutoSize = true;
            this.lblBuget.Location = new System.Drawing.Point(34, 69);
            this.lblBuget.Name = "lblBuget";
            this.lblBuget.Size = new System.Drawing.Size(51, 19);
            this.lblBuget.TabIndex = 19;
            this.lblBuget.Text = "Buget:";
            // 
            // txtNecesarMeniu
            // 
            this.txtNecesarMeniu.Enabled = false;
            this.txtNecesarMeniu.Location = new System.Drawing.Point(206, 24);
            this.txtNecesarMeniu.Name = "txtNecesarMeniu";
            this.txtNecesarMeniu.ReadOnly = true;
            this.txtNecesarMeniu.Size = new System.Drawing.Size(94, 27);
            this.txtNecesarMeniu.TabIndex = 0;
            this.txtNecesarMeniu.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 19);
            this.label1.TabIndex = 17;
            this.label1.Text = "Necesar zilnic de kcal:";
            // 
            // dgvMeniu
            // 
            this.dgvMeniu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMeniu.Location = new System.Drawing.Point(3, 214);
            this.dgvMeniu.Name = "dgvMeniu";
            this.dgvMeniu.Size = new System.Drawing.Size(749, 313);
            this.dgvMeniu.TabIndex = 0;
            // 
            // tabGrafic
            // 
            this.tabGrafic.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabGrafic.Location = new System.Drawing.Point(4, 28);
            this.tabGrafic.Name = "tabGrafic";
            this.tabGrafic.Padding = new System.Windows.Forms.Padding(3);
            this.tabGrafic.Size = new System.Drawing.Size(754, 533);
            this.tabGrafic.TabIndex = 3;
            this.tabGrafic.Text = "Grafic Kcal";
            this.tabGrafic.UseVisualStyleBackColor = true;
            // 
            // Optiuni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(787, 589);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.Name = "Optiuni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Optiuni";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Optiuni_FormClosed);
            this.tabControl1.ResumeLayout(false);
            this.tabCalcKcal.ResumeLayout(false);
            this.tabCalcKcal.PerformLayout();
            this.tabComanda.ResumeLayout(false);
            this.tabComanda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComanda)).EndInit();
            this.tabMeniu.ResumeLayout(false);
            this.tabMeniu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeniu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCalcKcal;
        private System.Windows.Forms.TabPage tabComanda;
        private System.Windows.Forms.TabPage tabMeniu;
        private System.Windows.Forms.TabPage tabGrafic;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.TextBox txtNecesar;
        private System.Windows.Forms.TextBox txtInaltime;
        private System.Windows.Forms.TextBox txtGreutate;
        private System.Windows.Forms.TextBox txtVarsta;
        private System.Windows.Forms.Label lblGreutate;
        private System.Windows.Forms.Label lblNecesar;
        private System.Windows.Forms.Label lblInaltime;
        private System.Windows.Forms.Label lblVarsta;
        private System.Windows.Forms.DataGridView dgvComanda;
        private System.Windows.Forms.DataGridView dgvMeniu;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Button btnGenereaza;
        private System.Windows.Forms.TextBox txtBuget;
        private System.Windows.Forms.Label lblBuget;
        private System.Windows.Forms.TextBox txtNecesarMeniu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNecesarCom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtKcal;
        private System.Windows.Forms.Label lblKcal;
        private System.Windows.Forms.Button btnComanda;
    }
}