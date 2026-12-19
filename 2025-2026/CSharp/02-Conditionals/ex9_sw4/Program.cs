static void ex9sw4()
{ Random rnd = new Random();
Console.WriteLine("Programa hoş geldiniz");

int vize, final, vize40, final60, ortalama, oneri, secim;
string giris, ad, soyad, adsoyad;

Console.Write("Lütfen yapmak istediginiz işlemi seçiniz. (1,2,3) \n 1- Vize notu ortalama \n 2- Motivasyon alma \n 3- Ders önerisi alma \n Secim: ");
secim = Convert.ToInt32(Console.ReadLine());

switch (secim)
{
    case 1:

        Console.Write("Adınızı giriniz: ");
        ad = Console.ReadLine();

        Console.Write("Soyadınızı giriniz: ");
        soyad = Console.ReadLine();

        adsoyad = ad + " " + soyad;

        Console.Write("Vize notunuzu giriniz: ");
        giris = Console.ReadLine();
        vize = Convert.ToInt32(giris); 

        Console.Write("Final notunuzu giriniz: ");
        giris = Console.ReadLine();
        final = Convert.ToInt32(giris);

        Console.Write("******************************");

        Console.WriteLine("Vize notunuz: " + vize);
        Console.WriteLine("Final notunuz: " + final);

        vize40 = (vize / 10) * 4;
        Console.WriteLine($"Vize notunuzun %40ı: " + vize40);

        final60 = (final / 10) * 6;
        Console.WriteLine("Vize notunuzun %60ı: " + final60);

        ortalama = vize40 + final60;
        Console.WriteLine("Sayın " + adsoyad + " ortalamanız: " + ortalama);

        Console.Write("******************************");
        break;

    case 2:

        Console.WriteLine("************************************");
        Console.WriteLine("İşte bir motivasyon cümlesi:");
        oneri = rnd.Next(1, 4);

        if (oneri == 1)
        {
            Console.WriteLine("Asla pes etme!!");
        }
    
    else if (oneri == 2)
    {
            Console.WriteLine("Her şeyde bir şans vardır, Sadece onu bulman gerekir.");
    }

    else if (oneri == 3)
        {
            Console.WriteLine("Ne kadar saçma oldugu önemli degil. Hayallerinin peşini bırakma.");
        }

    else if (oneri == 4)
        {
            Console.WriteLine("Birisi seninle dalga geçti diye kusurların oldugunu zannetme. Sadece olman gereken yerde degilsin.");
        }
        break;

    case 3:

        Console.WriteLine("************************************");
        Console.WriteLine("İşte sana ders önerileri:");
       
        oneri = rnd.Next(1, 4);

        if (oneri == 1)
        {
            Console.WriteLine("Haftada en az 30 dakika matematik çalış. Mantıgı geliştirir.");
        }
    
        else if (oneri == 2)
        {
            Console.WriteLine("Daha anlaşılabilir olmak için her gün 15 sayfa kitap oku. Dilini geliştirir.");
        }

        else if (oneri == 3)
        {
            Console.WriteLine("Boş vakitlerinde yeni şeyler araştır. Kendini geliştirir.");
        }

        else if (oneri == 4)
        {
            Console.WriteLine("Hiç bir bilgi boşa degildir. Hepsi illa ki sana lazım olacaktır");
        }
        break;


    default:
        Console.WriteLine("Lütfen geçerli işlem giriniz.");
        break;

}}