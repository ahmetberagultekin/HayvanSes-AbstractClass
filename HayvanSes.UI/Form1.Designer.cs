namespace HayvanSes.UI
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

        private void InitializeComponent()
        {
            this.grpEkle = new System.Windows.Forms.GroupBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lstHayvanlar = new System.Windows.Forms.ListBox();
            this.btnSesCikar = new System.Windows.Forms.Button();
            this.btnHepsi = new System.Windows.Forms.Button();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.grpEkle.SuspendLayout();
            this.SuspendLayout();
           
            this.grpEkle.Controls.Add(this.lblTur);
            this.grpEkle.Controls.Add(this.cmbTur);
            this.grpEkle.Controls.Add(this.lblAd);
            this.grpEkle.Controls.Add(this.txtAd);
            this.grpEkle.Controls.Add(this.btnEkle);
            this.grpEkle.Location = new System.Drawing.Point(12, 12);
            this.grpEkle.Name = "grpEkle";
            this.grpEkle.Size = new System.Drawing.Size(480, 110);
            this.grpEkle.TabIndex = 0;
            this.grpEkle.TabStop = false;
            this.grpEkle.Text = "Hayvan Kaydet";
            
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(20, 33);
            this.lblTur.Name = "lblTur";
            this.lblTur.Text = "Hayvan Türü:";
             
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.Location = new System.Drawing.Point(110, 30);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(140, 24);
            this.cmbTur.TabIndex = 0;
          
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(20, 70);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Hayvan Adı:";
             
            this.txtAd.Location = new System.Drawing.Point(110, 67);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(140, 22);
            this.txtAd.TabIndex = 1;
            this.btnEkle.Location = new System.Drawing.Point(280, 40);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(180, 45);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Listeye Kaydet";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            
            this.lstHayvanlar.FormattingEnabled = true;
            this.lstHayvanlar.ItemHeight = 16;
            this.lstHayvanlar.Location = new System.Drawing.Point(12, 135);
            this.lstHayvanlar.Name = "lstHayvanlar";
            this.lstHayvanlar.Size = new System.Drawing.Size(480, 164);
            this.lstHayvanlar.TabIndex = 1;
            
            this.btnSesCikar.Location = new System.Drawing.Point(12, 310);
            this.btnSesCikar.Name = "btnSesCikar";
            this.btnSesCikar.Size = new System.Drawing.Size(235, 38);
            this.btnSesCikar.TabIndex = 2;
            this.btnSesCikar.Text = "Seçili Hayvanı Konuştur";
            this.btnSesCikar.UseVisualStyleBackColor = true;
            this.btnSesCikar.Click += new System.EventHandler(this.btnSesCikar_Click);
            
            this.btnHepsi.Location = new System.Drawing.Point(257, 310);
            this.btnHepsi.Name = "btnHepsi";
            this.btnHepsi.Size = new System.Drawing.Size(235, 38);
            this.btnHepsi.TabIndex = 3;
            this.btnHepsi.Text = "Tümünü Konuştur";
            this.btnHepsi.UseVisualStyleBackColor = true;
            this.btnHepsi.Click += new System.EventHandler(this.btnHepsi_Click);
           
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSonuc.Location = new System.Drawing.Point(12, 365);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Text = "Ses: -";
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 410);
            this.Controls.Add(this.grpEkle);
            this.Controls.Add(this.lstHayvanlar);
            this.Controls.Add(this.btnSesCikar);
            this.Controls.Add(this.btnHepsi);
            this.Controls.Add(this.lblSonuc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hayvan Sesleri - Abstract Class";
            this.grpEkle.ResumeLayout(false);
            this.grpEkle.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpEkle;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ListBox lstHayvanlar;
        private System.Windows.Forms.Button btnSesCikar;
        private System.Windows.Forms.Button btnHepsi;
        private System.Windows.Forms.Label lblSonuc;
    }
}