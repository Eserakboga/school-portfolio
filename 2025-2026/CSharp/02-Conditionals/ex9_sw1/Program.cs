static void ex9sw1()
{int mat;
Console.WriteLine("Lütfen notunuzu giriniz(0/1/2/3/4/5): ");
mat = Convert.ToInt32(Console.ReadLine());

if (mat == 5)
{
    Console.WriteLine("A");
}

else if (mat == 4)
{
    Console.WriteLine("B");
}

else if (mat == 3)
{
    Console.WriteLine("C");
}

else if (mat == 2)
{
    Console.WriteLine("D");
}

else if (mat == 1)
{
    Console.WriteLine("E");
}

else if (mat == 0)
{
    Console.WriteLine("F");
}

else
    Console.WriteLine("Geçerli not giriniz: ");
}
// int mat;
// Console.WriteLine("Lütfen notunuzu giriniz(0/1/2/3/4/5): ");
// mat = Convert.ToInt32(Console.ReadLine());

// switch (mat)
// {
//     case 1:
//         Console.WriteLine("Notunuz: E");
//         break;

//     case 2:
//         Console.WriteLine("Notunuz: D");
//         break;

//     case 3:
//         Console.WriteLine("Notunuz: C");
//         break;

//     case 4:
//         Console.WriteLine("Notunuz: B");
//         break;

//     case 5:
//         Console.WriteLine("Notunuz: A");
//         break;

//     case 0:
//         Console.WriteLine("Notunuz: F");
//         break;

//     default:
//         Console.WriteLine("Lütfen geçerli not giriniz.");
//         break;
// }}
ex9sw1();
