using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    // Form 3 (Oyunun oynandığı ekran)
    public partial class OyunFormu : Form
    {
        private string aktifKullanici;
        private int aktifSeviye;


        private int puan = 0;
        private int can = 3;
        private int kalanSure = 30;

        private Random rastgele = new Random();


        private Button[] butonlar;

        
        public OyunFormu(string kullaniciAdi, int seviye)
        {
            InitializeComponent();

            // Arka plan resmi
            BackgroundImage = Image.FromFile(Path.Combine(Application.StartupPath, "Resimler", "oyun.jpg"));
            BackgroundImageLayout = ImageLayout.Stretch;

            aktifKullanici = kullaniciAdi;
            aktifSeviye = seviye;

            butonlar = new Button[] { button1, button2, button3, button4, button5,
                                      button6, button7, button8, button9 };

            // Seviye 2 daha hızlı
            if (aktifSeviye == 1)
            {
                hedefTimer.Interval = 1000;
            }
            else
            {
                hedefTimer.Interval = 600;
            }

            lblOyuncu.Text = "Oyuncu: " + aktifKullanici;
            lblSeviye.Text = "Seviye: " + aktifSeviye;

            ButonlariTemizle();
            BilgileriGuncelle();
        }

        // Puan, can ve süre yazılarını yeniler.
        private void BilgileriGuncelle()
        {
            lblPuan.Text = "Puan: " + puan;
            lblCan.Text = "Can: " + can;
            lblSure.Text = "Süre: " + kalanSure;
        }

        private void PuanAzalt(int miktar)
        {
            puan -= miktar;

            if (puan < 0)
            {
                puan = 0;
            }
        }

        // Bir butonu boş (gri) hale getirir.
        private void ButonuTemizle(Button buton)
        {
            buton.Text = "";
            buton.BackColor = Color.LightGray;
        }

        // 9 butonun hepsini temizler.
        private void ButonlariTemizle()
        {
            foreach (Button buton in butonlar)
            {
                ButonuTemizle(buton);
            }
        }

        // Oyun Başlat
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            btnBaslat.Enabled = false;
            oyunSuresiTimer.Start();
            hedefTimer.Start();
        }

        // Her saniye süreyi 1 azaltır
        private void oyunSuresiTimer_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            BilgileriGuncelle();

            if (kalanSure <= 0)
            {
                OyunuBitir("Süre doldu!");
            }
        }

        // Süresi dolan hedefi kaldırıp yenisini çıkarır
        private void hedefTimer_Tick(object sender, EventArgs e)
        {
            // Hala ekranda duran köstebek kaçırılmıştır, 10 puan silinir
            foreach (Button buton in butonlar)
            {
                if (buton.Text == "KOSTEBEK")
                {
                    PuanAzalt(10);
                    BilgileriGuncelle();
                }
            }

            ButonlariTemizle();
            YeniHedefCikar();
        }

        // Rastgele bir butonda köstebek veya bomba çıkarır
        private void YeniHedefCikar()
        {
            int indeks = rastgele.Next(0, 9); 
            Button secilen = butonlar[indeks];

            // Seviye 2'de %25 ihtimalle bomba çıkar
            if (aktifSeviye == 2 && rastgele.Next(0, 100) < 25)
            {
                secilen.Text = "BOMBA";
                secilen.BackColor = Color.Red;
            }
            else
            {
                secilen.Text = "KOSTEBEK";
                secilen.BackColor = Color.LimeGreen;
            }
        }

        // Ekranda köstebek veya bomba olup olmadığını söyler.
        private bool EkrandaHedefVarMi()
        {
            foreach (Button buton in butonlar)
            {
                if (buton.Text != "")
                {
                    return true;
                }
            }

            return false;
        }

        
        private void HedefButon_Click(object sender, EventArgs e)
        {
            // Tıklanan buton sender parametresinden bulunur
            Button tiklanan = (Button)sender;

            if (tiklanan.Text == "KOSTEBEK")
            {
                puan += 10;

                // Aynı butona iki kez basıp puan alınmasın diye anında temizlenir
                ButonuTemizle(tiklanan);
                BilgileriGuncelle();
            }
            else if (tiklanan.Text == "BOMBA")
            {
                // Bombaya basınca hem 1 can hem 30 puan gider
                can -= 1;
                PuanAzalt(30);
                ButonuTemizle(tiklanan);
                BilgileriGuncelle();

                if (can <= 0)
                {
                    OyunuBitir("Canın kalmadı!");
                }
            }
            else if (EkrandaHedefVarMi())
            {
                // Yanlış kare: 1 can ve 10 puan gider, basılan kare kırmızı olur
                can -= 1;
                PuanAzalt(10);
                BilgileriGuncelle();

                // Eski hedef silindiği için Timer ikinci kez puan kesmez
                ButonlariTemizle();
                tiklanan.BackColor = Color.Red;

                if (can <= 0)
                {
                    OyunuBitir("Canın kalmadı!");
                }
                else
                {
                    // Timer baştan başlatılır; süresi dolunca kırmızı kare
                    // temizlenir ve yeni hedef çıkar
                    hedefTimer.Stop();
                    hedefTimer.Start();
                }
            }
        }

        // Oyunu durdurur skoru kaydeder ve ana menüye döner.
        private void OyunuBitir(string sebep)
        {
            oyunSuresiTimer.Stop();
            hedefTimer.Stop();
            ButonlariTemizle();

            VeritabaniYardimcisi.SkorKaydet(aktifKullanici, aktifSeviye, puan);

            MessageBox.Show(sebep + "\nToplam puanın: " + puan, "Oyun Bitti",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        // Form kapatılırsa zamanlayıcıları durdurur.
        private void OyunFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            oyunSuresiTimer.Stop();
            hedefTimer.Stop();
        }
    }
}
