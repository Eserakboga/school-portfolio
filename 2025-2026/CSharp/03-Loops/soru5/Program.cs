static void carpim(int s1, int s2)
{



    for (int i = s1; i <= s2; i++)
        for (int a = 1; a <= 10; a++)
            Console.WriteLine($"{i} * {a} = {i * a}");

}

    Console.Write("1. sayıyı girin: ");
    int s1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("2. sayıyı girin: ");
    int s2 = Convert.ToInt32(Console.ReadLine());

carpim(s1, s2);