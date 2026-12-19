static void ex8if7()
{int sayi;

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