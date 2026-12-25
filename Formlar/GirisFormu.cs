using System;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    // Form 1: Kullanıcının kayıt olduğu ve giriş yaptığı ekran
    public partial class GirisFormu : Form
    {
        public GirisFormu()
        {
            InitializeComponent();
        }

        // Bu metot ne işe yarar? Kutuların boş olup olmadığını kontrol eder.
        private bool AlanlarDoluMu()
        {
            if (txtKullaniciAdi.Text.Trim() == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Bu metot ne işe yarar? Kayıt Ol butonuna basılınca yeni kullanıcı ekler.
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu())
            {
                return;
            }

            bool basarili = VeritabaniYardimcisi.KullaniciKaydet(txtKullaniciAdi.Text.Trim(), txtSifre.Text);

            if (basarili)
            {
                MessageBox.Show("Kayıt başarılı. Şimdi giriş yapabilirsiniz.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Bu kullanıcı adı zaten alınmış.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Bu metot ne işe yarar? Bilgiler doğruysa ana menüyü açar.
        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (!AlanlarDoluMu())
            {
                return;
            }

            string kullaniciAdi = txtKullaniciAdi.Text.Trim();

            if (VeritabaniYardimcisi.GirisKontrol(kullaniciAdi, txtSifre.Text))
            {
                // Kullanıcı adı constructor ile ana menü formuna aktarılır
                AnaMenuFormu anaMenu = new AnaMenuFormu(kullaniciAdi);

                this.Hide();
                anaMenu.ShowDialog();

                // Ana menü kapatılınca program da kapanır
                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
