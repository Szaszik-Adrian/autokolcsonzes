namespace autokolcsonzés_gui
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtFilterUgyfel = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnFilterReset = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.txtUgyfel = new System.Windows.Forms.TextBox();
            this.txtRendszam = new System.Windows.Forms.TextBox();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.txtModell = new System.Windows.Forms.TextBox();
            this.numNapiDij = new System.Windows.Forms.NumericUpDown();
            this.dtpMettol = new System.Windows.Forms.DateTimePicker();
            this.dtpMeddig = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblAtlagIdo = new System.Windows.Forms.Label();
            this.lblOsszBevetel = new System.Windows.Forms.Label();
            this.lblDec2025 = new System.Windows.Forms.Label();
            this.lblLegnepszerubbMarka = new System.Windows.Forms.Label();
            this.lblKszam = new System.Windows.Forms.Label();
            this.mnuKszam = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLegdragabb = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLegnepszerubb = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStatisztikaFrissit = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNapiDij)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.dataGridView1.Location = new System.Drawing.Point(0, 24);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(185, 426);
            this.dataGridView1.TabIndex = 0;
            // 
            // txtFilterUgyfel
            // 
            this.txtFilterUgyfel.Location = new System.Drawing.Point(472, 60);
            this.txtFilterUgyfel.Name = "txtFilterUgyfel";
            this.txtFilterUgyfel.Size = new System.Drawing.Size(218, 20);
            this.txtFilterUgyfel.TabIndex = 1;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(401, 104);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(113, 30);
            this.btnFilter.TabIndex = 2;
            this.btnFilter.Text = "button_filter";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnFilterReset
            // 
            this.btnFilterReset.Location = new System.Drawing.Point(555, 104);
            this.btnFilterReset.Name = "btnFilterReset";
            this.btnFilterReset.Size = new System.Drawing.Size(113, 30);
            this.btnFilterReset.TabIndex = 2;
            this.btnFilterReset.Text = "button_filterres";
            this.btnFilterReset.UseVisualStyleBackColor = true;
            this.btnFilterReset.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKszam,
            this.mnuLegdragabb,
            this.mnuLegnepszerubb,
            this.mnuStatisztikaFrissit});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // txtUgyfel
            // 
            this.txtUgyfel.Location = new System.Drawing.Point(301, 200);
            this.txtUgyfel.Name = "txtUgyfel";
            this.txtUgyfel.Size = new System.Drawing.Size(121, 20);
            this.txtUgyfel.TabIndex = 4;
            // 
            // txtRendszam
            // 
            this.txtRendszam.Location = new System.Drawing.Point(301, 226);
            this.txtRendszam.Name = "txtRendszam";
            this.txtRendszam.Size = new System.Drawing.Size(121, 20);
            this.txtRendszam.TabIndex = 4;
            // 
            // txtMarka
            // 
            this.txtMarka.Location = new System.Drawing.Point(301, 252);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(121, 20);
            this.txtMarka.TabIndex = 4;
            this.txtMarka.TextChanged += new System.EventHandler(this.txtMarka_TextChanged);
            // 
            // txtModell
            // 
            this.txtModell.Location = new System.Drawing.Point(301, 278);
            this.txtModell.Name = "txtModell";
            this.txtModell.Size = new System.Drawing.Size(121, 20);
            this.txtModell.TabIndex = 4;
            this.txtModell.TextChanged += new System.EventHandler(this.txtMarka_TextChanged);
            // 
            // numNapiDij
            // 
            this.numNapiDij.Location = new System.Drawing.Point(289, 317);
            this.numNapiDij.Name = "numNapiDij";
            this.numNapiDij.Size = new System.Drawing.Size(154, 20);
            this.numNapiDij.TabIndex = 5;
            // 
            // dtpMettol
            // 
            this.dtpMettol.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMettol.Location = new System.Drawing.Point(289, 363);
            this.dtpMettol.Name = "dtpMettol";
            this.dtpMettol.Size = new System.Drawing.Size(153, 20);
            this.dtpMettol.TabIndex = 6;
            // 
            // dtpMeddig
            // 
            this.dtpMeddig.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMeddig.Location = new System.Drawing.Point(290, 389);
            this.dtpMeddig.Name = "dtpMeddig";
            this.dtpMeddig.Size = new System.Drawing.Size(153, 20);
            this.dtpMeddig.TabIndex = 6;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(555, 363);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(105, 39);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "button_add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblAtlagIdo
            // 
            this.lblAtlagIdo.AutoSize = true;
            this.lblAtlagIdo.Location = new System.Drawing.Point(447, 203);
            this.lblAtlagIdo.Name = "lblAtlagIdo";
            this.lblAtlagIdo.Size = new System.Drawing.Size(35, 13);
            this.lblAtlagIdo.TabIndex = 8;
            this.lblAtlagIdo.Text = "label1";
            // 
            // lblOsszBevetel
            // 
            this.lblOsszBevetel.AutoSize = true;
            this.lblOsszBevetel.Location = new System.Drawing.Point(447, 233);
            this.lblOsszBevetel.Name = "lblOsszBevetel";
            this.lblOsszBevetel.Size = new System.Drawing.Size(35, 13);
            this.lblOsszBevetel.TabIndex = 8;
            this.lblOsszBevetel.Text = "label1";
            // 
            // lblDec2025
            // 
            this.lblDec2025.AutoSize = true;
            this.lblDec2025.Location = new System.Drawing.Point(447, 259);
            this.lblDec2025.Name = "lblDec2025";
            this.lblDec2025.Size = new System.Drawing.Size(35, 13);
            this.lblDec2025.TabIndex = 8;
            this.lblDec2025.Text = "label1";
            // 
            // lblLegnepszerubbMarka
            // 
            this.lblLegnepszerubbMarka.AutoSize = true;
            this.lblLegnepszerubbMarka.Location = new System.Drawing.Point(456, 281);
            this.lblLegnepszerubbMarka.Name = "lblLegnepszerubbMarka";
            this.lblLegnepszerubbMarka.Size = new System.Drawing.Size(35, 13);
            this.lblLegnepszerubbMarka.TabIndex = 8;
            this.lblLegnepszerubbMarka.Text = "label1";
            // 
            // lblKszam
            // 
            this.lblKszam.AutoSize = true;
            this.lblKszam.Location = new System.Drawing.Point(479, 317);
            this.lblKszam.Name = "lblKszam";
            this.lblKszam.Size = new System.Drawing.Size(35, 13);
            this.lblKszam.TabIndex = 8;
            this.lblKszam.Text = "label1";
            // 
            // mnuKszam
            // 
            this.mnuKszam.Name = "mnuKszam";
            this.mnuKszam.Size = new System.Drawing.Size(126, 20);
            this.mnuKszam.Text = "Kölcsönzések Száma";
            this.mnuKszam.Click += new System.EventHandler(this.mnuKszam_Click);
            // 
            // mnuLegdragabb
            // 
            this.mnuLegdragabb.Name = "mnuLegdragabb";
            this.mnuLegdragabb.Size = new System.Drawing.Size(82, 20);
            this.mnuLegdragabb.Text = "Legdrágább";
            this.mnuLegdragabb.Click += new System.EventHandler(this.mnuLegdragabb_Click);
            // 
            // mnuLegnepszerubb
            // 
            this.mnuLegnepszerubb.Name = "mnuLegnepszerubb";
            this.mnuLegnepszerubb.Size = new System.Drawing.Size(99, 20);
            this.mnuLegnepszerubb.Text = "Legnépszerűbb";
            this.mnuLegnepszerubb.Click += new System.EventHandler(this.mnuLegnepszerubb_Click);
            // 
            // mnuStatisztikaFrissit
            // 
            this.mnuStatisztikaFrissit.Name = "mnuStatisztikaFrissit";
            this.mnuStatisztikaFrissit.Size = new System.Drawing.Size(113, 20);
            this.mnuStatisztikaFrissit.Text = "Statisztika frissités";
            this.mnuStatisztikaFrissit.Click += new System.EventHandler(this.mnuStatisztikaFrissit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblKszam);
            this.Controls.Add(this.lblLegnepszerubbMarka);
            this.Controls.Add(this.lblDec2025);
            this.Controls.Add(this.lblOsszBevetel);
            this.Controls.Add(this.lblAtlagIdo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dtpMeddig);
            this.Controls.Add(this.dtpMettol);
            this.Controls.Add(this.numNapiDij);
            this.Controls.Add(this.txtModell);
            this.Controls.Add(this.txtMarka);
            this.Controls.Add(this.txtRendszam);
            this.Controls.Add(this.txtUgyfel);
            this.Controls.Add(this.btnFilterReset);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.txtFilterUgyfel);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNapiDij)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtFilterUgyfel;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnFilterReset;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.TextBox txtUgyfel;
        private System.Windows.Forms.TextBox txtRendszam;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.TextBox txtModell;
        private System.Windows.Forms.ToolStripMenuItem mnuKszam;
        private System.Windows.Forms.ToolStripMenuItem mnuLegdragabb;
        private System.Windows.Forms.ToolStripMenuItem mnuLegnepszerubb;
        private System.Windows.Forms.ToolStripMenuItem mnuStatisztikaFrissit;
        private System.Windows.Forms.NumericUpDown numNapiDij;
        private System.Windows.Forms.DateTimePicker dtpMettol;
        private System.Windows.Forms.DateTimePicker dtpMeddig;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblAtlagIdo;
        private System.Windows.Forms.Label lblOsszBevetel;
        private System.Windows.Forms.Label lblDec2025;
        private System.Windows.Forms.Label lblLegnepszerubbMarka;
        private System.Windows.Forms.Label lblKszam;
    }
}

