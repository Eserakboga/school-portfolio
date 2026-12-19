static void ex9sw3()
{int sayi1, sayi2;
string islem;
Console.Write("İlk sayınızı giriniz: ");
sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("İkinci sayınızı giriniz: ");
sayi2 = Convert.ToInt32(Console.ReadLine());

Console.Write("İşleminizi seçiniz(+,-,*,/,%,^): ");
islem = Console.ReadLine();

switch (islem)
{
    case "+":
        Console.WriteLine($"Sonuç: {sayi1} + {sayi2} = {sayi1 + sayi2}");
        break;

    case "-":
        Console.WriteLine($"Sonuç: {sayi1} - {sayi2} = {sayi1 - sayi2}");
        break;

    case "*":
        Console.WriteLine($"Sonuç: {sayi1} * {sayi2} = {sayi1 * sayi2}");
        break;

    case "/":
        if (sayi2 != 0)
        {
            Console.WriteLine($"Sonuç: {sayi1} / {sayi2} = {sayi1 / sayi2}");
        }
        else;
        Console.WriteLine("Bölüm 0 olamaz.");

        break;
    case "%":
        Console.WriteLine($"Sonuç: {sayi1} % {sayi2} = {sayi1 % sayi2}");
        break;

    case "^":
        Console.WriteLine($"Sonuç: {sayi1} ^ {sayi2} = {sayi1 ^ sayi2}");
        break;

    default:
        Console.WriteLine($"Geçerli işlem seçiniz.");
        break;
}}