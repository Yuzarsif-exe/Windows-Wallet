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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            string kadi = txtRegUsername.Text.Trim();
            string sifre = txtRegPassword.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Alanlar boş geçilemez!");
                return;
            }

            using (var baglanti = DatabaseHelper.GetConnection())
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Users (Username, Password) VALUES (@u, @p)";

                    using (var komut = new System.Data.SQLite.SQLiteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@u", kadi);
                        komut.Parameters.AddWithValue("@p", sifre);
                        komut.ExecuteNonQuery();
                    }

                    MessageBox.Show("Kayıt Başarılı! Giriş ekranına yönlendiriliyorsunuz.");

                    // Kayıt bitince otomatik olarak Giriş ekranına geri dönelim
                    LoginForm giris = new LoginForm();
                    giris.Show();
                    this.Close(); // Bu formu (Register) artık tamamen kapatabiliriz
                }
                catch (System.Data.SQLite.SQLiteException ex)
                {
                    if (ex.Message.Contains("UNIQUE"))
                        MessageBox.Show("Bu kullanıcı adı zaten var!");
                    else
                        MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Sadece kendini kapat. (Otomatik olarak LoginForm geri gelecek)
        }
    }
}
