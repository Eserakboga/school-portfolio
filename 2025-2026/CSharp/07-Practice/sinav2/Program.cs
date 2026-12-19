Console.Write("1. yada 2. secenegi secin.\n1. En küçük eleman\n2. En büyük eleman\n seciminiz: ");
int secim = Convert.ToInt32(Console.ReadLine());
int[] sayilar = { 20, 21, 452, 42, 562 };



static int islemler(int[] sayilar, int secim)
{
    int toplam = 0;
    for (int i = 0; i < 5; i++)
    {
        toplam += sayilar[i];
    }

    if (secim == 2)
    {
        int enBuyuk = sayilar[0];
        for (int i = 1; i < 5; i++)
        {
            if (sayilar[i] > enBuyuk)
                enBuyuk = sayilar[i];
        }
        return Convert.ToInt32(enBuyuk);
    }

    else if (secim == 1)
    {
        int enKucuk = sayilar[0];
        for (int i = 1; i < 5; i++)
        {
            if (sayilar[i] < enKucuk)
                enKucuk = sayilar[i];
        }
        return Convert.ToInt32(enKucuk);
    }

    else
    {
        return -1;
    }
}



Console.WriteLine(Convert.ToInt32(islemler(sayilar, secim)));