static void yaz(string ifade, int satir=0)
{
    Console.WriteLine(ifade);
    switch (satir)
    {
        case 0:
            Console.Write(ifade);
            break;

        case 1:
            Console.WriteLine(ifade);
            break;
    }
}

yaz("merhaba");
yaz("İsminiz: ");
string isim = Console.ReadLine();
yaz("Merhaba " + isim, 1);