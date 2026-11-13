namespace SpeechApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpOkuma = new GroupBox();
            rtbOkunacak = new RichTextBox();
            btnOku = new Button();
            btnDuraklat = new Button();
            btnDurdur = new Button();
            btnTemizleOkuma = new Button();
            lblOkumaDurum = new Label();
            lblSes = new Label();
            cmbSes = new ComboBox();
            lblHiz = new Label();
            trbHiz = new TrackBar();
            grpDinleme = new GroupBox();
            rtbTaninan = new RichTextBox();
            btnDinle = new Button();
            btnDinlemeDurdur = new Button();
            btnTemizleDinleme = new Button();
            lblDinlemeDurum = new Label();
            grpOkuma.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbHiz).BeginInit();
            grpDinleme.SuspendLayout();
            SuspendLayout();
            //
            // grpOkuma
            //
            grpOkuma.Controls.Add(trbHiz);
            grpOkuma.Controls.Add(lblHiz);
            grpOkuma.Controls.Add(cmbSes);
            grpOkuma.Controls.Add(lblSes);
            grpOkuma.Controls.Add(lblOkumaDurum);
            grpOkuma.Controls.Add(btnTemizleOkuma);
            grpOkuma.Controls.Add(btnDurdur);
            grpOkuma.Controls.Add(btnDuraklat);
            grpOkuma.Controls.Add(btnOku);
            grpOkuma.Controls.Add(rtbOkunacak);
            grpOkuma.Location = new Point(12, 12);
            grpOkuma.Name = "grpOkuma";
            grpOkuma.Size = new Size(736, 292);
            grpOkuma.TabIndex = 0;
            grpOkuma.TabStop = false;
            grpOkuma.Text = "Metni Seslendir (Text-to-Speech)";
            //
            // rtbOkunacak
            //
            rtbOkunacak.Location = new Point(15, 30);
            rtbOkunacak.Name = "rtbOkunacak";
            rtbOkunacak.Size = new Size(705, 140);
            rtbOkunacak.TabIndex = 0;
            rtbOkunacak.Text = "";
            //
            // btnOku
            //
            btnOku.Location = new Point(15, 182);
            btnOku.Name = "btnOku";
            btnOku.Size = new Size(100, 32);
            btnOku.TabIndex = 1;
            btnOku.Text = "Başlat";
            btnOku.UseVisualStyleBackColor = true;
            btnOku.Click += btnOku_Click;
            //
            // btnDuraklat
            //
            btnDuraklat.Enabled = false;
            btnDuraklat.Location = new Point(121, 182);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(100, 32);
            btnDuraklat.TabIndex = 2;
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            btnDuraklat.Click += btnDuraklat_Click;
            //
            // btnDurdur
            //
            btnDurdur.Enabled = false;
            btnDurdur.Location = new Point(227, 182);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(100, 32);
            btnDurdur.TabIndex = 3;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            //
            // btnTemizleOkuma
            //
            btnTemizleOkuma.Location = new Point(333, 182);
            btnTemizleOkuma.Name = "btnTemizleOkuma";
            btnTemizleOkuma.Size = new Size(100, 32);
            btnTemizleOkuma.TabIndex = 4;
            btnTemizleOkuma.Text = "Temizle";
            btnTemizleOkuma.UseVisualStyleBackColor = true;
            btnTemizleOkuma.Click += btnTemizleOkuma_Click;
            //
            // lblOkumaDurum
            //
            lblOkumaDurum.AutoSize = true;
            lblOkumaDurum.Location = new Point(450, 188);
            lblOkumaDurum.Name = "lblOkumaDurum";
            lblOkumaDurum.Size = new Size(95, 20);
            lblOkumaDurum.TabIndex = 5;
            lblOkumaDurum.Text = "Durum: Hazır";
            //
            // lblSes
            //
            lblSes.AutoSize = true;
            lblSes.Location = new Point(15, 235);
            lblSes.Name = "lblSes";
            lblSes.Size = new Size(34, 20);
            lblSes.TabIndex = 6;
            lblSes.Text = "Ses:";
            //
            // cmbSes
            //
            cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSes.Location = new Point(58, 231);
            cmbSes.Name = "cmbSes";
            cmbSes.Size = new Size(300, 28);
            cmbSes.TabIndex = 7;
            cmbSes.SelectedIndexChanged += cmbSes_SelectedIndexChanged;
            //
            // lblHiz
            //
            lblHiz.AutoSize = true;
            lblHiz.Location = new Point(380, 235);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(50, 20);
            lblHiz.TabIndex = 8;
            lblHiz.Text = "Hız: 0";
            //
            // trbHiz
            //
            trbHiz.Location = new Point(450, 224);
            trbHiz.Minimum = -10;
            trbHiz.Name = "trbHiz";
            trbHiz.Size = new Size(270, 56);
            trbHiz.TabIndex = 9;
            trbHiz.ValueChanged += trbHiz_ValueChanged;
            //
            // grpDinleme
            //
            grpDinleme.Controls.Add(lblDinlemeDurum);
            grpDinleme.Controls.Add(btnTemizleDinleme);
            grpDinleme.Controls.Add(btnDinlemeDurdur);
            grpDinleme.Controls.Add(btnDinle);
            grpDinleme.Controls.Add(rtbTaninan);
            grpDinleme.Location = new Point(12, 316);
            grpDinleme.Name = "grpDinleme";
            grpDinleme.Size = new Size(736, 268);
            grpDinleme.TabIndex = 1;
            grpDinleme.TabStop = false;
            grpDinleme.Text = "Konuşmayı Metne Çevir (Speech-to-Text)";
            //
            // rtbTaninan
            //
            rtbTaninan.Location = new Point(15, 30);
            rtbTaninan.Name = "rtbTaninan";
            rtbTaninan.ReadOnly = true;
            rtbTaninan.Size = new Size(705, 170);
            rtbTaninan.TabIndex = 0;
            rtbTaninan.Text = "";
            //
            // btnDinle
            //
            btnDinle.Location = new Point(15, 214);
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(150, 32);
            btnDinle.TabIndex = 1;
            btnDinle.Text = "Dinlemeyi Başlat";
            btnDinle.UseVisualStyleBackColor = true;
            btnDinle.Click += btnDinle_Click;
            //
            // btnDinlemeDurdur
            //
            btnDinlemeDurdur.Enabled = false;
            btnDinlemeDurdur.Location = new Point(171, 214);
            btnDinlemeDurdur.Name = "btnDinlemeDurdur";
            btnDinlemeDurdur.Size = new Size(150, 32);
            btnDinlemeDurdur.TabIndex = 2;
            btnDinlemeDurdur.Text = "Dinlemeyi Durdur";
            btnDinlemeDurdur.UseVisualStyleBackColor = true;
            btnDinlemeDurdur.Click += btnDinlemeDurdur_Click;
            //
            // btnTemizleDinleme
            //
            btnTemizleDinleme.Location = new Point(327, 214);
            btnTemizleDinleme.Name = "btnTemizleDinleme";
            btnTemizleDinleme.Size = new Size(100, 32);
            btnTemizleDinleme.TabIndex = 3;
            btnTemizleDinleme.Text = "Temizle";
            btnTemizleDinleme.UseVisualStyleBackColor = true;
            btnTemizleDinleme.Click += btnTemizleDinleme_Click;
            //
            // lblDinlemeDurum
            //
            lblDinlemeDurum.AutoSize = true;
            lblDinlemeDurum.Location = new Point(445, 220);
            lblDinlemeDurum.Name = "lblDinlemeDurum";
            lblDinlemeDurum.Size = new Size(102, 20);
            lblDinlemeDurum.TabIndex = 4;
            lblDinlemeDurum.Text = "Durum: Kapalı";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 596);
            Controls.Add(grpDinleme);
            Controls.Add(grpOkuma);
            Name = "Form1";
            Text = "Ses ve Metin Dönüştürücü";
            FormClosing += Form1_FormClosing;
            grpOkuma.ResumeLayout(false);
            grpOkuma.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbHiz).EndInit();
            grpDinleme.ResumeLayout(false);
            grpDinleme.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpOkuma;
        private RichTextBox rtbOkunacak;
        private Button btnOku;
        private Button btnDuraklat;
        private Button btnDurdur;
        private Button btnTemizleOkuma;
        private Label lblOkumaDurum;
        private Label lblSes;
        private ComboBox cmbSes;
        private Label lblHiz;
        private TrackBar trbHiz;
        private GroupBox grpDinleme;
        private RichTextBox rtbTaninan;
        private Button btnDinle;
        private Button btnDinlemeDurdur;
        private Button btnTemizleDinleme;
        private Label lblDinlemeDurum;
    }
}
