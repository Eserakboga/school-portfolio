static void ex8if3()

{string sifre = "1234";
string giris;

Console.Write("Sifrenizi giriniz: ");
giris = Console.ReadLine();

// sifre = Convert.ToInt32();

// Console.Write("Sifrenizi giriniz: ");
// giris = Convert.ToInt32(Console.ReadLine());


if (giris == sifre)
{
    Console.WriteLine("Şifreniz doğrudur");
}

else
{
    Console.WriteLine("Şifreniz yanlıştır");
}
}