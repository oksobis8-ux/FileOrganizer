namespace FileOrganizer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            txtKaynakKlasor = new TextBox();
            btnKlasorSec = new Button();
            chkTarihKlasoru = new CheckBox();
            chkAltKlasorleriTara = new CheckBox();
            btnTara = new Button();
            btnOnizlemeyiTemizle = new Button();
            btnSecilenleriAtla = new Button();
            btnDosyalariTasi = new Button();
            dgvOnizleme = new DataGridView();
            lblOzet = new Label();
            lstLog = new ListBox();
            ((System.ComponentModel.ISupportInitialize)dgvOnizleme).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(8, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(165, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "File Organizer";
            // 
            // txtKaynakKlasor
            // 
            txtKaynakKlasor.BackColor = Color.FromArgb(47, 49, 54);
            txtKaynakKlasor.BorderStyle = BorderStyle.FixedSingle;
            txtKaynakKlasor.ForeColor = SystemColors.ButtonFace;
            txtKaynakKlasor.Location = new Point(40, 80);
            txtKaynakKlasor.Name = "txtKaynakKlasor";
            txtKaynakKlasor.ReadOnly = true;
            txtKaynakKlasor.Size = new Size(100, 23);
            txtKaynakKlasor.TabIndex = 1;
            // 
            // btnKlasorSec
            // 
            btnKlasorSec.BackColor = Color.FromArgb(88, 101, 242);
            btnKlasorSec.FlatAppearance.BorderSize = 0;
            btnKlasorSec.FlatStyle = FlatStyle.Flat;
            btnKlasorSec.ForeColor = Color.White;
            btnKlasorSec.Location = new Point(200, 80);
            btnKlasorSec.Name = "btnKlasorSec";
            btnKlasorSec.Size = new Size(112, 23);
            btnKlasorSec.TabIndex = 2;
            btnKlasorSec.Text = "Kaynak Klasör Seç";
            btnKlasorSec.UseVisualStyleBackColor = false;
            btnKlasorSec.Click += btnKlasorSec_Click;
            // 
            // chkTarihKlasoru
            // 
            chkTarihKlasoru.AutoSize = true;
            chkTarihKlasoru.Location = new Point(0, 136);
            chkTarihKlasoru.Name = "chkTarihKlasoru";
            chkTarihKlasoru.Size = new Size(181, 19);
            chkTarihKlasoru.TabIndex = 3;
            chkTarihKlasoru.Text = "Tarihe Göre Alt Klasör Oluştur";
            chkTarihKlasoru.UseVisualStyleBackColor = true;
            // 
            // chkAltKlasorleriTara
            // 
            chkAltKlasorleriTara.AutoSize = true;
            chkAltKlasorleriTara.Location = new Point(200, 136);
            chkAltKlasorleriTara.Name = "chkAltKlasorleriTara";
            chkAltKlasorleriTara.Size = new Size(117, 19);
            chkAltKlasorleriTara.TabIndex = 4;
            chkAltKlasorleriTara.Text = "Alt Klasorleri Tara";
            chkAltKlasorleriTara.UseVisualStyleBackColor = true;
            // 
            // btnTara
            // 
            btnTara.BackColor = Color.FromArgb(87, 242, 135);
            btnTara.FlatStyle = FlatStyle.Flat;
            btnTara.ForeColor = Color.Black;
            btnTara.Location = new Point(8, 200);
            btnTara.Name = "btnTara";
            btnTara.Size = new Size(64, 23);
            btnTara.TabIndex = 5;
            btnTara.Text = "Tara";
            btnTara.UseVisualStyleBackColor = false;
            btnTara.Click += btnTara_Click;
            // 
            // btnOnizlemeyiTemizle
            // 
            btnOnizlemeyiTemizle.BackColor = Color.FromArgb(120, 120, 120);
            btnOnizlemeyiTemizle.FlatStyle = FlatStyle.Flat;
            btnOnizlemeyiTemizle.ForeColor = Color.White;
            btnOnizlemeyiTemizle.Location = new Point(80, 200);
            btnOnizlemeyiTemizle.Name = "btnOnizlemeyiTemizle";
            btnOnizlemeyiTemizle.Size = new Size(120, 23);
            btnOnizlemeyiTemizle.TabIndex = 6;
            btnOnizlemeyiTemizle.Text = "Önizlemeyi Temizle";
            btnOnizlemeyiTemizle.UseVisualStyleBackColor = false;
            btnOnizlemeyiTemizle.Click += btnOnizlemeyiTemizle_Click;
            // 
            // btnSecilenleriAtla
            // 
            btnSecilenleriAtla.BackColor = Color.FromArgb(255, 193, 7);
            btnSecilenleriAtla.FlatStyle = FlatStyle.Flat;
            btnSecilenleriAtla.ForeColor = Color.Black;
            btnSecilenleriAtla.Location = new Point(208, 200);
            btnSecilenleriAtla.Name = "btnSecilenleriAtla";
            btnSecilenleriAtla.Size = new Size(120, 23);
            btnSecilenleriAtla.TabIndex = 7;
            btnSecilenleriAtla.Text = "Seçilenleri Atla";
            btnSecilenleriAtla.UseVisualStyleBackColor = false;
            btnSecilenleriAtla.Click += btnSecilenleriAtla_Click;
            // 
            // btnDosyalariTasi
            // 
            btnDosyalariTasi.BackColor = Color.FromArgb(237, 66, 69);
            btnDosyalariTasi.FlatStyle = FlatStyle.Flat;
            btnDosyalariTasi.ForeColor = Color.White;
            btnDosyalariTasi.Location = new Point(336, 200);
            btnDosyalariTasi.Name = "btnDosyalariTasi";
            btnDosyalariTasi.Size = new Size(120, 23);
            btnDosyalariTasi.TabIndex = 8;
            btnDosyalariTasi.Text = "Dosyaları Taşı";
            btnDosyalariTasi.UseVisualStyleBackColor = false;
            btnDosyalariTasi.Click += btnDosyalariTasi_Click;
            // 
            // dgvOnizleme
            // 
            dgvOnizleme.AllowUserToAddRows = false;
            dgvOnizleme.AllowUserToDeleteRows = false;
            dgvOnizleme.AllowUserToOrderColumns = true;
            dgvOnizleme.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOnizleme.BackgroundColor = Color.FromArgb(47, 49, 54);
            dgvOnizleme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOnizleme.GridColor = Color.FromArgb(70, 70, 70);
            dgvOnizleme.Location = new Point(8, 240);
            dgvOnizleme.MultiSelect = false;
            dgvOnizleme.Name = "dgvOnizleme";
            dgvOnizleme.RowHeadersVisible = false;
            dgvOnizleme.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOnizleme.Size = new Size(448, 150);
            dgvOnizleme.TabIndex = 9;
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.ForeColor = Color.FromArgb(185, 187, 190);
            lblOzet.Location = new Point(16, 400);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(34, 15);
            lblOzet.TabIndex = 10;
            lblOzet.Text = "Hazır";
            // 
            // lstLog
            // 
            lstLog.BackColor = Color.FromArgb(47, 49, 54);
            lstLog.BorderStyle = BorderStyle.FixedSingle;
            lstLog.ForeColor = SystemColors.ButtonFace;
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(8, 432);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(120, 92);
            lstLog.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(35, 39, 42);
            ClientSize = new Size(834, 711);
            Controls.Add(lstLog);
            Controls.Add(lblOzet);
            Controls.Add(dgvOnizleme);
            Controls.Add(btnDosyalariTasi);
            Controls.Add(btnSecilenleriAtla);
            Controls.Add(btnOnizlemeyiTemizle);
            Controls.Add(btnTara);
            Controls.Add(chkAltKlasorleriTara);
            Controls.Add(chkTarihKlasoru);
            Controls.Add(btnKlasorSec);
            Controls.Add(txtKaynakKlasor);
            Controls.Add(lblBaslik);
            ForeColor = SystemColors.ButtonFace;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File Organizer";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOnizleme).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private TextBox txtKaynakKlasor;
        private Button btnKlasorSec;
        private CheckBox chkTarihKlasoru;
        private CheckBox chkAltKlasorleriTara;
        private Button btnTara;
        private Button btnOnizlemeyiTemizle;
        private Button btnSecilenleriAtla;
        private Button btnDosyalariTasi;
        private DataGridView dgvOnizleme;
        private Label lblOzet;
        private ListBox lstLog;
    }
}
