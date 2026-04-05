using System;

namespace BasitOyun
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sayı Tahmin Oyununa Hoş Geldin!");
            Console.WriteLine("1 ile 10 arasında bir sayı tuttum.");
            
            int hedefSayi = new Random().Next(1, 11);
            
            Console.Write("Tahminin nedir?: ");
            string giris = Console.ReadLine();

            if (int.TryParse(giris, out int tahmin))
            {
                if (tahmin == hedefSayi)
                {
                    Console.WriteLine("Harika! Doğru tahmin ettin.");
                }
                else if (tahmin > hedefSayi)
                {
                    Console.WriteLine("Yanlış! Benim tuttuğum sayı daha küçüktü.");
                }
                else 
                {
                    Console.WriteLine("Yanlış! Benim tuttuğum sayı daha büyüktü.");
                }
            }
            else
            {
                Console.WriteLine("Hata: Sadece rakam girmeliydin!");
            }

            Console.WriteLine($"\nOyun bitti. Tuttuğum sayı: {hedefSayi}");
            Console.WriteLine("Çıkmak için bir tuşa bas...");
            Console.ReadKey();
        }
    }
}
