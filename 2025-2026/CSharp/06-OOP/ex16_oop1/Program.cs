public class araba
{
    public string aracSahibi;
    public int kapisayisi;
    public string arabarengi;
    public string farsekli;
    public int farseviyesi;
    public int klimaseviyesi;
    public string marka;
    public string arabaRengi;
    public string kasaTipi;
    public string vitesTuru;
    public string tekerTuru;
    public string yakitTipi;
    public int kapiSayisi;
    public int koltukSayisi;
    public int hiz;
    public int motorHacmi;
    public int motorSicakligi;
    public bool sunRoof;


    public void kapilarikilitle()
    {
        Console.WriteLine($"{kapiSayisi} kapı kilitlendi");
    }
    public void motorucalistir()
    {
        Console.WriteLine($"{aracSahibi} kişisinin motoru çalıştırıldı");
    }
    public void sinyalleriyak()
    {
        Console.WriteLine("Sinyaller yakıldı");
    }
    public void vitesidegistir()
    {
        Console.WriteLine("Vites değişti");
    }
    public void ElFreniIndir()
    {
        Console.WriteLine("El freni indirildi");
    }

}

public class Program
{
    public static void Main()
    {
        araba benimArabam = new araba();
        araba hasaninArabasi = new araba();

        benimArabam.aracSahibi = "Eser";
        benimArabam.kapiSayisi = 6;
        benimArabam.motorucalistir();
        benimArabam.kapilarikilitle();

        hasaninArabasi.aracSahibi = "Hasan";
        hasaninArabasi.kapiSayisi = 2;
        hasaninArabasi.motorucalistir();
        hasaninArabasi.kapilarikilitle();


    }
}