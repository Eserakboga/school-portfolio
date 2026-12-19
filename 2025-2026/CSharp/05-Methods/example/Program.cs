Console.WriteLine("Yazın: ");
var bir = Console.ReadLine();

Console.WriteLine("***********************");
Console.WriteLine("Yazınız: " + bir);

//fonksiyon örnek
    static int KareAl(int sayi)
    {
        return sayi * sayi;
    }

    static void Main()
    {
        Console.Write("Sayı gir: ");
        int sayi = Convert.ToInt32(Console.ReadLine());

        int sonuc = KareAl(sayi);

        Console.WriteLine("Sonuç: " + sonuc);
    }


//enbüyük + ortalama
int[] sayilar = new int[5];
int toplam = 0;

for (int i = 0; i < 5; i++)
{
    sayilar[i] = Convert.ToInt32(Console.ReadLine());
    toplam += sayilar[i];
}

int enBuyuk = sayilar[0];

for (int i = 1; i < 5; i++)
{
    if (sayilar[i] > enBuyuk)
        enBuyuk = sayilar[i];
}

Console.WriteLine("En büyük: " + enBuyuk);
Console.WriteLine("Ortalama: " + (toplam / 5));

//harf sayma
string kelime = Console.ReadLine();
int sayac = 0;

for (int i = 0; i < kelime.Length; i++)
{
    if (kelime[i] == 'a')
        sayac++;
}

Console.WriteLine("a sayısı: " + sayac);


//ceviri
string[] eng = { "apple", "book", "car" };
string[] tr = { "elma", "kitap", "araba" };

Console.Write("Kelime gir: ");
string giris = Console.ReadLine();

for (int i = 0; i < eng.Length; i++)
{
    if (giris == eng[i])
    {
        Console.WriteLine(tr[i]);
    }
}


//asmaca
string gizliKelime = "masa";
string harf = Console.ReadLine();

bool varMi = false;

for (int i = 0; i < gizliKelime.Length; i++)
{
    if (gizliKelime[i].ToString() == harf)
    {
        varMi = true;
    }
}

if (varMi)
    Console.WriteLine("Var");
else
    Console.WriteLine("Yok");