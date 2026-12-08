
    using System;
    using System.Collections.Generic;

    interface IAyarlanabilir
    {
        void Ayarla(int deger);

    }
    interface IBildirimServisi{
        void BildirimGonder(string mesaj);

    }
    class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    { 
        Console.WriteLine(mesaj);
    }
}
    abstract class Cihaz
    {
        public int Kimlik { get; }
        public string Ad { get; }
        public bool AcikMi { get; private set; }

        public Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi == true)
            {
                return;
            }
            else
            {
                AcikMi = true;
            }
        }

        public void Kapat()
        {
            if (AcikMi == false)
            {
                return;
            }
            else
            {
                AcikMi = false;
            }
        }

        public virtual void BilgileriGoster()
        {
            Console.WriteLine("Cihaz Kimliği: " + Kimlik);
            Console.WriteLine("Cihaz Adı: " + Ad);

            if (AcikMi == false)
            {
                Console.WriteLine("Cihaz Kapalı");
            }
            else
            {
                Console.WriteLine("Cihaz Açık");
            }

        }
    }

    class Lamba : Cihaz,IAyarlanabilir
    {
        public int Parlaklik{get; private set;}
        public Lamba(int kimlik,string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;

    }
    public void Ayarla(int deger)
    {
        if(deger >=1 && deger <= 100)
        {
            Parlaklik = deger;
        }
        else
        {
            throw new ArgumentException("Değer 1-100 arasında olmalı");
        }
    }
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Cihaz Türü: Lamba");
        Console.WriteLine("Parlaklık: %" + Parlaklik);
    }
    }
    class Klima : Cihaz,IAyarlanabilir
{
    public int HedefSicaklik{get; private set;}
    public Klima(int kimlik,string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }
    public void Ayarla(int deger) 
    {
        if(deger >= 16 && deger <= 30)
        {
            HedefSicaklik = deger;
        }
        else
        {
            throw new ArgumentException ("Deger 16-30 arası olmalıdır");

        }

    }
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Cihaz Türü: Klima");
        Console.WriteLine("Hedef Sıcaklık: " + HedefSicaklik + " °C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik , string ad ): base(kimlik, ad)
    {
        
    }
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Cihaz Türü: Güvenlik Sistemi");
    }
}
    class CihazYöneticisi
{
    private List<Cihaz>cihazlar;
    private IBildirimServisi bildirimServisi;

    public CihazYöneticisi(IBildirimServisi _bildirimServisi)
    {
        cihazlar = new List<Cihaz>();
        bildirimServisi = _bildirimServisi;
    }
     public Cihaz CihazBul(int kimlik)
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
        public void CihazEkle(Cihaz cihaz)
        {
            if (CihazBul(cihaz.Kimlik) != null)
            {
                Console.WriteLine("Bu kimliğe sahip cihaz zaten var!");
                return;
            }

            cihazlar.Add(cihaz);
            bildirimServisi.BildirimGonder(cihaz.Ad + " başarıyla eklendi.");
        }
        public void CihazListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
                Console.WriteLine("--------------------");
            }
        }
            public void CihazAc(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı!");
            return;
        }

        if (cihaz.AcikMi == true)
        {
            Console.WriteLine("Cihaz zaten açık!");
            return;
        }

        cihaz.Ac();
        bildirimServisi.BildirimGonder(cihaz.Ad + " açıldı.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı!");
            return;
        }

        if (cihaz.AcikMi == false)
        {
            Console.WriteLine("Cihaz zaten kapalı!");
            return;
        }

        cihaz.Kapat();
        bildirimServisi.BildirimGonder(cihaz.Ad + " kapatıldı.");
    }

    public void CihazAyarla(int kimlik, int deger)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı!");
            return;
        }

        if (!(cihaz is IAyarlanabilir))
        {
            Console.WriteLine("Bu cihaz ayarlanabilir değildir!");
            return;
        }

        if (cihaz.AcikMi == false)
        {
            Console.WriteLine("Kapalı cihaz ayarlanamaz!");
            return;
        }

        try
        {
            IAyarlanabilir ayarlanabilirCihaz = (IAyarlanabilir)cihaz;
            ayarlanabilirCihaz.Ayarla(deger);

            if (cihaz is Lamba)
            {
                bildirimServisi.BildirimGonder(
                    cihaz.Ad + " %" + deger + " parlaklığa ayarlandı.");
            }
            else if (cihaz is Klima)
            {
                bildirimServisi.BildirimGonder(
                    cihaz.Ad + " " + deger + " dereceye ayarlandı.");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
    
    

class Program
{
    static void Main(string[] args)
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();

        CihazYöneticisi yonetici = new CihazYöneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba(1, "Salon Lambası"));
        yonetici.CihazEkle(new Klima(2, "Oda Kliması"));
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Ev Güvenliği"));

        while (true)
        {
            Console.WriteLine("\n--- Akıllı Ev Sistemi ---");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            int secim;

            if (!int.TryParse(Console.ReadLine(), out secim))
            {
                Console.WriteLine("Geçersiz seçim!");
                continue;
            }

            switch (secim)
            {
                case 1:
                    yonetici.CihazListele();
                    break;

                case 2:
                    Console.Write("Cihaz kimliği: ");
                    int kimlik;

                    if (!int.TryParse(Console.ReadLine(), out kimlik))
                    {
                        Console.WriteLine("Geçersiz kimlik!");
                        break;
                    }

                    Console.Write("Cihaz adı: ");
                    string ad = Console.ReadLine();

                    Console.WriteLine("1 - Lamba");
                    Console.WriteLine("2 - Klima");
                    Console.WriteLine("3 - Güvenlik Sistemi");
                    Console.Write("Cihaz türü: ");

                    int tur;

                    if (!int.TryParse(Console.ReadLine(), out tur) ||
                        tur < 1 || tur > 3)
                    {
                        Console.WriteLine("Geçersiz cihaz türü!");
                        break;
                    }

                    Cihaz yeniCihaz;

                    if (tur == 1)
                    {
                        yeniCihaz = new Lamba(kimlik, ad);
                    }
                    else if (tur == 2)
                    {
                        yeniCihaz = new Klima(kimlik, ad);
                    }
                    else
                    {
                        yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                    }

                    yonetici.CihazEkle(yeniCihaz);
                    break;

                case 3:
                    Console.Write("Açılacak cihazın kimliği: ");
                    int acilacakKimlik;

                    if (!int.TryParse(Console.ReadLine(), out acilacakKimlik))
                    {
                        Console.WriteLine("Geçersiz kimlik!");
                        break;
                    }

                    yonetici.CihazAc(acilacakKimlik);
                    break;

                case 4:
                    Console.Write("Kapatılacak cihazın kimliği: ");
                    int kapanacakKimlik;

                    if (!int.TryParse(Console.ReadLine(), out kapanacakKimlik))
                    {
                        Console.WriteLine("Geçersiz kimlik!");
                        break;
                    }

                    yonetici.CihazKapat(kapanacakKimlik);
                    break;

                case 5:
                    Console.Write("Ayarlanacak cihazın kimliği: ");
                    int ayarlanacakKimlik;

                    if (!int.TryParse(Console.ReadLine(), out ayarlanacakKimlik))
                    {
                        Console.WriteLine("Geçersiz kimlik!");
                        break;
                    }

                    Console.Write("Yeni ayar değerini giriniz: ");
                    int deger;

                    if (!int.TryParse(Console.ReadLine(), out deger))
                    {
                        Console.WriteLine("Geçersiz değer!");
                        break;
                    }

                    yonetici.CihazAyarla(ayarlanacakKimlik, deger);
                    break;

                case 0:
                    Console.WriteLine("Program kapatılıyor.");
                    return;

                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }
    }
}

