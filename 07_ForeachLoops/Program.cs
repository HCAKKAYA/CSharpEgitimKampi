using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_ForeachLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Foreach Döngüsü

            //foreach(1;2;3;4)

            //1: Değişken türü
            //2: Değişken adı
            //3: In
            //4: Liste, koleksiyon, dizi

            //string[] cities = { "milano", "roma", "budapeşte", "ankara", "istanbul", "varşova" };

            //foreach (string city in cities)
            //{
            //    Console.WriteLine(city);
            //}

            //int[] numbers = { 45, 78, 985, 123, 456, 789, 1234, 4567, 7890 };

            //foreach (int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}

            //int[] numbers = { 45, 78, 985, 123, 456, 789, 1234, 4567, 7890 };

            //foreach (int i in numbers)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //int[] numbers = { 45, 78, 985, 123, 456, 789, 1234, 4567, 7890 };
            //int total = 0;
            //foreach (int i in numbers)
            //{
            //    total += i;
            //}

            //Console.WriteLine(total);

            //List<int> numbers = new List<int>()
            //{
            //    1,2, 3, 4,5,6,9
            //};

            //foreach (int i in numbers) 
            //{ 
            //    Console.WriteLine(i);
            //}

            //string word = "Merhaba";

            //foreach (char s in word)
            //{
            //    Console.WriteLine(s);
            //}





            #endregion

            #region Örnek Sınav Sistemi Uygulaması

            //Console.Write("C# Eğitim Kampı Sınav Uygulaması");
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();


            //// Sınıftaki öğrencini sayısını kullanıcıdan alma
            //Console.WriteLine("-----------------------------------");
            //Console.Write("Sınıfınızda kaç öğrenciniz var: ");
            //int studentCount = int.Parse(Console.ReadLine());
            //Console.WriteLine("-----------------------------------");


            ////Öğrenci isimlerini ve not ortalamalrını saklayacak diziler
            //string[] studentNames = new string[studentCount];
            //double[] studentExamAvg = new double[studentCount];

            //for (int i = 0; i < studentCount; i++)
            //{
            //    Console.Write($"{i + 1}. öğrencinin ismini giriniz: ");
            //    studentNames[i] = Console.ReadLine();

            //    double totalExamResult = 0;
                
            //    //Her öğrenci için 3 sınav notu giriniz
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write($"{studentNames[i]} isimli öğrencinin {j + 1}. sınav notunu giriniz: ");
            //        double value = double.Parse(Console.ReadLine());
            //        totalExamResult += value; // notları topluyoruz
            //    }
            //    Console.WriteLine();
            //    studentExamAvg[i] = (totalExamResult) / 3;
            //}

            ////Sınav Ortalamaları

            //for(int i = 0; i < studentCount; i++)
            //{

            //    Console.WriteLine("-------------------------------");

            //    Console.WriteLine($"{studentNames[i]} isimli öğrencinin ortalaması: {studentExamAvg[i]}");

            //    // Öğrencilerin ortalaması ve geçip - kalma durumları

            //    if (studentExamAvg[i] >= 50 & studentExamAvg[i] <= 100 ) 
            //    {
            //        Console.WriteLine($"{studentNames[i]} isimli öğrenci dersi geçti.");
            //    }

            //    if (studentExamAvg[i] >=0 & studentExamAvg[i] <= 49)
            //    {
            //        Console.WriteLine($"{studentNames[i]} isimli öğrenci dersten kaldı.");  
            //    }

            //    if (studentExamAvg[i] < 0 | studentExamAvg[i] > 100)
            //    {
            //        Console.WriteLine("Ortalama 0-100 arasında olmalıdır.");
            //    }

            //    Console.WriteLine("-------------------------------");

            // }

            #endregion

            Console.Read();
        }
    }
}
