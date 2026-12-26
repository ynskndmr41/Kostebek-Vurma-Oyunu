using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    // Form 2 (Seviye seçimi, istatistikler ve yardım menüsü)
    public partial class AnaMenuFormu : Form
    {
        // giriş yapan kullanıcının adı burada tutulur
        private string aktifKullanici;

        // aktif kullanıcıyı üstte gösterir
        public AnaMenuFormu(string gelenKullaniciAdi)
        {
            InitializeComponent();

            // Arka plan resmi
            BackgroundImage = Image.FromFile(Path.Combine(Application.StartupPath, "Resimler", "anamenu.jpg"));
            BackgroundImageLayout = ImageLayout.Stretch;

            aktifKullanici = gelenKullaniciAdi;
            lblHosgeldin.Text = "Hoş geldin, " + aktifKullanici + "!";
        }

        // seçilen seviyede oyunu açma metodu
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

        // Skorların ve grafiğin olduğu forma geçiş
        private void btnIstatistikler_Click(object sender, EventArgs e)
        {
            IstatistikFormu istatistik = new IstatistikFormu(aktifKullanici);

            this.Hide();
            istatistik.ShowDialog();
            this.Show();
        }

        private void menuNasilOynanir_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Path.Combine(Application.StartupPath, "kurallar.txt");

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

        private void KurallarDosyasiOlustur(string dosyaYolu)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu))
            {
                yazici.WriteLine("KÖSTEBEK VURMACA - OYUN KURALLARI");
                yazici.WriteLine();
                yazici.WriteLine("1. Başlat butonuna basınca 30 saniyelik süre başlar.");
                yazici.WriteLine("2. Yeşil butona (KOSTEBEK) tıklarsan 10 puan kazanırsın.");
                yazici.WriteLine("3. Kırmızı butona (BOMBA) tıklarsan 1 can ve 30 puan kaybedersin.");
                yazici.WriteLine("4. Ekranda hedef varken boş butona tıklarsan 1 can ve 10 puan kaybedersin; kare kırmızı olur, kısa bir beklemeden sonra oyun devam eder.");
                yazici.WriteLine("5. Köstebeği kaçırırsan 10 puan kaybedersin. Puan 0'ın altına düşmez.");
                yazici.WriteLine("6. 3 canın biterse veya süre dolarsa oyun sona erer.");
                yazici.WriteLine();
                yazici.WriteLine("Seviye 1 (Kolay): Hedef her 1 saniyede değişir, bomba yoktur.");
                yazici.WriteLine("Seviye 2 (Zor): Hedef her 0,6 saniyede değişir, %25 ihtimalle bomba çıkar.");
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
