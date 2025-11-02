using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Void Metotlar

            //()
            //Geriye değer döndürmeyenler metotlar
            //Customer -> Listele, ekle, sil, güncelle
            //Void

            //void CustomerList()
            //{
            //    Console.WriteLine("Adnan Akkaya");
            //    Console.WriteLine("Zarife Akkaya");
            //    Console.WriteLine("Hüseyin Akkaya");
            //    Console.WriteLine("Murat Akkaya");
            //}

            //CustomerList();
            //CustomerList();

            //void Sum()
            //{
            //    int x = 1;
            //    int y = 2;
            //    int z = x + y;
            //    Console.WriteLine(z);
            //}

            //Sum();

            #endregion

            #region Geriye Değer Döndürmeyen String Parametreli Metotlar

            //void WriteMethod(string customerName)
            //{
            //    Console.WriteLine(customerName);
            //}

            //WriteMethod("Adnan Akkaya");
            //WriteMethod("Zarife Akkaya");

            //void customerCard(string name, string surname)
            //{
            //    Console.WriteLine("Müşteri: " +  name + " " +  surname);
            //}

            //customerCard("Hüseyin", "Akkaya");
            //customerCard("Murat", "Akkaya");

            #endregion

            #region Geriye Değer Döndürmeyen Int Parametreli Metotlar

            //void Sum(int number1,  int number2, int number3) 
            //{ 
            //    int result = number1 + number2 + number3;
            //    Console.WriteLine(result);
            //}

            //Sum(4, 5, 6);

            #endregion

            #region Geriye Değer Döndüren Metotlar

            //string customerName()
            //{
            //    return "Buse Yıldız";
            //}

            //customerName();

            //string studentCard()
            //{
            //    string name = "Ali";
            //    string surname = "Kaya";

            //    return name + " " + surname;
            //}

            //Console.WriteLine(studentCard());
            #endregion

            #region Geriye Değer Döndüren String Parametreli Metotlar

            //string countryCard(string countryName, string capital, string flagColor)
            //{
            //    string cardInfo = "Ülke: " + countryName + " Başkent: " + capital + " Bayrak Rengi: " + flagColor;
            //    return cardInfo;
            //}

            //string x, y, z;

            //Console.Write("Ülke Adını Giriniz: ");
            //x = Console.ReadLine();

            //Console.Write("Başkenti Giriniz: ");
            //y = Console.ReadLine();

            //Console.Write("Bayrak Rengini Giriniz: ");
            //z = Console.ReadLine();

            //Console.WriteLine(countryCard(x, y, z));
            //Console.WriteLine(countryCard("Türkiye", "Ankara", "Kırmızı-Beyaz"));
            #endregion

            #region Geriye Değer Döndüren Int Parametreli Metotlar

            //int Sum(int number1, int number2)
            //{
            //    int result = number1 + number2;
            //    return result;
            //}

            //Console.WriteLine(Sum(1,2));
            //Console.WriteLine(Sum(10,2));
            //Console.WriteLine(Sum(45,21));
            //Console.WriteLine(Sum(96,85));



            #endregion

            #region Örnek Uygulama

            string ExamResult(string student, int exam1, int exam2, int exam3)
            {
                int result = (exam1 + exam2 + exam3) / 3;
                if(result >= 50)
                {
                    return student + " isimli öğrenci sınavı geçti. " + "Ortalaması: " + result;
                }
                else
                {
                    return student + " isimli öğrenci başarısız oldu. " + "Ortalaması: " + result;
                }
            }

            Console.WriteLine(ExamResult("Ali", 15, 25, 56));
            Console.WriteLine(ExamResult("Ayşe", 75, 82, 66));


            #endregion

            Console.Read();

        }
    }
}
