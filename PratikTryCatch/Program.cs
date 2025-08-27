using System;

class Program
{
    static void Main()
    {
        Console.Write("Bir sayı giriniz: ");
        try
        {
            int sayi = Convert.ToInt32(Console.ReadLine());
            int kare = sayi * sayi;
            Console.WriteLine("Sayının karesi: " + kare);
        }
        catch
        {
            Console.WriteLine("Geçersiz giriş! Lütfen bir sayı giriniz.");
        }
    }
}
