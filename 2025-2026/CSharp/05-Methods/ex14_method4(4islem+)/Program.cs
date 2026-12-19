static string Al(){
    Console.Write("String girişinizi yapınız: ");
    return Console.ReadLine();}

static int AlSayi()
{
    Console.Write("Sayı girişinizi yapınız: ");
    return Convert.ToInt32(Console.ReadLine());
}

static void YazLn(string ifade2){
    Console.WriteLine(ifade2);}

static void Yaz(string ifade)
{
    Console.Write(ifade);
}



static float dortislem(float a, float b, float c)
{
    float sonuc = 0;
    switch (c)
    {
        case 1:
            sonuc = a + b;
            break;

        case 2:
            sonuc = a - b;
            break;

        case 3:
            sonuc = a / b;
            break;

        case 4:
            sonuc = a * b;
            break;
        default:
            throw new ArgumentOutOfRangeException(nameof(c), "Choose an operation from 1 to 4.");
    }
    return sonuc;
}

float sayi1 = AlSayi();
float sayi2 = AlSayi();
float secim = AlSayi();

YazLn(dortislem(sayi1, sayi2, secim).ToString());