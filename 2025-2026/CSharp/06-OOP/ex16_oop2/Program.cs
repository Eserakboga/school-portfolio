
public class okulhesaplari
{
    public int diziOrtalama(int[] notlar)
    {
        int toplam = 0;

        foreach (int n in notlar)
        {
            toplam += n;
        }

        return toplam / notlar.Length;
    }

    public string gectimi(int[] notlar)
    {
        int ort = diziOrtalama(notlar);

        if (ort >= 50)
            return "geçti";
        else
            return "kaldı";
    }

    public void besislem(string islem, int sayi1, int sayi2)
    {
        if (islem == "+")
            Console.WriteLine(sayi1 + sayi2);
        else if (islem == "-")
            Console.WriteLine(sayi1 - sayi2);
        else if (islem == "*")
            Console.WriteLine(sayi1 * sayi2);
        else if (islem == "/")
            Console.WriteLine(sayi1 / sayi2);
        else if (islem == "%")
            Console.WriteLine(sayi1 % sayi2);
    }
}

class Program
{
    static void Main()
    {
        okulhesaplari hesap = new okulhesaplari();

        Console.Write("Secim (1-ortalama, 2-geçti/kaldı, 3-islem): ");
        int secim = Convert.ToInt32(Console.ReadLine());

        if (secim == 1 || secim == 2)
        {
            Console.Write("Kaç not gireceksin: ");
            int adet = Convert.ToInt32(Console.ReadLine());

            int[] notlar = new int[adet];

            for (int i = 0; i < notlar.Length; i++)
            {
                Console.Write((i + 1) + ". not: ");
                notlar[i] = Convert.ToInt32(Console.ReadLine());
            }

            if (secim == 1)
            {
                int ort = hesap.diziOrtalama(notlar);
                Console.WriteLine("Ortalama: " + ort);
            }
            else
            {
                Console.WriteLine(hesap.gectimi(notlar));
            }
        }
        else if (secim == 3)
        {
            Console.Write("İşlem seç (+ - * / %): ");
            string islem = Console.ReadLine();

            Console.Write("1. sayı: ");
            int s1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("2. sayı: ");
            int s2 = Convert.ToInt32(Console.ReadLine());

            hesap.besislem(islem, s1, s2);
        }
    }
}
