static string Al(){
    Console.Write("String girişinizi yapınız: ");
    return Console.ReadLine();}

static int AlSayi()
{
    Console.Write("Sayı girişinizi yapınız: ");
    return Convert.ToInt32(Console.ReadLine());
}

static void YazLn(string ifade2){
    Console.WriteLine(ifade2);}

static void Yaz(string ifade)
{
    Console.Write(ifade);
}

static string Metin(int ifade)
{
    return Convert.ToString(ifade);
}

static int Randomsayi(int bitis)
{
    Random rnd = new Random();
    int Rsayi = rnd.Next(1, bitis);
    return Rsayi;
}

static void Oyun(int hak, int bitis)
{
    int Rastgele = Randomsayi(bitis);


    while (hak > 0)
    {
    YazLn("*******************");

        int Tahmin = AlSayi();

        if (Tahmin == Rastgele)
        {
            YazLn($"Kazandın! {hak} hakkın kalmıştı.");
            return;
        }

        hak--;

        if (hak > 0)
        {
            if (Tahmin < Rastgele)
                YazLn($"Daha büyük bir sayı tahmin et. Kalan hak: {hak}");
            else
                YazLn($"Daha küçük bir sayı tahmin et. Kalan hak: {hak}");
        }
        else
        {
            YazLn($"Tüm haklar bitti. Tutulan sayı: {Rastgele}");
        }
    }
}




YazLn("Üst sınırı gir");
int bitis = AlSayi();
YazLn("*******************");
YazLn("Hak sayısını gir");
int hak = AlSayi();

Oyun(hak, bitis);