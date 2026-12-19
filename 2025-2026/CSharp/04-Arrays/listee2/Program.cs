while (true)
{
    Console.WriteLine("****************************************************");
    Console.Write("Hoş geldiniz \n1- Elemanları adetleriyle beraber listele \n2- Eleman ara \nSeciminiz: ");
    int secim = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(" ");

    string[,] eleman = new string[2, 3]
            {
    {"mehmet","mahmut","ali"},
    {"eser","cesur","efe"}
            };

    int[,] adeti = new int[2, 3]
            {
    {2,4,2},
    {1,3,5}
            };

    switch (secim)
    {
        case 1:

            for (int i = 0; i < 2; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    Console.WriteLine($"Eleman: {eleman[i, k]} \n Kaç adet: {adeti[i, k]}\n");
                }
            }
            break;


        case 2:

            Console.Write("Aramak istediğiniz elemanı yazın: ");
            string aranan = Console.ReadLine().ToLower();
            bool bulundu = false;

            for (int i = 0; i < 2; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    if (eleman[i, k].ToLower() == aranan)
                    { 
                        Console.WriteLine($"Eleman var: {eleman[i, k]} - adeti: {adeti[i, k]}");
                        bulundu = true;
                        break;
                    }
                }
            }

            if (!bulundu)
                Console.WriteLine("Eleman yok.");
            break;


    }
}