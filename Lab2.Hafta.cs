using System;
using System.Collections.Generic;

namespace AkilliEvSimulatoru
{
    public interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"'{Ad}' zaten açık durumda.");
                return;
            }

            AcikMi = true;
            Console.WriteLine($"'{Ad}' açıldı.");
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"'{Ad}' zaten kapalı durumda.");
                return;
            }

            AcikMi = false;
            Console.WriteLine($"'{Ad}' kapatıldı.");
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (yeniDeger < 1 || yeniDeger > 100)
            {
                return false;
            }

            Parlaklik = yeniDeger;
            return true;
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (yeniDeger < 16 || yeniDeger > 30)
            {
                return false;
            }

            HedefSicaklik = yeniDeger;
            return true;
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Salon Kliması"),
                new GuvenlikSistemi(3, "Ev Güvenlik Sistemi")
            };

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== AKILLI EV SİMÜLATÖRÜ ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, true);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, false);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini giriniz.");
                        break;
                }
            }
        }

        private static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Evdeki Cihazlar ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        private static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik girmelisiniz.");
                return;
            }

            if (CihazBul(cihazlar, kimlik) != null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten sistemde mevcut!");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş bırakılamaz.");
                return;
            }

            Console.WriteLine("Cihaz Türü Seçiniz:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Tür seçiminiz: ");

            Cihaz yeniCihaz;
            switch (Console.ReadLine())
            {
                case "1":
                    yeniCihaz = new Lamba(kimlik, ad.Trim());
                    break;
                case "2":
                    yeniCihaz = new Klima(kimlik, ad.Trim());
                    break;
                case "3":
                    yeniCihaz = new GuvenlikSistemi(kimlik, ad.Trim());
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                    return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine($"'{yeniCihaz.Ad}' sisteme başarıyla eklendi (Durum: Kapalı).");
        }

        private static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilsinMi)
        {
            Console.Write(acilsinMi
                ? "Açmak istediğiniz cihazın kimliği: "
                : "Kapatmak istediğiniz cihazın kimliği: ");

            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik girmelisiniz.");
                return;
            }

            Cihaz bulunanCihaz = CihazBul(cihazlar, kimlik);
            if (bulunanCihaz == null)
            {
                Console.WriteLine($"Uyarı: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (acilsinMi)
            {
                bulunanCihaz.Ac();
            }
            else
            {
                bulunanCihaz.Kapat();
            }
        }

        private static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }

            return null;
        }
    }
}