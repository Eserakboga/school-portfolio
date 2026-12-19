static void ex8if4()

{Console.Write("Sayınızı giriniz: ");

int sayi = Convert.ToInt32(Console.ReadLine());

int cevap = sayi % 2;

if (cevap == 0)
{
    Console.WriteLine("Sayı çifttir.");
}

else
{
    Console.WriteLine("Sayı tektir.");
}}