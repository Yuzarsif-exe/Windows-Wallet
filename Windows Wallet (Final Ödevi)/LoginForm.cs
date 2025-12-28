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
    public partial class LoginForm : Form
    {
        public string KullaniciAdi { get; set; } // Ana forma göndereceğimiz veri

        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Ortada başlasın
            this.FormBorderStyle = FormBorderStyle.None; // Çerçevesiz modern görünüm
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string kadi = txtUser.Text.Trim();
            string sifre = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi girin.");
                return;
            }

            using (var baglanti = DatabaseHelper.GetConnection())
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "SELECT Id FROM Users WHERE Username=@u AND Password=@p";

                    using (var komut = new System.Data.SQLite.SQLiteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@u", kadi);
                        komut.Parameters.AddWithValue("@p", sifre);

                        object sonuc = komut.ExecuteScalar();

                        if (sonuc != null)
                        {
                            if (sonuc != null)
                            {
                                // --- GİRİŞ BAŞARILI ---
                                int userId = Convert.ToInt32(sonuc);
                                

                                try
                                {
                                    MainForm anaForm = new MainForm(kadi);

                                    this.Hide();

                                    // --- DEĞİŞİKLİK BURADA ---
                                    // ShowDialog kullanınca program burada donar. 
                                    // Eğer MainForm içinde bir hata varsa, buradaki 'catch' bloğuna düşmek ZORUNDA kalır.
                                    anaForm.ShowDialog();

                                    this.Show(); // MainForm kapatılırsa (çarpıdan), Giriş ekranı geri gelir.
                                }
                                catch (Exception hata)
                                {
                                    MessageBox.Show("HATA YAKALANDI:\n\n" + hata.ToString(), "Dedektif Modu");
                                    this.Show(); // Hata verirse giriş ekranını geri aç
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm kayit = new RegisterForm();

            this.Hide();             // 1. Önce Giriş formunu gizle
            kayit.ShowDialog();      // 2. Kayıt formunu aç ve KAPANANA KADAR BURADA BEKLE

            // Kayıt formu kapandığı an kod buradan devam eder:
            this.Show();             // 3. Giriş formunu tekrar göster

        } 
    }
}

