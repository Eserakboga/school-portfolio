Console.WriteLine("Sayı asal mı değil mi?");
Console.Write("Sayınızı giriniz: ");
long sayi = Convert.ToInt64(Console.ReadLine());
bool asal = true;

for (int i = 2; i < sayi; i++)
{
    if (sayi % i == 0)
    {
        asal = false;
        break;
    }
}
if (asal == true) Console.WriteLine("Sayı asaldır.");
else Console.WriteLine("Sayı asal degildir.");