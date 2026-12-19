static void ex7()
{Console.WriteLine("TYT net hesaplaması");
Console.WriteLine("****************************");

string ad, soyad, adsoyad, giris;
double matdogru, turkcedogru, matyanlıs, turkceyanlıs, matnet, turkcenet;

Console.Write("Lütfen adınızı giriniz: ");
ad = Console.ReadLine();

Console.Write("Lütfen soyadınızı giriniz: ");
soyad = Console.ReadLine();

adsoyad = ad + " " + soyad;

Console.WriteLine("****************************");

Console.Write("Lütfen Matematik dogru sayısını giriniz: ");
giris = Console.ReadLine();
matdogru = Convert.ToInt32(giris);

Console.Write("Lütfen Matematik yanlıs sayısını giriniz: ");
giris = Console.ReadLine();
matyanlıs = Convert.ToInt32(giris);

Console.WriteLine("****************************");

Console.Write("Lütfen Türkçe dogru sayısını giriniz: ");
giris = Console.ReadLine();
turkcedogru = Convert.ToInt32(giris);

Console.Write("Lütfen Türkçe yanlıs sayısını giriniz: ");
giris = Console.ReadLine();
turkceyanlıs = Convert.ToInt32(giris);

Console.WriteLine("****************************");
Console.WriteLine("****************************");
Console.WriteLine("****************************");

Console.WriteLine("Ad soyad: " + adsoyad);

Console.WriteLine("****************************");

Console.WriteLine("Matematik doğru sayısı: " + matdogru);
Console.WriteLine("Matematik yanlış sayısı: " + matyanlıs);

Console.WriteLine("****************************");

matnet = matdogru - matyanlıs / 4;
Console.WriteLine("Matematik netiniz: " + matnet);

Console.WriteLine("****************************");

Console.WriteLine("Türkçe doğru sayısı: " + turkcedogru);
Console.WriteLine("Türkçe yanlıs sayısı: " + turkceyanlıs);

Console.WriteLine("****************************");

turkcenet = turkcedogru - turkceyanlıs / 4;
Console.WriteLine("Türkçe netiniz: " + turkcenet);}
