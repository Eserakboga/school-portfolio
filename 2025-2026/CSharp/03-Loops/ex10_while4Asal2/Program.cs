Console.WriteLine("Sayı asal mı değil mi?");
Console.Write("Sayınızı giriniz: ");
long sayi = Convert.ToInt64(Console.ReadLine());
bool asal = sayi >= 2;
int i = 2;
while (asal && i <= sayi / i)
{
    if (sayi % i == 0)
        asal = false;
    i++;
}
Console.WriteLine(asal ? "Sayı asaldır." : "Sayı asal değildir.");
