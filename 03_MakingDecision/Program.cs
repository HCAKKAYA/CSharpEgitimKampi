using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_MakingDecision
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region If Else

            //Console.Write("Lütfen şifreyi giriniz: ");
            //string password;
            //password = Console.ReadLine();
            //if (password == "abcd") 
            //{
            //    Console.WriteLine("Şifre Doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Şifre Yanlış");
            //}

            //string capital, country;

            //Console.Write("Başkenti giriniz: ");
            //capital = Console.ReadLine();

            //Console.Write("Ülkeyi giriniz: ");
            //country = Console.ReadLine();

            //if(capital == "ankara" & country == "türkiye")
            //{
            //    Console.WriteLine("Veriler doğrulandı.");
            //}
            //else
            //{
            //    Console.WriteLine("Hatalı bilgi");
            //}

            //Console.Write("Sayı giriniz: ");
            //int number;
            //number = int.Parse(Console.ReadLine());
            //if(number == 5)
            //{
            //    Console.WriteLine("Sayı doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı hatalı");
            //}

            //int exam1, exam2, exam3, average;
            //string result = "Hata!";

            //Console.Write("Sınav1: ");
            //exam1 = int.Parse(Console.ReadLine());

            //Console.Write("Sınav2: ");
            //exam2 = int.Parse(Console.ReadLine());

            //Console.Write("Sınav3: ");
            //exam3 = int.Parse(Console.ReadLine());

            //average = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine("Sınavların Ortalaması: " + average);

            //if (average >= 0 & average <= 49)
            //{
            //    result = "Sonuç kötü";
            //}
            //if(average >= 50 & average <= 69)
            //{
            //    result = "Sonuç orta";
            //}
            //if (average >= 70 & average <= 84)
            //{
            //    result = "Sonuç iyi";
            //}
            //if(average >= 85 & average <= 100)
            //{
            //    result = "Sonuç çok iyi";
            //}

            //Console.WriteLine(result);

            //string city;
            //Console.Write("Şehir giriniz: ");
            //city = Console.ReadLine();
            //if(city == "adana" | city == "bursa" | city == "ankara" | city == "trabzon")
            //{
            //    Console.WriteLine("Şehir mevcut");
            //}
            //else
            //{
            //    Console.WriteLine("Şehir bulunamadı.");
            //}

            //Console.Write("Lütfen kullanıcı adını giriniz: ");
            //string username;
            //username = Console.ReadLine();
            //if(username != "admin")
            //{
            //    Console.WriteLine("Bu kullancı adı kabul edilemez.");
            //}
            //else
            //{
            //    Console.WriteLine("Hoş geldiniz.");
            //}

            #endregion

            #region Mod İşlemleri

            //int number = 26;
            //int result = number % 5;
            //Console.WriteLine(result);

            //Console.Write("1.sayıyı giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());

            //Console.Write("2.sayıyı giriniz: ");
            //int number2 = int.Parse(Console.ReadLine());

            //int result = number1 % number2;
            //Console.WriteLine("1.sayının 2.sayıya bölümünden kalan: " + result);

            //Console.Write("Sayı giriniz: ");
            //int number = int.Parse(Console.ReadLine());

            //if(number % 2==0 )
            //{
            //    Console.WriteLine("Sayı çift");
            //}
            //else
            //{
            //    Console.WriteLine("Sayı tek");
            //}

            #endregion

            #region Char Değişkenler ile Karar Yapıları
            //char team;
            //Console.Write("Takım sembolünü giriniz: ");
            //team = char.Parse(Console.ReadLine());

            //if(team == 'g' | team == 'G')
            //{
            //    Console.Write("Galatasaray");
            //}
            //if (team == 'f' | team == 'F')
            //{
            //    Console.Write("Fenerbahçe");
            //}
            //if (team == 'b' | team == 'B')
            //{
            //    Console.Write("Beşiktaş");
            //}

            #endregion

            #region Örnek Proje Uygulaması

            //Console.WriteLine("**** Restoran Menüsü ****");
            //Console.WriteLine();
            //Console.WriteLine("--------------------------------");
            //Console.WriteLine("1-Ana Yemekler");
            //Console.WriteLine("2-Çorbalar");
            //Console.WriteLine("3-Pizzalar");
            //Console.WriteLine("4-İçecekler");
            //Console.WriteLine("5-Tatlılar");
            //Console.WriteLine("--------------------------------");

            //Console.WriteLine();

            //Console.Write("Detayı görmek istediğiniz menüyü seçiniz: ");
            //string menuItem;
            //menuItem = Console.ReadLine();

            //if(menuItem == "1")
            //{
            //    Console.WriteLine("------ Ana yemekler ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Köri Soslu Tavuk");
            //    Console.WriteLine("2-Kızartma Tabağı");
            //    Console.WriteLine("3-Fasulye Pilav");
            //    Console.WriteLine("4-Fırında Patates");
            //    Console.WriteLine("5-Patlıcan Musakka");
            //    Console.WriteLine();
            //    Console.WriteLine("------ Ana yemekler ------");
            //}

            //if (menuItem == "2")
            //{
            //    Console.WriteLine("------ Çorbalar ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Mercimek Çorbası");
            //    Console.WriteLine("2-Ezogelin Çorbası");
            //    Console.WriteLine("3-Domates Çorbası");
            //    Console.WriteLine();
            //    Console.WriteLine("------ Çorbalar ------");
            //}

            //if (menuItem == "3")
            //{
            //    Console.WriteLine("------ Pizzalar ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Akdeniz pizza");
            //    Console.WriteLine("2-Margaritha");
            //    Console.WriteLine("3-Bol Sucuklu");
            //    Console.WriteLine();
            //    Console.WriteLine("------ Pizzalar ------");
            //}

            //if (menuItem == "4")
            //{
            //    Console.WriteLine("------ İçecekler ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Kola");
            //    Console.WriteLine("2-Ayran");
            //    Console.WriteLine("3-Su");
            //    Console.WriteLine();
            //    Console.WriteLine("------ İçecekler ------");
            //}

            //if (menuItem == "5")
            //{
            //    Console.WriteLine("------ Tatlılar ------");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Trileçe");
            //    Console.WriteLine("2-Kazandibi");
            //    Console.WriteLine("3-Sütlaç");
            //    Console.WriteLine();
            //    Console.WriteLine("------ Tatlılar ------");
            //}

            #endregion

            #region Switch Case

            //Console.Write("Ayı giriniz: ");
            //int monthNumber = int.Parse(Console.ReadLine());

            //switch (monthNumber)
            //{
            //    case 1: Console.Write("Ocak"); break; 
            //    case 2: Console.Write("Şubat"); break; 
            //    case 3: Console.Write("Mart"); break; 
            //    case 4: Console.Write("Nisan"); break; 
            //    case 5: Console.Write("Mayıs"); break; 
            //    case 6: Console.Write("Haziran"); break; 
            //    case 7: Console.Write("Temmuz"); break; 
            //    case 8: Console.Write("Ağustos"); break; 
            //    case 9: Console.Write("Eylül"); break; 
            //    case 10: Console.Write("Ekim"); break; 
            //    case 11: Console.Write("Kasım"); break; 
            //    case 12: Console.Write("Aralık"); break;
            //    default: Console.Write("Hatalı veri girişi"); break;    
            //}

            #endregion

            #region Switch Case (Hesap Makinesi)

            //int number1, number2, result;
            //char symbol;

            //Console.Write("1.sayıyı giriniz: ");
            //number1 = int.Parse(Console.ReadLine());

            //Console.Write("2.sayıyı giriniz: ");
            //number2 = int.Parse(Console.ReadLine());

            //Console.Write("Yapmak istediğiniz işlemi giriniz: ");
            //symbol = char.Parse(Console.ReadLine());

            //switch (symbol)
            //{
            //    case '+': 
            //        result = number1 + number2; 
            //        Console.WriteLine("Toplam: " + result);
            //        break;

            //    case '-':
            //        result = number1 - number2;
            //        Console.WriteLine("Fark: " + result);
            //        break;

            //    case '*':
            //        result = number1 * number2;
            //        Console.WriteLine("Çarpım: " + result);
            //        break;

            //    case '/':
            //        result = number1 / number2;
            //        Console.WriteLine("Bölüm: " + result);
            //        break;
            //}
            #endregion

            Console.Read();
        }
    }
}
