using System;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    internal static class Program
    {
        // Bu kısım ne işe yarar? Programın başladığı yerdir.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanı ve tablolar yoksa ilk açılışta oluşturulur
            VeritabaniYardimcisi.VeritabaniHazirla();

            // İlk olarak giriş formu açılır
            Application.Run(new GirisFormu());
        }
    }
}
