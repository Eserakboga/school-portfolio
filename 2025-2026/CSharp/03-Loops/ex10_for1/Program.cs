int toplam = 0;
for (int i = 0; i <= 10; i += 2)
{
    Console.WriteLine("Eser");

    if (i % 2 == 0)
    {
        Console.WriteLine("çift sayıların karesi: " + i * i);
    }
    else
    {
        Console.WriteLine("sayı: " + i);
    }

    toplam += 1;
    Console.WriteLine(toplam);
}