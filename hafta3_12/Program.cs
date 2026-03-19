using System;

class Program
{
    static void Main()
    {
        
        (int toplam, int fark, int carpim, double bolum) sonuc = Hesapla(10, 4);

        
        Console.WriteLine("Toplam: " + sonuc.toplam);
        Console.WriteLine("Fark: " + sonuc.fark);
        Console.WriteLine("Çarpım: " + sonuc.carpim);
        Console.WriteLine("Bölüm: " + sonuc.bolum);
    }

    
    static (int, int, int, double) Hesapla(int a, int b)
    {
        int toplam = a + b;
        int fark = a - b;
        int carpim = a * b;
        double bolum = (double)a / b;

        return (toplam, fark, carpim, bolum);
    }
}