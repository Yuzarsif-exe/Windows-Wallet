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
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();

            // Tasarım rengi (İstersen burayı silebilirsin, tasarımda ayarladıysan)
            this.BackColor = Color.FromArgb(230, 230, 230);

            // Verileri yükleyen fonksiyonu çalıştır
            VerileriYukleveHesapla();

            // Önce eski grafiği temizle
            chart1.Series[0].Points.Clear();

            // Verileri elle ekleyelim (Normalde tablodan çekeriz ama şimdilik görsellik olsun)
            chart1.Series[0].Points.AddXY("Market", 450);
            chart1.Series[0].Points.AddXY("Netflix", 200);
            chart1.Series[0].Points.AddXY("Kahve", 120);
            chart1.Series[0].Points.AddXY("Diğer", 300);

            // Üstüne gelince değer yazsın (Tooltip)
            chart1.Series[0].IsValueShownAsLabel = true;
            // ---> KÖŞELERİ YUVARLATMA KODU:
            // panel1 yazan yere senin bronz panelinin adı neyse onu yaz (Properties'ten bakabilirsin)
            // 30 değeri ne kadar yuvarlak olacağıdır.
            Elips.Apply(panel1, 20);

            // ComboBox'ın ilk elemanını seç (Bu otomatik olarak GrafikGuncelle'yi tetikler)
            cmbGrafikTuru.SelectedIndex = 0;
        }

        private void VerileriYukleveHesapla()
        {
            // Örnek veriler ekliyoruz (Normalde veritabanından gelecek)
            // Sütun sırası: Tür, Tarih, Tutar
            gridIslemler.Rows.Add("Market Alışverişi", "28.12.2025", "-450.00 ₺");
            gridIslemler.Rows.Add("Freelance Gelir", "27.12.2025", "+5.000.00 ₺");
            gridIslemler.Rows.Add("Netflix Üyelik", "26.12.2025", "-200.00 ₺");
            gridIslemler.Rows.Add("EFT Gelen", "25.12.2025", "+1.250.00 ₺");
            gridIslemler.Rows.Add("Kahve", "24.12.2025", "-120.00 ₺");

            gridIslemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Tablonun seçim rengini kaldıralım (Görsel makyaj)
            gridIslemler.ClearSelection();

            // 3. ŞİMDİ HESAPLAMA ZAMANI!
            double toplamPara = 0;

            foreach (DataGridViewRow satir in gridIslemler.Rows)
            {
                if (satir.Cells["Tutar"].Value != null)
                {
                    string tutarYazisi = satir.Cells["Tutar"].Value.ToString();

                    // Yazıyı temizle: "₺" işaretini ve boşlukları at
                    tutarYazisi = tutarYazisi.Replace("₺", "").Trim();

                    // Sayıya çevir ve toplama ekle
                    // Not: Bilgisayarın diline göre nokta/virgül fark edebilir. 
                    // Basitlik için double.Parse kullanıyoruz.
                    if (double.TryParse(tutarYazisi, out double deger))
                    {
                        toplamPara += deger;
                    }
                }
            }

            // 4. Sonucu Karta Yazdır (Binlik ayıracı ve kuruşlu format: N2)
            lblToplamBakiye.Text = "₺ " + toplamPara.ToString("N2");
        }

        private void GrafikGuncelle()
        {
            // 1. Önce grafiği temizle
            chart1.Series[0].Points.Clear();

            // Grafiğin türünü pasta (Pie) veya Halka (Doughnut) yapalım
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;

            // Seçilen moda göre işlem yap
            string secim = cmbGrafikTuru.SelectedItem?.ToString();

            if (secim == "Genel Durum (Gelir - Gider)")
            {
                // --- SENARYO 1: GELİR vs GİDER KARŞILAŞTIRMASI ---
                double toplamGelir = 0;
                double toplamGider = 0;

                foreach (DataGridViewRow satir in gridIslemler.Rows)
                {
                    if (satir.Cells["Tutar"].Value != null)
                    {
                        // "+5.000" veya "-450" gibi metinleri sayıya çevir
                        string tutarText = satir.Cells["Tutar"].Value.ToString().Replace("₺", "").Trim();

                        if (double.TryParse(tutarText, out double tutar))
                        {
                            if (tutar > 0) toplamGelir += tutar;
                            else toplamGider += Math.Abs(tutar); // Eksiyi artı yap ki grafikte görünsün
                        }
                    }
                }

                // Grafiğe ekle
                chart1.Series[0].Points.AddXY("Gelir", toplamGelir);
                chart1.Series[0].Points.AddXY("Gider", toplamGider);

                // Renkleri ayarla (Gelir: Yeşil, Gider: Kırmızı)
                chart1.Series[0].Points[0].Color = Color.MediumSeaGreen;
                chart1.Series[0].Points[1].Color = Color.IndianRed;
            }
            else if (secim == "Harcama Detayları")
            {
                // --- SENARYO 2: SADECE HARCAMALARIN DAĞILIMI ---
                // Hangi kategoriye ne kadar harcandığını toplamak için bir sözlük (Dictionary) kullanalım
                System.Collections.Generic.Dictionary<string, double> harcamalar = new System.Collections.Generic.Dictionary<string, double>();

                foreach (DataGridViewRow satir in gridIslemler.Rows)
                {
                    if (satir.Cells["Tutar"].Value != null && satir.Cells["Tur"].Value != null)
                    {
                        string tutarText = satir.Cells["Tutar"].Value.ToString().Replace("₺", "").Trim();
                        string tur = satir.Cells["Tur"].Value.ToString(); // Örn: Market, Kahve

                        if (double.TryParse(tutarText, out double tutar))
                        {
                            // Sadece giderleri (negatifleri) alıyoruz
                            if (tutar < 0)
                            {
                                double pozitifTutar = Math.Abs(tutar);

                                // Eğer bu kategori daha önce eklendiyse üstüne topla, yoksa yeni ekle
                                if (harcamalar.ContainsKey(tur))
                                    harcamalar[tur] += pozitifTutar;
                                else
                                    harcamalar.Add(tur, pozitifTutar);
                            }
                        }
                    }
                }

                // Sözlükteki verileri grafiğe dök
                foreach (var veri in harcamalar)
                {
                    chart1.Series[0].Points.AddXY(veri.Key, veri.Value);
                }
            }

            // Ortak Görsel Ayarlar
            chart1.Series[0].IsValueShownAsLabel = true; // Dilimlerin üzerinde sayı yazsın
            chart1.Series[0]["PieLabelStyle"] = "Outside"; // Yazılar pastanın dışında dursun (daha okunaklı)
        }

        private void cmbGrafikTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            GrafikGuncelle();
        }
    }
}
