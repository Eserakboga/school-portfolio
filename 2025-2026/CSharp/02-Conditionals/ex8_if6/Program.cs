static void ex8if6()
{int yas;
string cinsiyet;


Console.Write("Lütfen yaşınızı giriniz: ");
yas = Convert.ToInt32(Console.ReadLine());

Console.Write("Lütfen cinsiyetinizi giriniz (erkek/kadın): ");
cinsiyet = Console.ReadLine();

if (yas >= 18 && cinsiyet == "erkek")
{
    Console.WriteLine("Askere gidebilir");
}


else
{
    Console.WriteLine("Askere gidemez");
}}