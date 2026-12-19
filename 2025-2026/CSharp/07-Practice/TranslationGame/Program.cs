int dogru = 0;
int yanlis = 0;


while (true)
{

    Console.WriteLine("****************************************************");
    Console.WriteLine(" ");

    string[,] tr = new string[1, 4]
            {
    {"kitap","kalem","hayvan","pembe"}
            };

    string[,] en = new string[1, 4]
            {
    {"book","pencil","animal","pink",}
            };


    Console.Write("Bitirmek için 0a basınız \n Sırasıyla türkçesini yazınız(book,pencil,animal,pink): ");
    string secim = Console.ReadLine().ToLower();
    bool bulundu = false;
    if (secim == "0") { break; }

    for (int i = 0; i < 1; i++)
    {
        for (int k = 0; k < 4; k++)
        {
            if (tr[i, k].ToLower() == secim)
            {
                Console.WriteLine($"Doğru {tr[i, k]} = {en[i, k]}");
                bulundu = true;
                dogru++;

            }
        }
    }
    if (!bulundu)
    {
        Console.WriteLine("Yanlış");
        yanlis++;
    }
}


Console.WriteLine($"Dogru:{dogru} Yanlış:{yanlis}");