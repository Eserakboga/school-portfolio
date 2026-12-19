
// Console.Write("Başlangıç gir: ");
// int baslangic = Convert.ToInt32(Console.ReadLine());

// Console.Write("Bitiş gir: ");
// int bitis = Convert.ToInt32(Console.ReadLine());

// Console.Write("Aralık gir: ");
// int artis = Convert.ToInt32(Console.ReadLine());

// int toplam = 0;

// for (int i = baslangic; i <= bitis; i = i + artis)
// {
//     Console.Write(i + " ");
//     toplam = toplam + i;
// }

// Console.WriteLine();
// Console.WriteLine($"Toplam: {toplam}");


static int Topla(int baslangic, int bitis, int artis)
{
    int toplam = 0;

    for (int i = baslangic; i <= bitis; i = i + artis)
    {
        Console.Write(i + " ");
        toplam = toplam + i;
    }

    return toplam;
}


Console.Write("Başlangıç gir: ");
int baslangic = Convert.ToInt32(Console.ReadLine());

Console.Write("Bitiş gir: ");
int bitis = Convert.ToInt32(Console.ReadLine());

Console.Write("Aralık gir: ");
int artis = Convert.ToInt32(Console.ReadLine());

int sonuc = Topla(baslangic, bitis, artis);

Console.WriteLine();
Console.WriteLine("Toplam: " + sonuc);