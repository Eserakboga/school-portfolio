static void ex8if9()
{int puan;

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