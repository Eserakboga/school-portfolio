static void ex3(){Console.WriteLine("Çeviriler / Convert");
Console.WriteLine("+++++++++++++++++++++");

string a = "255";
byte bsayi;
bsayi = Convert.ToByte(a);
Console.WriteLine("Byte: " + bsayi);
Console.WriteLine("+++++++++++++++++++++");


a = "500";
int isayi;
isayi = Convert.ToInt32(a);
Console.WriteLine("int: " + isayi);
Console.WriteLine("+++++++++++++++++++++");

a = "5000,00000005";
double dsayi;
dsayi = Convert.ToDouble(a);
Console.WriteLine("double: " + dsayi);
Console.WriteLine("+++++++++++++++++++++");
}
