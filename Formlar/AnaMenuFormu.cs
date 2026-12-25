using System;
using System.IO;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    // Form 2: Seviye seçimi, istatistikler ve yardım menüsü
    public partial class AnaMenuFormu : Form
    {
        // Giriş yapan kullanıcının adı burada tutulur
        private string aktifKullanici;

        // Bu kısım ne işe yarar? Giriş formundan gelen kullanıcı adını alır.
        public AnaMenuFormu(string gelenKullaniciAdi)
        {
            InitializeComponent();

            aktifKullanici = gelenKullaniciAdi;
            lblHosgeldin.Text = "Hoş geldin, " + aktifKullanici + "!";
        }

        // Bu metot ne işe yarar? Seçilen seviyede oyun formunu açar.
        private void OyunuAc(int secilenSeviye)
        {
            // Kullanıcı adı ve seviye oyun formuna aktarılır
            OyunFormu oyun = new OyunFormu(aktifKullanici, secilenSeviye);

            this.Hide();
            oyun.ShowDialog();

            // Oyun formu kapanınca ana menü tekrar görünür
            this.Show();
        }

        private void btnSeviye1_Click(object sender, EventArgs e)
        {
            OyunuAc(1);
        }

        private void btnSeviye2_Click(object sender, EventArgs e)
        {
            OyunuAc(2);
        }

        // Bu metot ne işe yarar? Skorların ve grafiğin olduğu formu açar.
        private void btnIstatistikler_Click(object sender, EventArgs e)
        {
            IstatistikFormu istatistik = new IstatistikFormu(aktifKullanici);

            this.Hide();
            istatistik.ShowDialog();
            this.Show();
        }

        // Bu metot ne işe yarar? kurallar.txt dosyasını okuyup ekranda gösterir.
        private void menuNasilOynanir_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Path.Combine(Application.StartupPath, "kurallar.txt");

            // Dosya yoksa önce oluşturulur
            if (!File.Exists(dosyaYolu))
            {
                KurallarDosyasiOlustur(dosyaYolu);
            }

            using (StreamReader okuyucu = new StreamReader(dosyaYolu))
            {
                string kurallar = okuyucu.ReadToEnd();
                MessageBox.Show(kurallar, "Nasıl Oynanır?",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Bu metot ne işe yarar? Kurallar dosyasını StreamWriter ile yazar.
        private void KurallarDosyasiOlustur(string dosyaYolu)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu))
            {
                yazici.WriteLine("KÖSTEBEK VURMACA - OYUN KURALLARI");
                yazici.WriteLine();
                yazici.WriteLine("1. Başlat butonuna basınca 30 saniyelik süre başlar.");
                yazici.WriteLine("2. Yeşil butona (KOSTEBEK) tıklarsan 10 puan kazanırsın.");
                yazici.WriteLine("3. Kırmızı butona (BOMBA) tıklarsan 1 can ve 10 puan kaybedersin.");
                yazici.WriteLine("4. Köstebeği kaçırırsan 5 puan kaybedersin. Puan 0'ın altına düşmez.");
                yazici.WriteLine("5. 3 canın biterse veya süre dolarsa oyun sona erer.");
                yazici.WriteLine();
                yazici.WriteLine("Seviye 1 (Kolay): Hedef her 1 saniyede değişir, bomba yoktur.");
                yazici.WriteLine("Seviye 2 (Zor): Hedef her 0,6 saniyede değişir, %25 ihtimalle bomba çıkar.");
            }
        }

        // Bu metot ne işe yarar? Programı tamamen kapatır.
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
