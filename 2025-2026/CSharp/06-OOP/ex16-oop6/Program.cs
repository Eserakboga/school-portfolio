class Ucgen
{
    int a;
    int b;
    int c;

    public int A
    {
        get { return a; }
        set { if (value > 0) a = value; else Console.WriteLine("Üçgenin kenarı 0'dan büyük olmalıdır."); }
    }
    public int B
    {
        get { return b; }
        set { if (value > 0) b = value; else Console.WriteLine("Üçgenin kenarı 0'dan büyük olmalıdır."); }
    }
    public int C
    {
        get { return c; }
        set { if (value > 0) c = value; else Console.WriteLine("Üçgenin kenarı 0'dan büyük olmalıdır."); }
    } 
}

class Program
{
    static void Main(string[] args)
    {
        Ucgen ucgen = new Ucgen();
        Console.WriteLine("Üçgenin kenarlarını giriniz.");
        Console.Write("Üçgenin A kenarı:");

        ucgen.A = Convert.ToInt32(Console.ReadLine());
        Console.Write("Üçgenin B kenarı:");

        ucgen.B = Convert.ToInt32(Console.ReadLine());
        Console.Write("Üçgenin C kenarı:");

        ucgen.C = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Girilen üçgenin kenarları: A Kenarı:{ucgen.A}, B Kenarı:{ucgen.B}, C Kenarı:{ucgen.C}");
        int cevre = ucgen.A + ucgen.B + ucgen.C;
        Console.WriteLine($"Girilen üçgenin çevresi: {cevre}");
    }
}
