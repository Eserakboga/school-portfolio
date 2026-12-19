int[] sayilar = new int[10];
int enBuyuk = sayilar[0];

Console.WriteLine("Sırasıyla Notları belirleyiniz.");

for (int i = 0; i <= 9; i++)
{
    Console.WriteLine("*****************************");
    Console.Write($"{i + 1}.Not: ");
    sayilar[i] = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"{i + 1}.Notunuz: {sayilar[i]}");
}

Console.WriteLine("**************************");
Console.WriteLine("girdiginiz Notlar: ");
for (int i = 0; i <= 9; i++) Console.WriteLine($"{i + 1}.Not: {sayilar[i]}");

Console.WriteLine("****************************");

foreach (int sayi in sayilar) 
{
    if (sayi > enBuyuk) enBuyuk = sayi;
}

Console.WriteLine("En büyük sayı: " + enBuyuk);