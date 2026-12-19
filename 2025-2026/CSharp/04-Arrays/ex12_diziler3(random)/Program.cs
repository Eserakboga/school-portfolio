int[] sayilar = new int[10];
int enBuyuk = sayilar[0];
Random rnd = new Random();

for (int i = 0; i <= 9; i++)
{
    int not1 = rnd.Next(0, 100);
    sayilar[i] = not1;
    Console.WriteLine($"{i + 1}.Not: {sayilar[i]}");
}

Console.WriteLine("****************************");

foreach (int sayi in sayilar) 
{
    if (sayi > enBuyuk) enBuyuk = sayi;      
}

Console.WriteLine("En büyük sayı: " + enBuyuk);