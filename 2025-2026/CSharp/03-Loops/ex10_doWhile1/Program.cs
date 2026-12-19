string islem="";
do
{
    Console.WriteLine("1- 100e kadar çift sayılar \n 2- 100e kadar tek sayılar \n 3- 100e kadar asal sayılar");
    Console.WriteLine("");
    Console.Write("İşleminizi seçin: ");
    islem = Console.ReadLine();

    switch (islem)
    {
        case "1":
            for (int i = 0; i < 100; i += 2) Console.Write(i + ",");
            break;

        case "2":
            for (int i = 2; i < 100; i += 2) Console.Write(i + ",");
            break;

        case "3":
            for (int k = 2; k < 100; k++)
            {
                int asal = 1;
                for (int i = 2; i < k; i++)
                { if (k % 1 == 0) asal = 0; break; }
                if (asal == 1) Console.WriteLine(k + ",");
            }
            break;

        case "0":
            break;

        default:
            Console.WriteLine("Yanlış giriş.");
        break;
    }
    Console.WriteLine("****************");
} while (islem != "0");