using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FileOrganizer
{
    public partial class Form1 : Form
    {
        private string seciliKaynakKlasor = "";
        private List<DosyaOnizleme> onizlemeListesi = new List<DosyaOnizleme>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataGridViewiHazirla();
            ButonlariGuncelle();
            lblOzet.Text = "Hazir - klasor secilmedi";
            LogYaz("Uygulama hazir.");
        }

        private void btnKlasorSec_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog klasorDialog = new FolderBrowserDialog())
            {
                klasorDialog.Description = "Kaynak klasoru sec";

                if (klasorDialog.ShowDialog() == DialogResult.OK)
                {
                    seciliKaynakKlasor = klasorDialog.SelectedPath;
                    txtKaynakKlasor.Text = seciliKaynakKlasor;
                    LogYaz("Kaynak klasor secildi: " + seciliKaynakKlasor);
                    lblOzet.Text = "Klasor secildi, tarama bekleniyor";
                    ButonlariGuncelle();
                }
            }
        }

        private void btnTara_Click(object sender, EventArgs e)
        {
            KlasoruTara();
        }

        private void btnOnizlemeyiTemizle_Click(object sender, EventArgs e)
        {
            onizlemeListesi.Clear();
            OnizlemeyiGuncelle();
            lblOzet.Text = "Onizleme temizlendi";
            LogYaz("Onizleme temizlendi.");
        }

        private void btnSecilenleriAtla_Click(object sender, EventArgs e)
        {
            foreach (DosyaOnizleme item in onizlemeListesi.Where(x => x.Sec).ToList())
            {
                item.Sec = false;
                item.Durum = "Atlandi";
            }

            OnizlemeyiGuncelle();
            LogYaz("Secili dosyalar atlandi.");
        }

        private void btnDosyalariTasi_Click(object sender, EventArgs e)
        {
            if (onizlemeListesi.Count == 0)
            {
                MessageBox.Show("Once tarama yap.");
                return;
            }

            DosyalariTasi();
        }

        private void DataGridViewiHazirla()
        {
            dgvOnizleme.AutoGenerateColumns = false;
            dgvOnizleme.Columns.Clear();

            dgvOnizleme.EnableHeadersVisualStyles = false;
            dgvOnizleme.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(47, 49, 54);
            dgvOnizleme.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvOnizleme.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(47, 49, 54);
            dgvOnizleme.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvOnizleme.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(88, 101, 242);
            dgvOnizleme.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            DataGridViewCheckBoxColumn colSec = new DataGridViewCheckBoxColumn();
            colSec.Name = "colSec";
            colSec.HeaderText = "Sec";
            colSec.DataPropertyName = "Sec";

            DataGridViewTextBoxColumn colDosyaAdi = new DataGridViewTextBoxColumn();
            colDosyaAdi.Name = "colDosyaAdi";
            colDosyaAdi.HeaderText = "Dosya Adi";
            colDosyaAdi.DataPropertyName = "DosyaAdi";

            DataGridViewTextBoxColumn colUzanti = new DataGridViewTextBoxColumn();
            colUzanti.Name = "colUzanti";
            colUzanti.HeaderText = "Uzanti";
            colUzanti.DataPropertyName = "Uzanti";

            DataGridViewTextBoxColumn colMevcutKonum = new DataGridViewTextBoxColumn();
            colMevcutKonum.Name = "colMevcutKonum";
            colMevcutKonum.HeaderText = "Mevcut Konum";
            colMevcutKonum.DataPropertyName = "MevcutKonum";

            DataGridViewTextBoxColumn colHedefKlasor = new DataGridViewTextBoxColumn();
            colHedefKlasor.Name = "colHedefKlasor";
            colHedefKlasor.HeaderText = "Hedef Klasor";
            colHedefKlasor.DataPropertyName = "HedefKlasor";

            DataGridViewTextBoxColumn colDurum = new DataGridViewTextBoxColumn();
            colDurum.Name = "colDurum";
            colDurum.HeaderText = "Durum";
            colDurum.DataPropertyName = "Durum";

            colSec.FillWeight = 15;
            colDosyaAdi.FillWeight = 25;
            colUzanti.FillWeight = 15;
            colMevcutKonum.FillWeight = 45;
            colHedefKlasor.FillWeight = 45;
            colDurum.FillWeight = 20;


            dgvOnizleme.Columns.Add(colSec);
            dgvOnizleme.Columns.Add(colDosyaAdi);
            dgvOnizleme.Columns.Add(colUzanti);
            dgvOnizleme.Columns.Add(colMevcutKonum);
            dgvOnizleme.Columns.Add(colHedefKlasor);
            dgvOnizleme.Columns.Add(colDurum);
        }

        private void LogYaz(string mesaj)
        {
            string zaman = DateTime.Now.ToString("HH:mm:ss");
            lstLog.Items.Add($"[{zaman}] {mesaj}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void ButonlariGuncelle()
        {
            bool klasorSecili = !string.IsNullOrWhiteSpace(seciliKaynakKlasor);
            bool listeVar = onizlemeListesi.Count > 0;

            btnTara.Enabled = klasorSecili;
            btnOnizlemeyiTemizle.Enabled = listeVar;
            btnSecilenleriAtla.Enabled = listeVar;
            btnDosyalariTasi.Enabled = listeVar;
        }

        private void OnizlemeyiGuncelle()
        {
            dgvOnizleme.DataSource = null;
            dgvOnizleme.DataSource = onizlemeListesi;
            lblOzet.Text = $"{onizlemeListesi.Count} dosya listelendi";
            ButonlariGuncelle();
        }

        private string KategoriBelirle(string uzanti)
        {
            string ext = uzanti.ToLower();

            if (new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" }.Contains(ext))
                return "Images";

            if (new[] { ".pdf", ".doc", ".docx", ".txt", ".xlsx", ".pptx" }.Contains(ext))
                return "Documents";

            if (new[] { ".mp4", ".mkv", ".avi", ".mov" }.Contains(ext))
                return "Videos";

            if (new[] { ".mp3", ".wav", ".aac" }.Contains(ext))
                return "Audio";

            if (new[] { ".zip", ".rar", ".7z" }.Contains(ext))
                return "Archives";

            return "Others";
        }

        private string HedefKlasorUret(string dosyaYolu)
        {
            FileInfo fileInfo = new FileInfo(dosyaYolu);
            string kategori = KategoriBelirle(fileInfo.Extension);

            string hedefKlasor = Path.Combine(seciliKaynakKlasor, kategori);

            if (chkTarihKlasoru.Checked)
            {
                string tarihKlasoru = fileInfo.LastWriteTime.ToString("yyyy-MM");
                hedefKlasor = Path.Combine(hedefKlasor, tarihKlasoru);
            }

            return hedefKlasor;
        }

        private void KlasoruTara()
        {
            if (string.IsNullOrWhiteSpace(seciliKaynakKlasor) || !Directory.Exists(seciliKaynakKlasor))
            {
                MessageBox.Show("Gecerli bir kaynak klasor sec.");
                return;
            }

            onizlemeListesi.Clear();

            SearchOption searchOption = chkAltKlasorleriTara.Checked
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

            string[] dosyalar = Directory.GetFiles(seciliKaynakKlasor, "*.*", searchOption);

            foreach (string dosya in dosyalar)
            {
                FileInfo fileInfo = new FileInfo(dosya);
                string hedefKlasor = HedefKlasorUret(dosya);

                string durum = hedefKlasor == fileInfo.DirectoryName
                    ? "Zaten hedef klasorde"
                    : "Hazir";

                DosyaOnizleme onizleme = new DosyaOnizleme()
                {
                    Sec = hedefKlasor != fileInfo.DirectoryName,
                    DosyaAdi = fileInfo.Name,
                    Uzanti = fileInfo.Extension,
                    MevcutKonum = fileInfo.DirectoryName ?? "",
                    HedefKlasor = hedefKlasor,
                    Durum = durum
                };

                onizlemeListesi.Add(onizleme);
            }

            OnizlemeyiGuncelle();
            int hazirSayisi = onizlemeListesi.Count(x => x.Durum == "Hazir");
            int hedefteOlan = onizlemeListesi.Count(x => x.Durum == "Zaten hedef klasorde");

            lblOzet.Text = $"Toplam: {onizlemeListesi.Count} | Hazir: {hazirSayisi} | Zaten hedefte: {hedefteOlan}";
            LogYaz($"{onizlemeListesi.Count} dosya tarandi. Hazir: {hazirSayisi}, Hedefte olan: {hedefteOlan}");

        }

        private string BenzersizDosyaYoluUret(string hedefKlasor, string dosyaAdi)
        {
            string dosyaAdiSaf = Path.GetFileNameWithoutExtension(dosyaAdi);
            string uzanti = Path.GetExtension(dosyaAdi);

            string tamYol = Path.Combine(hedefKlasor, dosyaAdi);
            int sayac = 1;

            while (File.Exists(tamYol))
            {
                string yeniDosyaAdi = $"{dosyaAdiSaf}_{sayac}{uzanti}";
                tamYol = Path.Combine(hedefKlasor, yeniDosyaAdi);
                sayac++;
            }

            return tamYol;
        }

        private void DosyalariTasi()
        {
            int tasinan = 0;
            int atlanan = 0;
            int hatali = 0;

            foreach (DosyaOnizleme item in onizlemeListesi)
            {
                if (!item.Sec)
                {
                    atlanan++;
                    continue;
                }

                try
                {
                    string kaynakDosya = Path.Combine(item.MevcutKonum, item.DosyaAdi);

                    if (!File.Exists(kaynakDosya))
                    {
                        item.Durum = "Dosya bulunamadi";
                        hatali++;
                        LogYaz("Bulunamadi: " + kaynakDosya);
                        continue;
                    }

                    if (!Directory.Exists(item.HedefKlasor))
                    {
                        Directory.CreateDirectory(item.HedefKlasor);
                    }

                    string hedefDosya = BenzersizDosyaYoluUret(item.HedefKlasor, item.DosyaAdi);

                    File.Move(kaynakDosya, hedefDosya);

                    item.Durum = "Tasindi";
                    item.MevcutKonum = Path.GetDirectoryName(hedefDosya) ?? "";
                    tasinan++;
                    LogYaz("Tasindi: " + item.DosyaAdi);
                }
                catch (Exception ex)
                {
                    item.Durum = "Hata";
                    hatali++;
                    LogYaz("Hata: " + item.DosyaAdi + " - " + ex.Message);
                }
            }

            OnizlemeyiGuncelle();
            lblOzet.Text = $"Tasinan: {tasinan} | Atlanan: {atlanan} | Hatali: {hatali}";
            LogYaz($"Islem tamamlandi. Tasinan: {tasinan}, Atlanan: {atlanan}, Hatali: {hatali}");
        }
    }

    public class DosyaOnizleme
    {
        public bool Sec { get; set; }
        public string DosyaAdi { get; set; }
        public string Uzanti { get; set; }
        public string MevcutKonum { get; set; }
        public string HedefKlasor { get; set; }
        public string Durum { get; set; }

        public DosyaOnizleme()
        {
            Sec = true;
            DosyaAdi = "";
            Uzanti = "";
            MevcutKonum = "";
            HedefKlasor = "";
            Durum = "";
        }
    }
}
