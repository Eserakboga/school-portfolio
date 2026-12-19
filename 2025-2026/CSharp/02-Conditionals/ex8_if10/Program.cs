static void ex8if10()
{int fiyat, kargo;
string hacim;

// Console.Write("Hacminizi girin: ");
// hacim = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Hacmi girin (büyük/küçük)");
hacim = Console.ReadLine();

Console.Write("sepet fiyatını girin: ");
fiyat = Convert.ToInt32(Console.ReadLine());

kargo = 10;

if (fiyat < 1000 && hacim == "küçük")
{
    Console.WriteLine("Alışveris yapabilirsiniz");
    {
        if (fiyat > 1000 && hacim == "küçük")
            Console.WriteLine("alısveris yapabilirsiniz, Kargo paraso dahil: " + kargo);
    }

}

else
{
    Console.WriteLine("alışveriş yapamazsınız.");
}}