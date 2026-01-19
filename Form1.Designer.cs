namespace MagyarorszagNevezetessegeiForm
{
    partial class Form1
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
            this.helyszinek_lb = new System.Windows.Forms.ListBox();
            this.kep_pcb = new System.Windows.Forms.PictureBox();
            this.leiras_lb = new System.Windows.Forms.ListBox();
            this.lable1 = new System.Windows.Forms.Label();
            this.lable2 = new System.Windows.Forms.Label();
            this.lable3 = new System.Windows.Forms.Label();
            this.kereses_lb = new System.Windows.Forms.Label();
            this.szuro_lb = new System.Windows.Forms.Label();
            this.kereses_tb = new System.Windows.Forms.TextBox();
            this.szuro_cmb = new System.Windows.Forms.ComboBox();
            this.turizmustipus_lb = new System.Windows.Forms.Label();
            this.helyszin_lbl = new System.Windows.Forms.Label();
            this.nev_lbl = new System.Windows.Forms.Label();
            this.nevek_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.kep_pcb)).BeginInit();
            this.SuspendLayout();
            // 
            // helyszinek_lb
            // 
            this.helyszinek_lb.FormattingEnabled = true;
            this.helyszinek_lb.Location = new System.Drawing.Point(12, 60);
            this.helyszinek_lb.Name = "helyszinek_lb";
            this.helyszinek_lb.Size = new System.Drawing.Size(146, 277);
            this.helyszinek_lb.TabIndex = 0;
            this.helyszinek_lb.SelectedIndexChanged += new System.EventHandler(this.helyszinek_lb_SelectedIndexChanged);
            // 
            // kep_pcb
            // 
            this.kep_pcb.Location = new System.Drawing.Point(459, 136);
            this.kep_pcb.Name = "kep_pcb";
            this.kep_pcb.Size = new System.Drawing.Size(329, 302);
            this.kep_pcb.TabIndex = 1;
            this.kep_pcb.TabStop = false;
            // 
            // leiras_lb
            // 
            this.leiras_lb.FormattingEnabled = true;
            this.leiras_lb.Location = new System.Drawing.Point(12, 343);
            this.leiras_lb.Name = "leiras_lb";
            this.leiras_lb.Size = new System.Drawing.Size(441, 95);
            this.leiras_lb.TabIndex = 2;
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.Location = new System.Drawing.Point(164, 86);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(33, 13);
            this.lable1.TabIndex = 3;
            this.lable1.Text = "Név: ";
            // 
            // lable2
            // 
            this.lable2.AutoSize = true;
            this.lable2.Location = new System.Drawing.Point(164, 133);
            this.lable2.Name = "lable2";
            this.lable2.Size = new System.Drawing.Size(54, 13);
            this.lable2.TabIndex = 4;
            this.lable2.Text = "Helyszín: ";
            // 
            // lable3
            // 
            this.lable3.AutoSize = true;
            this.lable3.Location = new System.Drawing.Point(164, 180);
            this.lable3.Name = "lable3";
            this.lable3.Size = new System.Drawing.Size(86, 13);
            this.lable3.TabIndex = 5;
            this.lable3.Text = "Turizmus tipusa: ";
            // 
            // kereses_lb
            // 
            this.kereses_lb.AutoSize = true;
            this.kereses_lb.Location = new System.Drawing.Point(164, 221);
            this.kereses_lb.Name = "kereses_lb";
            this.kereses_lb.Size = new System.Drawing.Size(51, 13);
            this.kereses_lb.TabIndex = 6;
            this.kereses_lb.Text = "Keresés: ";
            // 
            // szuro_lb
            // 
            this.szuro_lb.AutoSize = true;
            this.szuro_lb.Location = new System.Drawing.Point(164, 264);
            this.szuro_lb.Name = "szuro_lb";
            this.szuro_lb.Size = new System.Drawing.Size(40, 13);
            this.szuro_lb.TabIndex = 7;
            this.szuro_lb.Text = "Szűrő: ";
            // 
            // kereses_tb
            // 
            this.kereses_tb.Location = new System.Drawing.Point(221, 214);
            this.kereses_tb.Name = "kereses_tb";
            this.kereses_tb.Size = new System.Drawing.Size(100, 20);
            this.kereses_tb.TabIndex = 8;
            this.kereses_tb.TextChanged += new System.EventHandler(this.kereses_tb_TextChanged);
            // 
            // szuro_cmb
            // 
            this.szuro_cmb.FormattingEnabled = true;
            this.szuro_cmb.Items.AddRange(new object[] {
            "Név",
            "Helyszín",
            "Turizmus Tipusa"});
            this.szuro_cmb.Location = new System.Drawing.Point(210, 261);
            this.szuro_cmb.Name = "szuro_cmb";
            this.szuro_cmb.Size = new System.Drawing.Size(121, 21);
            this.szuro_cmb.TabIndex = 9;
            this.szuro_cmb.SelectedIndexChanged += new System.EventHandler(this.szuro_cmb_SelectedIndexChanged);
            // 
            // turizmustipus_lb
            // 
            this.turizmustipus_lb.AutoSize = true;
            this.turizmustipus_lb.Location = new System.Drawing.Point(256, 180);
            this.turizmustipus_lb.Name = "turizmustipus_lb";
            this.turizmustipus_lb.Size = new System.Drawing.Size(0, 13);
            this.turizmustipus_lb.TabIndex = 10;
            // 
            // helyszin_lbl
            // 
            this.helyszin_lbl.AutoSize = true;
            this.helyszin_lbl.Location = new System.Drawing.Point(256, 136);
            this.helyszin_lbl.Name = "helyszin_lbl";
            this.helyszin_lbl.Size = new System.Drawing.Size(0, 13);
            this.helyszin_lbl.TabIndex = 11;
            // 
            // nev_lbl
            // 
            this.nev_lbl.AutoSize = true;
            this.nev_lbl.Location = new System.Drawing.Point(256, 86);
            this.nev_lbl.Name = "nev_lbl";
            this.nev_lbl.Size = new System.Drawing.Size(0, 13);
            this.nev_lbl.TabIndex = 12;
            // 
            // nevek_lbl
            // 
            this.nevek_lbl.AutoSize = true;
            this.nevek_lbl.Location = new System.Drawing.Point(256, 86);
            this.nevek_lbl.Name = "nevek_lbl";
            this.nevek_lbl.Size = new System.Drawing.Size(33, 13);
            this.nevek_lbl.TabIndex = 13;
            this.nevek_lbl.Text = "Név: ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.nevek_lbl);
            this.Controls.Add(this.nev_lbl);
            this.Controls.Add(this.helyszin_lbl);
            this.Controls.Add(this.turizmustipus_lb);
            this.Controls.Add(this.szuro_cmb);
            this.Controls.Add(this.kereses_tb);
            this.Controls.Add(this.szuro_lb);
            this.Controls.Add(this.kereses_lb);
            this.Controls.Add(this.lable3);
            this.Controls.Add(this.lable2);
            this.Controls.Add(this.lable1);
            this.Controls.Add(this.leiras_lb);
            this.Controls.Add(this.kep_pcb);
            this.Controls.Add(this.helyszinek_lb);
            this.Name = "Form1";
            this.Text = "Magyarország Nevezetességei";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kep_pcb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox helyszinek_lb;
        private System.Windows.Forms.PictureBox kep_pcb;
        private System.Windows.Forms.ListBox leiras_lb;
        private System.Windows.Forms.Label lable1;
        private System.Windows.Forms.Label lable2;
        private System.Windows.Forms.Label lable3;
        private System.Windows.Forms.Label kereses_lb;
        private System.Windows.Forms.Label szuro_lb;
        private System.Windows.Forms.TextBox kereses_tb;
        private System.Windows.Forms.ComboBox szuro_cmb;
        private System.Windows.Forms.Label turizmustipus_lb;
        private System.Windows.Forms.Label helyszin_lbl;
        private System.Windows.Forms.Label nev_lbl;
        private System.Windows.Forms.Label nevek_lbl;
    }
}

