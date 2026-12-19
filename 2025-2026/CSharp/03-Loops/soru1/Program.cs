static void faktoriyel()
{
    long farktoriyel = 1, sayi, sayac = 1;
    Console.WriteLine("Programı bitirmek için 0 sayısını giriniz.");
    while (true)
    {


        Console.Write("Faktöriyele almak istediginiz sayıyı girin: ");
        sayi = Convert.ToInt64(Console.ReadLine());
        while (sayac <= sayi)
        {
            farktoriyel = farktoriyel * sayac;
            sayac++;
        }
        Console.WriteLine(sayi + " Sayısının faktoriyeli: " + farktoriyel + "\n");

        if (sayi == 0)
        {
            Console.WriteLine("Program sonlandırıldı!");
            break;
        }

    }
}

faktoriyel();