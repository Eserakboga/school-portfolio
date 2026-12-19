static void ex2()
{Console.WriteLine("Hello, World!");
Console.WriteLine("Edit programı VS Code olacaktır!!!");
Console.WriteLine("Konumuz veri türleridir.");

int sayi;
double pi;
bool cevap;
char karakter;
string soru;
string adisoyadi;
byte sinavnotortalamasi;
sbyte borc;
double boy;
int fiyat;
string marka;
string Proglamlamadili;
string hayvan;
string meyve;

sayi=52;
pi=3.14;
//cevap=true;
cevap=false;
karakter='A';
soru="Ülkemizde hangi deniz en kuzeydedir?";
adisoyadi="Ali YOLCU";
sinavnotortalamasi=76;
borc=-60;
boy=1.80;
fiyat=100;
marka="BMW";
Proglamlamadili="C#";
hayvan="Balina";
meyve="Elma";

Console.WriteLine(sayi);
Console.WriteLine(pi);
Console.WriteLine(cevap);
Console.WriteLine(karakter);
Console.WriteLine(soru);
Console.WriteLine(adisoyadi);
Console.WriteLine(sinavnotortalamasi);
Console.WriteLine(borc);
Console.WriteLine(boy);
Console.WriteLine(fiyat);
Console.WriteLine(marka);
Console.WriteLine(Proglamlamadili);
Console.WriteLine(hayvan);
Console.WriteLine(meyve);}

static void ex3()
{Console.WriteLine("Çeviriler / Convert");
Console.WriteLine("+++++++++++++++++++++");

string a = "255";
byte bsayi;
bsayi = Convert.ToByte(a);
Console.WriteLine("Byte: " + bsayi);
Console.WriteLine("+++++++++++++++++++++");


a = "500";
int isayi;
isayi = Convert.ToInt32(a);
Console.WriteLine("int: " + isayi);
Console.WriteLine("+++++++++++++++++++++");

a = "5000,00000005";
double dsayi;
dsayi = Convert.ToDouble(a);
Console.WriteLine("double: " + dsayi);
Console.WriteLine("+++++++++++++++++++++");
}

static void ex4()
{Console.WriteLine("Dört işlem");
Console.WriteLine("*******************");
int sayi1 = 10;
int sayi2 = 5;

int toplam = sayi1 + sayi2;
Console.WriteLine("sayi1 + sayi2 = toplam");
Console.WriteLine(sayi1 + " + " + sayi2 + " = " + toplam);
Console.WriteLine($"{sayi1} + {sayi2} = {toplam}");

Console.WriteLine("*******************");
int fark = sayi1 - sayi2;
Console.WriteLine($"{sayi1} - {sayi2} = {fark}");

Console.WriteLine("*******************");
int carpım = sayi1 * sayi2;
Console.WriteLine($"{sayi1} * {sayi2} = {carpım}");

Console.WriteLine("*******************");
int bolme = sayi1 / sayi2;
Console.WriteLine($"{sayi1} / {sayi2} = {bolme}");}

static void ex5()
{
    Console.WriteLine("Sayılarla 5 işlem");
    Console.WriteLine("*******************");

    int sayi1, sayi2;
    string giris;
    int toplam;
    int fark;
    int carpım;
    int bolme;
    int mod;

    Console.Write("1. sayı: ");
    giris = Console.ReadLine();
    sayi1 = Convert.ToInt32(giris);

    Console.Write("2. sayı: ");
    giris = Console.ReadLine();
    sayi2 = Convert.ToInt32(giris);


    toplam = sayi1 + sayi2;
    Console.WriteLine($"{sayi1} + {sayi2} = {toplam}");


    fark = sayi1 - sayi2;
    Console.WriteLine($"{sayi1} - {sayi2} = {fark}");


    carpım = sayi1 * sayi2;
    Console.WriteLine($"{sayi1} * {sayi2} = {carpım}");


    bolme = sayi1 / sayi2;
    Console.WriteLine($"{sayi1} / {sayi2} = {bolme}");

    mod = sayi1 % sayi2;
    Console.WriteLine($"{sayi1} % {sayi2} = {mod}");
}

static void ex6()
{Console.WriteLine("Vize notu ortalama hesaplama");
Console.Write("******************************");

int vize, final;
string giris;
int ortalama;
int vize40;
int final60;
string ad;
string soyad;
string adsoyad;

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

Console.Write("******************************");}

static void ex7()
{Console.WriteLine("TYT net hesaplaması");
Console.WriteLine("****************************");

string ad, soyad, adsoyad, giris;
double matdogru, turkcedogru, matyanlıs, turkceyanlıs, matnet, turkcenet;

Console.Write("Lütfen adınızı giriniz: ");
ad = Console.ReadLine();

Console.Write("Lütfen soyadınızı giriniz: ");
soyad = Console.ReadLine();

adsoyad = ad + " " + soyad;

Console.WriteLine("****************************");

Console.Write("Lütfen Matematik dogru sayısını giriniz: ");
giris = Console.ReadLine();
matdogru = Convert.ToInt32(giris);

Console.Write("Lütfen Matematik yanlıs sayısını giriniz: ");
giris = Console.ReadLine();
matyanlıs = Convert.ToInt32(giris);

Console.WriteLine("****************************");

Console.Write("Lütfen Türkçe dogru sayısını giriniz: ");
giris = Console.ReadLine();
turkcedogru = Convert.ToInt32(giris);

Console.Write("Lütfen Türkçe yanlıs sayısını giriniz: ");
giris = Console.ReadLine();
turkceyanlıs = Convert.ToInt32(giris);

Console.WriteLine("****************************");
Console.WriteLine("****************************");
Console.WriteLine("****************************");

Console.WriteLine("Ad soyad: " + adsoyad);

Console.WriteLine("****************************");

Console.WriteLine("Matematik doğru sayısı: " + matdogru);
Console.WriteLine("Matematik yanlış sayısı: " + matyanlıs);

Console.WriteLine("****************************");

matnet = matdogru - matyanlıs / 4;
Console.WriteLine("Matematik netiniz: " + matnet);

Console.WriteLine("****************************");

Console.WriteLine("Türkçe doğru sayısı: " + turkcedogru);
Console.WriteLine("Türkçe yanlıs sayısı: " + turkceyanlıs);

Console.WriteLine("****************************");

turkcenet = turkcedogru - turkceyanlıs / 4;
Console.WriteLine("Türkçe netiniz: " + turkcenet);}

static void ex8if()
{
    int yas = 18;

    if (yas >= 18)
    {
        Console.WriteLine("Askere gidebilir");
    }
}

static void ex8if2()

{
    int sayi;
    Console.Write("Sayınızı giriniz: ");
    sayi = Convert.ToInt32(Console.ReadLine());

    if (sayi > 0)
    {
        Console.WriteLine("Sayı Pozitiftir.");
    }

    else
    {
        Console.WriteLine("Sayı Pozitif degildir.");
    }
}

static void ex8if3()

{
    string sifre = "1234";
    string giris;

    Console.Write("Sifrenizi giriniz: ");
    giris = Console.ReadLine();

    // sifre = Convert.ToInt32();

    // Console.Write("Sifrenizi giriniz: ");
    // giris = Convert.ToInt32(Console.ReadLine());


    if (giris == sifre)
    {
        Console.WriteLine("Şifreniz doğrudur");
    }

    else
    {
        Console.WriteLine("Şifreniz yanlıştır");
    }
}

static void ex8if4()

{
    Console.Write("Sayınızı giriniz: ");

    int sayi = Convert.ToInt32(Console.ReadLine());

    int cevap = sayi % 2;

    if (cevap == 0)
    {
        Console.WriteLine("Sayı çifttir.");
    }

    else
    {
        Console.WriteLine("Sayı tektir.");
    }
}

static void ex8if5()
{
    int not1, not2, ortalama;


    Console.Write("1. notunuzu giriniz: ");
    not1 = Convert.ToInt32(Console.ReadLine());

    Console.Write("2. notunuzu giriniz: ");
    not2 = Convert.ToInt32(Console.ReadLine());

    ortalama = (not1 + not2) / 2;

    if (ortalama >= 50)
    {
        Console.WriteLine("Ortalamanız: " + ortalama);
        Console.WriteLine("Geçti.");
    }

    else
    {
        Console.WriteLine("Ortalamanız: " + ortalama);
        Console.WriteLine("kaldı");
    }
}

static void ex8if6()
{
    int yas;
    string cinsiyet;


    Console.Write("Lütfen yaşınızı giriniz: ");
    yas = Convert.ToInt32(Console.ReadLine());

    Console.Write("Lütfen cinsiyetinizi giriniz (erkek/kadın): ");
    cinsiyet = Console.ReadLine();

    if (yas >= 18 && cinsiyet == "erkek")
    {
        Console.WriteLine("Askere gidebilir");
    }


    else
    {
        Console.WriteLine("Askere gidemez");
    }
}

static void ex8if7()
{
    int sayi;

    Console.Write("Lütfen sayınızı giriniz: ");
    sayi = Convert.ToInt32(Console.ReadLine());

    if (sayi > 0)
    {
        Console.WriteLine("Sayı pozitiftir");
    }

    else if (sayi < 0)
    {
        Console.WriteLine("Sayı negatiftir");
    }

    else
    {
        Console.WriteLine("sayı notrdur");
    }
}

static void ex8if8()
{
    int puan;

    Console.Write("Lütfen puanınızı giriniz: ");
    puan = Convert.ToInt32(Console.ReadLine());

    if (puan > 100)
    {
        Console.WriteLine("Geçersiz not.");
    }

    else if (puan >= 85)
    {
        Console.WriteLine("A");
    }

    else if (puan >= 70)
    {
        Console.WriteLine("B");
    }

    else if (puan >= 60)
    {
        Console.WriteLine("C");
    }

    else if (puan >= 50)
    {
        Console.WriteLine("D");
    }

    else if (puan >= 25)
    {
        Console.WriteLine("E");
    }

    else if (puan >= 0)
    {
        Console.WriteLine("F");
    }

    else
    {
        Console.WriteLine("Geçersiz not.");
    }
}

static void ex8if9()
{
    int puan;

    Console.Write("Lütfen puanınızı giriniz: ");
    puan = Convert.ToInt32(Console.ReadLine());

    if (puan >= 85 && puan <= 100)
    {
        Console.WriteLine("A");
    }

    if (puan >= 70 && puan <= 85)
    {
        Console.WriteLine("B");
    }

    if (puan >= 60 && puan <= 70)
    {
        Console.WriteLine("C");
    }

    if (puan >= 50 && puan <= 60)
    {
        Console.WriteLine("D");
    }

    if (puan >= 25 && puan <= 50)
    {
        Console.WriteLine("E");
    }

    if (puan >= 0 && puan <= 25)
    {
        Console.WriteLine("F");
    }
}

static void ex8if10()
{
    int fiyat, kargo;
    string hacim;

    // Console.Write("Hacminizi girin: ");
    // hacim = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Hacmi girin (büyük/küçük)");
    hacim = Console.ReadLine();

    Console.Write("sepet fiyatını girin: ");
    fiyat = Convert.ToInt32(Console.ReadLine());

    kargo = 10;

    if (fiyat < 1000 && hacim == "küçük")
    {
        Console.WriteLine("Alışveris yapabilirsiniz");
        {
            if (fiyat > 1000 && hacim == "küçük")
                Console.WriteLine("alısveris yapabilirsiniz, Kargo paraso dahil: " + kargo);
        }

    }

    else
    {
        Console.WriteLine("alışveriş yapamazsınız.");
    }
}

static void ex8if11()
{
    double vki, kilo, boy;

    Console.Write("Lütfen kilonuzu giriniz: ");
    kilo = Convert.ToDouble(Console.ReadLine());


    Console.Write("Lütfen boyunuzu giriniz: ");
    boy = Convert.ToDouble(Console.ReadLine());

    vki = kilo / (boy * boy);

    Console.WriteLine("************************");

    Console.WriteLine("Vücut kilo endeksiniz: " + vki);

    if (vki < 18.5)
    {
        Console.WriteLine("Zayıf");
    }

    else if (18.5 <= vki && vki < 25)
    {
        Console.WriteLine("Normal");
    }

    else if (25 <= vki && vki < 30)
    {
        Console.WriteLine("Kilolu");
    }

    else if (vki >= 30)
    {
        Console.WriteLine("Obez");
    }

    else
    {
        Console.WriteLine("Geçerli giriniz.");
    }
}

static void ex8if12()
{
    double benzin, dizel, lpg, tutar, miktar, bakiye, eksik;
    string secim;

    benzin = 53.59;
    dizel = 54.53;
    lpg = 28.14;

    Console.WriteLine("*****************************");
    Console.Write("Mecvut paranızı giriniz: ");
    bakiye = Convert.ToDouble(Console.ReadLine());

    Console.Write("İstediginiz yakıt türünü seciniz (LPG ,DİZEL, BENZİN) (hepsi büyük): ");
    secim = Console.ReadLine();

    Console.Write("Kaç litre almak istedigini yazın: ");
    miktar = Convert.ToDouble(Console.ReadLine());

    if (secim == "LPG")
    {
        tutar = lpg * miktar;

        if (tutar > bakiye)
        {
            Console.WriteLine("*****************************");
            eksik = tutar - bakiye;
            Console.WriteLine("Yetersiz bakiye");
            Console.WriteLine("Bakiye: " + bakiye);
            Console.WriteLine("Eksik miktar: " + eksik);
            Console.WriteLine("Yetersiz bakiye");
        }
        else
        {
            Console.WriteLine("*****************************");
            bakiye = bakiye - tutar;
            Console.WriteLine("Yakıt alma işlemi başarılı.");
            Console.WriteLine("İşlem tutarı: " + tutar);
            Console.WriteLine("Kalan bakiyeniz: " + bakiye);
        }
    }

    else if (secim == "DİZEL")
    {
        tutar = dizel * miktar;

        if (tutar > bakiye)
        {
            Console.WriteLine("*****************************");
            eksik = tutar - bakiye;
            Console.WriteLine("Yetersiz bakiye");
            Console.WriteLine("Bakiye: " + bakiye);
            Console.WriteLine("Eksik miktar: " + eksik);
            Console.WriteLine("Yetersiz bakiye");
        }
        else
        {
            Console.WriteLine("*****************************");
            bakiye = bakiye - tutar;
            Console.WriteLine("Yakıt alma işlemi başarılı.");
            Console.WriteLine("İşlem tutarı: " + tutar);
            Console.WriteLine("Kalan bakiyeniz: " + bakiye);
        }
        tutar = dizel * miktar;
    }


    else if (secim == "BENZİN")
    {
        tutar = benzin * miktar;

        if (tutar > bakiye)
        {
            eksik = tutar - bakiye;
            Console.WriteLine("*****************************");
            Console.WriteLine("Yetersiz bakiye");
            Console.WriteLine("Bakiye: " + bakiye);
            Console.WriteLine("Eksik miktar: " + eksik);
            Console.WriteLine("Yetersiz bakiye");
        }
        else
        {
            bakiye = bakiye - tutar;
            Console.WriteLine("*****************************");
            Console.WriteLine("Yakıt alma işlemi başarılı.");
            Console.WriteLine("İşlem tutarı: " + tutar);
            Console.WriteLine("Kalan bakiyeniz: " + bakiye);
        }
    }

    else if (false)
    {
        Console.WriteLine("*****************************");
        Console.WriteLine("Geçerli seçenek giriniz.");
    }
}

