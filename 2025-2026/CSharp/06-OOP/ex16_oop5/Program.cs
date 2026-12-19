class Dortgen
{
    int a;
    int b;

    public int A
    {
        get { return a; }
        set { if (value > 0) a = value; else Console.WriteLine("Dörtgenin kenarı 0'dan büyük olmalıdır."); }
    }
    public int B
    {
        get { return b; }
        set { if (value > 0) b = value; else Console.WriteLine("Dörtgenin kenarı 0'dan büyük olmalıdır."); }
    }

}

class Program
{
    static void Main(string[] args)
    {
        Dortgen dortgen = new Dortgen();
        Console.WriteLine("Dörtgenin kenarlarını giriniz.");
        Console.Write("Dörtgenin A kenarı: ");
        dortgen.A = Convert.ToInt32(Console.ReadLine());

        Console.Write("Dörtgenin B kenarı: ");
        dortgen.B = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Girilen dörtgenin kenarları: A Kenarı:{dortgen.A}, B Kenarı:{dortgen.B}, Çevresi: {(dortgen.A+dortgen.B)*2}, Alanı: {dortgen.A*dortgen.B}");
    }
}
