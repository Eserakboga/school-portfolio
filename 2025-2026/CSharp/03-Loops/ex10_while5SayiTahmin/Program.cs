long tahmin, sayi, hak=5;
Console.WriteLine("Programa hoşgeldiniz. Bilgisayarın tuttugu sayıyı tahmin etmeye çalışınız(1-100). \nÇıkmak için 0 tuşuna basınız.");
Random rnd = new Random();
sayi = rnd.Next(1, 100);

while (true)
{
    Console.Write("Tahmininiz: ");
    tahmin = Convert.ToInt64(Console.ReadLine());

    if (tahmin == 0)
    {
        Console.WriteLine("Programınız sona erdi.");
        break;
    }

     if (sayi != tahmin)
    {
        hak -= 1;
        Console.WriteLine("Kalan hakkınız: " + hak);
    }
    if (hak == 0)
    {
        Console.WriteLine("Hakkınız bitti. Cevap: " + sayi);
        break;
    }

    if (sayi > tahmin)
        Console.WriteLine("Daha yüksek! \n");

    else if (sayi < tahmin)
        Console.WriteLine("Daha düşük! \n");

    else if (sayi == tahmin)
    {
        Console.WriteLine("Tebrikler, doğru bildiniz!!");
        break;
    }
    else Console.WriteLine("Doğru giriş yapınız.");
}
