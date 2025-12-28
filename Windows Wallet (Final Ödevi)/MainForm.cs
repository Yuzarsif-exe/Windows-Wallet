using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Windows_Wallet__Final_Ödevi_
{
    
    public partial class MainForm : Form
    {
        string _aktifKullanici;

        // Constructor (Kullanıcı adını parametre olarak alıyor)
        public MainForm(string kullaniciAdi)
        {
            InitializeComponent();
            _aktifKullanici = kullaniciAdi;
            lblKullanici.Text = "👤 " + _aktifKullanici; // Sol üstteki label

            KurulumYap();
            PageYukle(new DashboardPage());

        }
        
        private void KurulumYap()
        {

            // Kullanıcı adına tıklayınca açılacak menüyü bağlıyoruz
            lblKullanici.Cursor = Cursors.Hand;
            lblKullanici.Click += LblKullanici_Click;

            // --- ESKİ HATALI KISIM (SİL) ---
            // contextMenuStrip1.Items["Kullanıcı Değiştir"].Click += ... 

            // --- YENİ DOĞRU KISIM (EKLE) ---
            // Artık doğrudan ismini kullanıyoruz, hata şansı kalmıyor:
            menuKullaniciDegistir.Click += (s, e) => Application.Restart();
            menuCikis.Click += (s, e) => Application.Exit();

            // Dövizleri yükle
            DovizKartlariOlustur();
        }

        // ---> YENİ EKLENEN 2: Sayfa Değiştirme Fonksiyonu
        // Bu fonksiyon "Eski sayfayı sil, yeni sayfayı panele yapıştır" işini yapar.
        public void PageYukle(UserControl page)
        {
            pnlContainer.Controls.Clear();       // Sağdaki panelin içini temizle
            page.Dock = DockStyle.Fill;       // Yeni sayfayı tam ekran yap
            pnlContainer.Controls.Add(page);     // Panele ekle
        }

        // ---> YENİ EKLENEN 3: Sol Menü Buton Tıklamaları
        private void AnaSayfa_Click(object sender, EventArgs e)
        {
            PageYukle(new DashboardPage()); // Ana Sayfa'yı çağır
        }

        private void Islemler_Click(object sender, EventArgs e)
        {
            PageYukle(new TransactionsPage()); // İşlemler'i çağır
        }

        private void LblKullanici_Click(object sender, EventArgs e)
        {
            // Label'ın olduğu yerde menüyü aç
            contextMenuStrip1.Show(lblKullanici, new Point(0, lblKullanici.Height));
        }

        private void DovizKartlariOlustur()
        {
            // Burası normalde "Döviz Ayarları"ndan seçilenleri getirecek.
            // Şimdilik manuel ekliyoruz.
            string[] kurlar = { "USD: 34.20 ₺", "EUR: 36.50 ₺", "Gram Altın: 2900 ₺", "BTC: $98.000" };

            foreach (var kur in kurlar)
            {
                Button btnKur = new Button();
                btnKur.Text = kur;
                btnKur.Size = new Size(120, 60);
                btnKur.BackColor = Color.White;
                btnKur.FlatStyle = FlatStyle.Flat;
                btnKur.FlatAppearance.BorderSize = 0;
                // Bu butonları alttaki FlowLayoutPanel'e ekliyoruz (Adı flowDoviz olsun)
                // flowDoviz.Controls.Add(btnKur); 
            }
        }
        // Hızlı İşlem Butonları
        private void btnHizliGelir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gelir Ekleme Formu Açılacak");
            // Buraya GelirEkleForm formunu ShowDialog() ile açacaksın.
        }

        
    }
}

