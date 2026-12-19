static void ex8if12()
{double benzin, dizel, lpg, tutar, miktar, bakiye, eksik;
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
    }    tutar = dizel * miktar;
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
}}