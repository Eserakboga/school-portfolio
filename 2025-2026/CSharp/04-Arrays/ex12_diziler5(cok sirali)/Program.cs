int enbuyuk;
int[,] sayilar = new int[2, 3]
{
    {10,20,31},
    {90,80,70}
};


for (int i = 0; i <= 1; i++)
{
    enbuyuk = sayilar[i, 0];
for (int k = 0; k <= 2; k++)
    {
        if (enbuyuk < sayilar[i, k])
            enbuyuk = sayilar[i, k];
    }
    Console.WriteLine($"{i + 1}. satırda ki en büyük sayı: {enbuyuk}");
}