
    using System;
    using System.Collections.Generic;

    interface IAyarlanabilir
    {
        void Ayarla(int deger);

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

            Console.WriteLine("--------------------");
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

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>();

            cihazlar.Add(new Lamba(1, "Salon Lambası"));
            cihazlar.Add(new Klima(2, "Oda Kliması"));
            cihazlar.Add(new GuvenlikSistemi(3, "Ev Güvenliği"));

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
                    foreach (Cihaz cihaz in cihazlar)
                    {
                        cihaz.BilgileriGoster();
                        Console.WriteLine("--------------------");
                    }
                    break;

                    case 2:
                        Console.Write("Cihaz kimliği: ");
                        int kimlik;

                        if (!int.TryParse(Console.ReadLine(), out kimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik!");
                            break;
                        }

                        if (CihazBul(cihazlar, kimlik) != null)
                        {
                            Console.WriteLine("Bu kimliğe sahip cihaz zaten var!");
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

                        cihazlar.Add(yeniCihaz);

                        Console.WriteLine("Cihaz başarıyla eklendi.");
                        break;

                    case 3:
                        Console.Write("Açılacak cihazın kimliği: ");
                        int acilacakKimlik;

                        if (!int.TryParse(Console.ReadLine(), out acilacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik!");
                            break;
                        }

                        Cihaz acilacakCihaz = CihazBul(cihazlar, acilacakKimlik);

                        if (acilacakCihaz == null)
                        {
                            Console.WriteLine("Cihaz bulunamadı!");
                        }
                        else
                        {
                            acilacakCihaz.Ac();
                            Console.WriteLine("Cihaz açık.");
                        }
                        break;

                    case 4:
                        Console.Write("Kapatılacak cihazın kimliği: ");
                        int kapanacakKimlik;

                        if (!int.TryParse(Console.ReadLine(), out kapanacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik!");
                            break;
                        }

                        Cihaz kapanacakCihaz = CihazBul(cihazlar, kapanacakKimlik);

                        if (kapanacakCihaz == null)
                        {
                            Console.WriteLine("Cihaz bulunamadı!");
                        }
                        else
                        {
                            kapanacakCihaz.Kapat();
                            Console.WriteLine("Cihaz kapalı.");
                        }
                        break;
                    
                    case 5:
                        Console.WriteLine("Ayarlamak istediğiniz cihazın kimliği:");
                        int ayarlanacakKimlik;

                        if(!int.TryParse(Console.ReadLine(),out ayarlanacakKimlik)){
                            Console.WriteLine("Geçersiz Kimlik.");
                            break;
                    }
                    Cihaz ayarlanacakCihaz = CihazBul(cihazlar,ayarlanacakKimlik);
                    if(ayarlanacakCihaz == null)
                    {
                        Console.WriteLine("Cihaz Bulunamadı.");
                        break;
                    }
                    if(!(ayarlanacakCihaz is IAyarlanabilir))
                    {
                        Console.WriteLine("Bu cihazda herhangi bir ayarlama işlemi yapılamaz.");
                        break;
                    }
                    if (ayarlanacakCihaz.AcikMi == false)
                    {
                        Console.WriteLine("Kapalı cihaz ayarlanamaz.");
                        break;
                    }
                      if (ayarlanacakCihaz is Lamba)
                    {
                        Console.Write("Yeni parlaklık değeri giriniz (1-100): ");
                    }
                    else if (ayarlanacakCihaz is Klima)
                    {
                        Console.Write("Yeni sıcaklık değeri giriniz (16-30): ");
                    }
                    int deger;

                    if (!int.TryParse(Console.ReadLine(), out deger))
                    {
                        Console.WriteLine("Geçersiz değer!");
                        break;
                    }
                    try
                    {
                        IAyarlanabilir cihaz = (IAyarlanabilir)ayarlanacakCihaz;
                        cihaz.Ayarla(deger);
                        Console.WriteLine("Cihaz başarıyla ayarlandı.");
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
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

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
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