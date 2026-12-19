static string ceviri(string secme, string giris)
{
    string bitmis="";
    string[] eng = { "one", "book", "pencil", "white", "black" };
    string[] tr = { "bir", "kitap", "kalem", "beyaz", "siyah" };

    if (secme == "1")
    {
        for (int i = 0; i < eng.Length; i++)
        {
            if (giris == eng[i])
            {
                bitmis = tr[i].ToString();
                break;
            }
        }
    }

    else if (secme == "2")
    {
        for (int i = 0; i < tr.Length; i++)
        {
            if (giris == tr[i])
            {
                bitmis = eng[i].ToString();
                break;
            }
        }
    }
    return bitmis;
}

Console.Write("1 En->Tr\n2 Tr->En\nSecimini gir: ");
string secme = Console.ReadLine();

Console.Write("Kelime gir: ");
string giris = Console.ReadLine();

Console.WriteLine(ceviri(secme, giris).ToString());