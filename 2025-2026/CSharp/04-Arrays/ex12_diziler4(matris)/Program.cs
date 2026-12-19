int[,] sayilar = new int[2, 3]
{
    {10,20,30},
    {90,80,70}
};

Console.WriteLine(sayilar[0,0]);

foreach (int sayi in sayilar)
{
    Console.WriteLine(sayi);
}