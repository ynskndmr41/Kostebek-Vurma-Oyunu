using System;
using System.Drawing;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    // Form 3: Oyunun oynandığı ekran
    public partial class OyunFormu : Form
    {
        // Diğer formdan gelen bilgiler
        private string aktifKullanici;
        private int aktifSeviye;

        // Oyun sırasında değişen değerler
        private int puan = 0;
        private int can = 3;
        private int kalanSure = 30;

        private Random rastgele = new Random();

        // 3x3 oyun alanındaki 9 buton bu dizide tutulur
        private Button[] butonlar;

        // Bu kısım ne işe yarar? Kullanıcı adı ve seviyeyi alıp ekranı hazırlar.
        public OyunFormu(string kullaniciAdi, int seviye)
        {
            InitializeComponent();

            aktifKullanici = kullaniciAdi;
            aktifSeviye = seviye;

            butonlar = new Button[] { button1, button2, button3, button4, button5,
                                      button6, button7, button8, button9 };

            // Seviye 2 daha hızlıdır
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

        // Bu metot ne işe yarar? Puan, can ve süre yazılarını yeniler.
        private void BilgileriGuncelle()
        {
            lblPuan.Text = "Puan: " + puan;
            lblCan.Text = "Can: " + can;
            lblSure.Text = "Süre: " + kalanSure;
        }

        // Bu metot ne işe yarar? Puanı azaltır, puanın eksiye düşmesini engeller.
        private void PuanAzalt(int miktar)
        {
            puan -= miktar;

            if (puan < 0)
            {
                puan = 0;
            }
        }

        // Bu metot ne işe yarar? Bir butonu boş (gri) hale getirir.
        private void ButonuTemizle(Button buton)
        {
            buton.Text = "";
            buton.BackColor = Color.LightGray;
        }

        // Bu metot ne işe yarar? 9 butonun hepsini temizler.
        private void ButonlariTemizle()
        {
            foreach (Button buton in butonlar)
            {
                ButonuTemizle(buton);
            }
        }

        // Bu metot ne işe yarar? Oyunu başlatır.
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            btnBaslat.Enabled = false;
            oyunSuresiTimer.Start();
            hedefTimer.Start();
        }

        // Bu metot ne işe yarar? Her saniye süreyi 1 azaltır.
        private void oyunSuresiTimer_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            BilgileriGuncelle();

            if (kalanSure <= 0)
            {
                OyunuBitir("Süre doldu!");
            }
        }

        // Bu metot ne işe yarar? Rastgele bir butonda köstebek veya bomba çıkarır.
        private void hedefTimer_Tick(object sender, EventArgs e)
        {
            // Hâlâ ekranda duran köstebek kaçırılmıştır, 5 puan silinir
            foreach (Button buton in butonlar)
            {
                if (buton.Text == "KOSTEBEK")
                {
                    PuanAzalt(5);
                    BilgileriGuncelle();
                }
            }

            ButonlariTemizle();

            int indeks = rastgele.Next(0, 9); // 0 ile 8 arası sayı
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

        // Bu metot ne işe yarar? 9 butonun ortak tıklama olayıdır.
        private void HedefButon_Click(object sender, EventArgs e)
        {
            // Tıklanan buton sender parametresinden bulunur
            Button tiklanan = (Button)sender;

            if (tiklanan.Text == "KOSTEBEK")
            {
                puan += 10;

                // Aynı butona iki kez basıp puan alınmasın diye hemen temizlenir
                ButonuTemizle(tiklanan);
                BilgileriGuncelle();
            }
            else if (tiklanan.Text == "BOMBA")
            {
                // Bombaya basınca hem 1 can hem 10 puan gider
                can -= 1;
                PuanAzalt(10);
                ButonuTemizle(tiklanan);
                BilgileriGuncelle();

                if (can <= 0)
                {
                    OyunuBitir("Canın kalmadı!");
                }
            }
        }

        // Bu metot ne işe yarar? Oyunu durdurur, skoru kaydeder ve ana menüye döner.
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

        // Bu metot ne işe yarar? Form kapatılırsa zamanlayıcıları durdurur.
        private void OyunFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            oyunSuresiTimer.Stop();
            hedefTimer.Stop();
        }
    }
}
