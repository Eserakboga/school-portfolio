for (int k = 1; k <= 10; k++)
{
    if (k == 3) continue;
    Console.WriteLine("***************");

    for (int i = 1; i <= 10; i++)
    {
        if (i == 3) continue;
        Console.WriteLine($"{k} * {i} = {k * i}");
        if (i == 5) break;
    }
    if (k == 5) break;
}
