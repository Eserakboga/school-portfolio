class dortgen
{
    int a, b;

    public int dortgenCevre(int a, int b)
    {
        this.a = a;
        this.b = b;
        int cevre = 2 * (a + b);
        return cevre;
    }

    public int dortgenAlan(int a, int b)
    {
        this.a = a;
        this.b = b;
        int alan = a*b;
        return alan;
    }
}


class Program
{
    static void Main(string[] args)
    {
        dortgen d1 = new dortgen();
        int a, b, cevre, alan;

        Console.WriteLine("Dortgen Hesapları\n************");

        Console.Write("a kenarı: ");
        a = Convert.ToInt32(Console.ReadLine());
        Console.Write("b kenarı: ");
        b = Convert.ToInt32(Console.ReadLine());

        cevre = d1.dortgenCevre(a, b);
        alan = d1.dortgenAlan(a, b);

        Console.WriteLine($"Çevresi: {cevre}");
        Console.WriteLine($"Alanı: {alan}");
    }
}
