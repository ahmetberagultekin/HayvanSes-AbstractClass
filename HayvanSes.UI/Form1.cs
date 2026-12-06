using System;
using System.Windows.Forms;
using HayvanSes.Lib;

namespace HayvanSes.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbTur.Items.Add("Köpek");
            cmbTur.Items.Add("Ördek");
            cmbTur.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Hayvan adı giriniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hayvan hayvan;
            if (cmbTur.SelectedItem.ToString() == "Köpek")
                hayvan = new Kopek(txtAd.Text.Trim());
            else
                hayvan = new Ordek(txtAd.Text.Trim());

            lstHayvanlar.Items.Add(hayvan);
            txtAd.Clear();
            txtAd.Focus();
        }

        private void btnSesCikar_Click(object sender, EventArgs e)
        {
            Hayvan secili = lstHayvanlar.SelectedItem as Hayvan;
            if (secili == null)
            {
                MessageBox.Show("Listeden bir hayvan seçiniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SesCal(secili);
        }

        private void btnHepsi_Click(object sender, EventArgs e)
        {
            foreach (object o in lstHayvanlar.Items)
            {
                Hayvan h = (Hayvan)o;
                SesCal(h);
            }
        }

       
        private void SesCal(Hayvan h)
        {
            lblSonuc.Text = h.SesCikar();
            lblSonuc.Refresh();
            try
            {
                Console.Beep(h.Frekans, 400);
            }
            catch (Exception)
            {
                
            }
        }
    }
}