long toplam, sayi;
toplam = 0;

Console.WriteLine("Çıkış için 0 sayısını giriniz.");
for (int i = 0; i < 40; i++)
{
    Console.Write("*");
}

    Console.WriteLine("");

while (true)
{
    Console.WriteLine("");
    Console.Write("Toplanacak sayı: ");
    sayi = Convert.ToInt32(Console.ReadLine());
    toplam += sayi;
    Console.WriteLine("");
    Console.Write("Toplam: " + toplam);

    if (sayi == 0)
    {
        Console.WriteLine("Program sonlandırıldı!");
        break;
    }
}
