static void ex8if11()
{double vki, kilo, boy;

Console.Write("Lütfen kilonuzu giriniz: ");
kilo = Convert.ToDouble(Console.ReadLine());


Console.Write("Lütfen boyunuzu giriniz: ");
boy = Convert.ToDouble(Console.ReadLine());

vki = kilo / (boy * boy);

Console.WriteLine("************************");

Console.WriteLine("Vücut kilo endeksiniz: " + vki);

if (vki < 18.5)
{
    Console.WriteLine("Zayıf");
}

else if (18.5 <= vki && vki < 25)
{
    Console.WriteLine("Normal");
}

else if (25 <= vki && vki < 30)
{
    Console.WriteLine("Kilolu");
}

else if (vki >= 30)
{
    Console.WriteLine("Obez");
}

else
{
    Console.WriteLine("Geçerli giriniz.");
}}