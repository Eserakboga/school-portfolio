static void ex9sw2()
{int gun;
gun = Convert.ToInt32(DateTime.Now.DayOfWeek);
Console.Write("Şuan ki gün: ");


switch (gun)
{
    case 1:
        Console.WriteLine("Pazartesi");
        break;

    case 2:
        Console.WriteLine("Salı");
        break;

    case 3:
        Console.WriteLine("Çarsamba");
        break;

    case 4:
        Console.WriteLine("Perşembe");
        break;

    case 5:
        Console.WriteLine("Cuma");
        break;

    case 6:
        Console.WriteLine("Cumartesi");
        break;

    case 7:
        Console.WriteLine("Pazar");
        break;


    default:
        Console.WriteLine("Geçerli gün giriniz.");
        break; 
}}