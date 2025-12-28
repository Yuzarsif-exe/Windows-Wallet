using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Windows_Wallet__Final_Ödevi_ // Burası senin projenin namespace'i ile aynı kalmalı
{
    public partial class MainForm : Form
    {
        string _aktifKullanici;

        // Constructor (Kullanıcı adını parametre olarak alıyor)
        public MainForm(string kullaniciAdi)
        {
            InitializeComponent();
            _aktifKullanici = kullaniciAdi;

            // --- GEÇİCİ OLARAK KAPATILDI (TASARIM GÜNCELLENENE KADAR) ---
            // lblKullanici henüz senin formunda olmadığı için burası programı patlatıyor.
            // Tasarımı arkadaşından çekince bu yorumu kaldır.
            // lblKullanici.Text = "👤 " + _aktifKullanici; 

            KurulumYap();
        }

        private void KurulumYap()
        {
            // --- GEÇİCİ OLARAK KAPATILDI ---
            // Bu nesneler henüz formunda yok. Kodun çalışması için susturuyoruz.
            /*
            lblKullanici.Cursor = Cursors.Hand;
            lblKullanici.Click += LblKullanici_Click;
            
            menuKullaniciDegistir.Click += (s, e) => Application.Restart();
            menuCikis.Click += (s, e) => Application.Exit();
            */

            // Dövizleri yükle
            DovizKartlariOlustur();
        }

        private void LblKullanici_Click(object sender, EventArgs e)
        {
            // Label'ın olduğu yerde menüyü aç
            // contextMenuStrip1.Show(lblKullanici, new Point(0, lblKullanici.Height));
        }

        private void DovizKartlariOlustur()
        {
            string[] kurlar = { "USD: 34.20 ₺", "EUR: 36.50 ₺", "Gram Altın: 2900 ₺", "BTC: $98.000" };

            // FlowLayoutPanel olmadığı için burası hata vermesin diye yorumda kalsın
            /*
            foreach (var kur in kurlar)
            {
                Button btnKur = new Button();
                btnKur.Text = kur;
                btnKur.Size = new Size(120, 60);
                btnKur.BackColor = Color.White;
                btnKur.FlatStyle = FlatStyle.Flat;
                btnKur.FlatAppearance.BorderSize = 0;
                flowDoviz.Controls.Add(btnKur); 
            }
            */
        }

        // Hızlı İşlem Butonları
        private void btnHizliGelir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gelir Ekleme Formu Açılacak");
        }
    }
}