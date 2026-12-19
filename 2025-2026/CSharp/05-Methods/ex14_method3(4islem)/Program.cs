static int AlSayi()
{
    
    return Convert.ToInt32(Console.ReadLine());
}

static string Al()
{
    return Console.ReadLine();}

static void YazLn(string ifade2)
{
    Console.WriteLine(ifade2);
}

static void Yaz(string ifade)
{
    Console.Write(ifade);
}

static void toplama()
{
    Yaz("1. Sayınızı giriniz: ");
    int sayi1 = AlSayi();
    Yaz("2. Sayınızı giriniz: ");
    int sayi2 = AlSayi();
    int toplam = sayi1 + sayi2;
    YazLn($"{sayi1.ToString()} + {sayi2.ToString()} = {toplam.ToString()}");
}

static void fark()
{
    Yaz("1. Sayınızı giriniz: ");
    int sayi1 = AlSayi();
    Yaz("2. Sayınızı giriniz: ");
    int sayi2 = AlSayi();
    int toplam = sayi1 - sayi2;
    YazLn($"{sayi1.ToString()} - {sayi2.ToString()} = {toplam.ToString()}");
}

static void bolme()
{
    Yaz("1. Sayınızı giriniz: ");
    int sayi1 = AlSayi();
    Yaz("2. Sayınızı giriniz: ");
    int sayi2 = AlSayi();
    int toplam = sayi1 / sayi2;
    YazLn($"{sayi1.ToString()} / {sayi2.ToString()} = {toplam.ToString()}");
}

static void carpım()
{
    Yaz("1. Sayınızı giriniz: ");
    int sayi1 = AlSayi();
    Yaz("2. Sayınızı giriniz: ");
    int sayi2 = AlSayi();
    int toplam = sayi1 * sayi2;
    YazLn($"{sayi1.ToString()} * {sayi2.ToString()} = {toplam.ToString()}");
}

static void modalma(int a, int b)
{

    int toplam = a % b;
    YazLn($"{a.ToString()} % {b.ToString()} = {toplam.ToString()}");
}

Yaz("İşleminizi seçiniz(+,-,/,*,%): ");
string secim = Al();

if (secim == "+")
    toplama();

else if (secim == "-")
    fark();

else if (secim == "/")
    bolme();

else if (secim == "*")
    carpım();

else if (secim == "%")
modalma(20, 10);
