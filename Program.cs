using System;
using System.Threading;//Thread.Sleep() fonksiyonunu kullanmak için ekledim
using System.Diagnostics;//Stopwatch kullanabilmek için ekledim
using System.IO;//Dosya okuma yazma için ekledim

namespace SkorToplamaOyunu
{
    class Program
    {
        static void Main(string[] args)
        {
            //Ekran ile ilgili ayarlar
            Console.CursorVisible = false; // Yanıp sönen imleci gizler
            Console.WindowHeight = 25;     // Ekran yüksekliği
            Console.WindowWidth = 50;      // Ekran genişliği

            //Oyuncu Değişkenleri ve başlangıç değerlerini atadım burada
            int playerX = 25;
            int playerY = 23;
            int skor = 0;
            bool isGameOver = false;
            
            Random rastgele = new Random();
            List<Obje> objeler = new List<Obje>(); //Ekrana düşen tüm yıldızlar bu listede tutulur.

            //Kronometre
            Stopwatch süreOlcucu = new Stopwatch();
            süreOlcucu.Start();

            //Ana Oyun Döngüsü
            while (!isGameOver)
            {
                // OYUN BİTİŞ KONTROLÜ(30 saniye sınırı)
                if (süreOlcucu.Elapsed.TotalSeconds >= 30)
                {
                    isGameOver = true;
                    File.AppendAllText("oyun_log.txt", "GAME OVER -> Sure doldu, final skor=" + skor + "\n");
                    continue; //Döngünün geri kalanını çalıştırmadan direkt while'ı bitirmesi için
                }

                // Ekranı temizle sonra tekrar oluşturuyoruz alttaki işlemler sayesinde her seferinde
                Console.Clear();

                // KALAN SÜREYİ HESAPLA
                int kalanSure = 30 - Convert.ToInt32(süreOlcucu.Elapsed.TotalSeconds);

                // Skor ve Süre tablosunu yan yana yazdır
                Console.SetCursorPosition(0, 0);
                // Sonuna bilerek birkaç boşluk koyuyoruz ki ekran temizlenirken eski yazılar iz bırakmasın
                Console.Write("Skor: " + skor + "   |   Kalan Süre: " + kalanSure);

                //RASTGELE YILDIZ ÜRETME (%15 ihtimal)
                if (rastgele.Next(0, 100) < 15)
                {
                    Obje yeniYildiz = new Obje();
                    yeniYildiz.X = rastgele.Next(0, Console.WindowWidth); // X koordinatı rastgele
                    yeniYildiz.Y = 0; // Y=0 yani en üstten başlasın
                    objeler.Add(yeniYildiz); // Yıldızı listeye ekle
                    File.AppendAllText("oyun_log.txt", "UPDATE -> itemSpawned x=" + yeniYildiz.X + " y=0\n");
                }

                //YILDIZLARI HAREKET ETTİR VE ÇİZ
                for (int i = 0; i < objeler.Count; i++)
                {
                    objeler[i].Y++; //Yıldızı 1 birim aşağı kaydır

                    // Eğer yıldız en aşağıya ulaştıysa listeden sil ki RAM dolmasın
                    if (objeler[i].Y >= Console.WindowHeight)
                    {
                        objeler.RemoveAt(i);
                        i--; // Listeden eleman sildiğimiz için sıranın kaymaması adına index'i 1 azaltıyoruz
                        continue;
                    }

                    // ÇARPIŞMA KONTROLÜ 
                    if (objeler[i].X == playerX && objeler[i].Y == playerY)
                    {
                        skor++;
                        File.AppendAllText("oyun_log.txt", "COLLISION -> score=" + skor + "\n");
                        objeler.RemoveAt(i); // Yenilen yıldızı listeden sil
                        i--; // Sıra kaymaması için index'i geri al 
                        continue; //en son yediğimizde zaten index yenilenden bir öncekinde olduğu için sıra ve o zaten var olduğu için tekrardan çizmiyoruz
                    }

                    // Yıldızı yeni yerine çiz
                    Console.SetCursorPosition(objeler[i].X, objeler[i].Y);
                    Console.Write("*");
                }

                // Oyuncuyu Çiz
                Console.SetCursorPosition(playerX, playerY);
                Console.Write("@");

                //Karakter kontrol etme kısmı eğer yoksa Console.ReadKey'a takılmadan devam edecek
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo tus = Console.ReadKey(true);
                    /*Burada Console.ReadKey içerisinde normalde bool tipinde intercept 
                     var onu aktifleştirip ekrana basılan karakteri ekrana yazdırmamayı sağlıyor.
                     */
                    if (tus.Key == ConsoleKey.LeftArrow && playerX > 0)
                    {
                        playerX--;
                        File.AppendAllText("oyun_log.txt", "INPUT -> key=LeftArrow playerX=" + playerX + " playerY=" + playerY + "\n");
                    }
                    else if (tus.Key == ConsoleKey.RightArrow && playerX < Console.WindowWidth - 1)
                    {
                        playerX++;
                        File.AppendAllText("oyun_log.txt", "INPUT -> key=RightArrow playerX=" + playerX + " playerY=" + playerY + "\n");
                    }
                    else if (tus.Key == ConsoleKey.UpArrow && playerY > 0)
                    {
                        playerY--;//Y ekseninde ters mantık
                        File.AppendAllText("oyun_log.txt", "INPUT -> key=UpArrow playerX=" + playerX + " playerY=" + playerY + "\n");
                    }
                    else if (tus.Key == ConsoleKey.DownArrow && playerY < Console.WindowHeight - 1)
                    {
                        playerY++;
                        File.AppendAllText("oyun_log.txt", "INPUT -> key=DownArrow playerX=" + playerX + " playerY=" + playerY + "\n");
                    }
                }

                // Oyunun fps'sini belirleme ve çok hızlı çalışıp işlemcinin şişmemesi için bekleme milisaniyesi
                Thread.Sleep(50);
            }
            Console.Clear();
            Console.SetCursorPosition(10, 10);
            Console.WriteLine("--- SÜRE DOLDU! OYUN BİTTİ ---");

            Console.SetCursorPosition(10, 11);
            Console.WriteLine("Topladığın Toplam Skor: " + skor);
            Console.SetCursorPosition(10, 13);
            Console.WriteLine("Çıkmak için ENTER tuşuna bas..");
            while (true)
            {
                ConsoleKeyInfo bitisTusu = Console.ReadKey(true);

                if (bitisTusu.Key == ConsoleKey.Enter)
                {
                    break; // Eğer basılan tuş Enter ise döngüyü kır ve programı bitir
                }
            }
        }
    }
    class Obje
    {
        public int X;
        public int Y;
    }
}