using System;
using System.Drawing;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    // Form 4 (Skor listesi, grafik ve dosyaya kaydetme)
    public partial class IstatistikFormu : Form
    {
        private string aktifKullanici;
        private DataTable skorlar;

        // Aktif kullanıcının skorlarını ekrana yükler.
        public IstatistikFormu(string kullaniciAdi)
        {
            InitializeComponent();

            // Arka plan resmi
            BackgroundImage = Image.FromFile(Path.Combine(Application.StartupPath, "Resimler", "istatistik.jpg"));
            BackgroundImageLayout = ImageLayout.Stretch;

            aktifKullanici = kullaniciAdi;
            this.Text = "İstatistikler - " + aktifKullanici;

            // Skorlar veritabanından çekilip tabloda gösterilir
            skorlar = VeritabaniYardimcisi.KullaniciSkorlariniGetir(aktifKullanici);
            dgvSkorlar.DataSource = skorlar;

            GrafikCiz();
        }

        // Her oyunun puanını sütun grafiğine ekler.
        private void GrafikCiz()
        {
            chartSkorlar.Series["Puan"].Points.Clear();

            int oyunNo = 1;
            foreach (DataRow satir in skorlar.Rows)
            {
                string etiket = oyunNo + ". (S" + satir["Seviye"] + ")";
                chartSkorlar.Series["Puan"].Points.AddXY(etiket, Convert.ToInt32(satir["Puan"]));
                oyunNo++;
            }
        }

        // Bu metot ne işe yarar? Proje klasörünü (.csproj dosyasının olduğu yeri) bulur.
        private string ProjeKlasoruBul()
        {
            DirectoryInfo klasor = new DirectoryInfo(Application.StartupPath);

            // Program bin klasöründen çalıştığı için yukarı doğru çıkılır
            while (klasor != null)
            {
                if (klasor.GetFiles("*.csproj").Length > 0)
                {
                    return klasor.FullName;
                }
                klasor = klasor.Parent;
            }

            return Application.StartupPath;
        }

        // Skor geçmişini StreamWriter ile dosyaya yazılan kısım
        private void btnDosyayaKaydet_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Path.Combine(ProjeKlasoruBul(), "skor_raporu.txt");

            using (StreamWriter yazici = new StreamWriter(dosyaYolu))
            {
                yazici.WriteLine("KÖSTEBEK VURMACA - SKOR RAPORU");
                yazici.WriteLine("Oyuncu: " + aktifKullanici);
                yazici.WriteLine("Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine("----------------------------------------");

                foreach (DataRow satir in skorlar.Rows)
                {
                    yazici.WriteLine("Tarih: " + satir["Tarih"] +
                                     " | Seviye: " + satir["Seviye"] +
                                     " | Puan: " + satir["Puan"]);
                }

                yazici.WriteLine("----------------------------------------");
                yazici.WriteLine("Toplam oyun sayısı: " + skorlar.Rows.Count);
            }

            MessageBox.Show("Rapor kaydedildi:\n" + dosyaYolu, "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
