static void ex6()
{Console.WriteLine("Vize notu ortalama hesaplama");
Console.Write("******************************");

int vize, final;
string giris;
int ortalama;
int vize40;
int final60;
string ad;
string soyad;
string adsoyad;

Console.Write("Adınızı giriniz: ");
ad = Console.ReadLine();

Console.Write("Soyadınızı giriniz: ");
soyad = Console.ReadLine();

adsoyad = ad + " " + soyad;

Console.Write("Vize notunuzu giriniz: ");
giris = Console.ReadLine();
vize = Convert.ToInt32(giris);

Console.Write("Final notunuzu giriniz: ");
giris = Console.ReadLine();
final = Convert.ToInt32(giris);

Console.Write("******************************");

Console.WriteLine("Vize notunuz: " + vize);
Console.WriteLine("Final notunuz: " + final);

vize40 = (vize / 10) * 4;
Console.WriteLine($"Vize notunuzun %40ı: " + vize40);

final60 = (final / 10) * 6;
Console.WriteLine("Vize notunuzun %60ı: " + final60);

ortalama = vize40 + final60;
Console.WriteLine("Sayın " + adsoyad + " ortalamanız: " + ortalama);

Console.Write("******************************");}
