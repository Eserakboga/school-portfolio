static void ex8if8()
{int puan;

Console.Write("Lütfen puanınızı giriniz: ");
puan = Convert.ToInt32(Console.ReadLine());

if (puan > 100)
{
    Console.WriteLine("Geçersiz not.");
}

else if (puan >= 85)
{
    Console.WriteLine("A");
}

else if (puan >= 70)
{
    Console.WriteLine("B");
}

else if (puan >= 60)
{
    Console.WriteLine("C");
}

else if (puan >= 50)
{
    Console.WriteLine("D");
}

else if (puan >= 25)
{
    Console.WriteLine("E");
}

else if (puan >= 0)
{
    Console.WriteLine("F");
}

else
{
    Console.WriteLine("Geçersiz not.");
}}