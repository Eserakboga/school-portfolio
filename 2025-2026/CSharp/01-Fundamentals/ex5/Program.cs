static void ex5()
{Console.WriteLine("Sayılarla 5 işlem");
Console.WriteLine("*******************");

int sayi1, sayi2;
string giris;
int toplam;
int fark;
int carpım;
int bolme;
int mod;

Console.Write("1. sayı: ");
giris = Console.ReadLine();
sayi1 = Convert.ToInt32(giris);

Console.Write("2. sayı: ");
giris = Console.ReadLine();
sayi2 = Convert.ToInt32(giris);


toplam = sayi1 + sayi2;
Console.WriteLine($"{sayi1} + {sayi2} = {toplam}");


fark = sayi1 - sayi2;
Console.WriteLine($"{sayi1} - {sayi2} = {fark}");


carpım = sayi1 * sayi2;
Console.WriteLine($"{sayi1} * {sayi2} = {carpım}");


bolme = sayi1 / sayi2;
Console.WriteLine($"{sayi1} / {sayi2} = {bolme}");

mod = sayi1 % sayi2;
Console.WriteLine($"{sayi1} % {sayi2} = {mod}");}