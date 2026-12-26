using System;
using System.Windows.Forms;

namespace KostebekVurmaca
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanı ve tablolar yoksa ilk açılışta oluşturur
            VeritabaniYardimcisi.VeritabaniHazirla();

            // İlk olarak giriş formu açılır
            Application.Run(new GirisFormu());
        }
    }
}
