static void ex8if5()
{int not1, not2, ortalama;


Console.Write("1. notunuzu giriniz: ");
not1 = Convert.ToInt32(Console.ReadLine());

Console.Write("2. notunuzu giriniz: ");
not2 = Convert.ToInt32(Console.ReadLine());

ortalama = (not1 + not2) / 2;

if (ortalama >= 50)
{
    Console.WriteLine("Ortalamanız: " + ortalama);
    Console.WriteLine("Geçti.");
}

else
{
    Console.WriteLine("Ortalamanız: " + ortalama);
    Console.WriteLine("kaldı");
}}