using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            _BT01();
            _BT02();
            _BT03();
            _BT04();
            _BT05();
            _BT06();
            _BT07();
            _BT08();
            _BT09();
            _BT10();
            _BT11();
            _BT12();
            _BT13();
            _BT14();
            _BT15();
            _BT16();
            _BT17();
            _BT18();
            _BT19();
            _BT20();

            Console.ReadLine();
        }

        //Bài 1: Tính tổng hai số nguyên
        static void _BT01()
        {
            Console.WriteLine("\n===== BÀI 1 =====");

            int a = 5;
            int b = 3;

            int tong = a + b;

            Console.WriteLine("Tổng = " + tong);
        }

        //Bài 2: Kiểm tra số chẵn lẻ
        static void _BT02()
        {
            Console.WriteLine("\n===== BÀI 2 =====");

            Console.Write("Nhập số: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 2 == 0)
            {
                Console.WriteLine($"{n} là số chẵn");
            }
            else
            {
                Console.WriteLine($"{n} là số lẻ");
            }
        }

        //Bài 3: Tìm số lớn nhất trong ba số
        static void _BT03()
        {
            Console.WriteLine("\n===== BÀI 3 =====");

            int a = 5, b = 9, c = 2;

            int max = Math.Max(Math.Max(a, b), c);

            Console.WriteLine("Số lớn nhất là: " + max);
        }

        //Bài 4: Tính giai thừa
        static void _BT04()
        {
            Console.WriteLine("\n===== BÀI 4 =====");

            int n = 5;
            long gt = 1;

            for (int i = 1; i <= n; i++)
            {
                gt *= i;
            }

            Console.WriteLine("Giai thừa = " + gt);
        }

        //Bài 5: Đảo ngược chuỗi
        static void _BT05()
        {
            Console.WriteLine("\n===== BÀI 5 =====");

            string s = "Hello";

            char[] arr = s.ToCharArray();

            Array.Reverse(arr);

            Console.WriteLine(new string(arr));
        }

        //Bài 6: Kiểm tra số nguyên tố
        static void _BT06()
        {
            Console.WriteLine("\n===== BÀI 6 =====");

            int n = 7;
            bool check = true;

            if (n < 2)
                check = false;

            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    check = false;
                    break;
                }
            }

            Console.WriteLine(check);
        }

        //Bài 7: In dãy Fibonacci
        static void _BT07()
        {
            Console.WriteLine("\n===== BÀI 7 =====");

            int n = 6;
            int a = 0, b = 1;

            for (int i = 0; i < n; i++)
            {
                Console.Write(a + " ");

                int temp = a + b;
                a = b;
                b = temp;
            }

            Console.WriteLine();
        }

        //Bài 8: Đếm nguyên âm
        static void _BT08()
        {
            Console.WriteLine("\n===== BÀI 8 =====");

            string s = "Hello World";
            int dem = 0;

            s = s.ToLower();

            foreach (char c in s)
            {
                if ("aeiou".Contains(c))
                {
                    dem++;
                }
            }

            Console.WriteLine("Số nguyên âm = " + dem);
        }

        //Bài 9: Tính lũy thừa
        static void _BT09()
        {
            Console.WriteLine("\n===== BÀI 9 =====");

            int x = 2;
            int y = 3;

            double kq = 1;

            for (int i = 0; i < y; i++)
            {
                kq *= x;
            }

            Console.WriteLine("Kết quả = " + kq);
        }

        //Bài 10: Tính trung bình mảng
        static void _BT10()
        {
            Console.WriteLine("\n===== BÀI 10 =====");

            int[] arr = { 4, 5, 6, 7 };

            int tong = 0;

            foreach (int x in arr)
            {
                tong += x;
            }

            double tb = (double)tong / arr.Length;

            Console.WriteLine("Trung bình = " + tb);
        }

        //Bài 11: Kiểm tra đối xứng
        static void _BT11()
        {
            Console.WriteLine("\n===== BÀI 11 =====");

            string s = "radar";

            char[] arr = s.ToCharArray();

            Array.Reverse(arr);

            string dao = new string(arr);

            Console.WriteLine(s == dao);
        }

        //Bài 12: Đổi độ C sang F
        static void _BT12()
        {
            Console.WriteLine("\n===== BÀI 12 =====");

            double c = 25;

            double f = (c * 9 / 5) + 32;

            Console.WriteLine("Độ F = " + f);
        }

        //Bài 13: Tìm min trong mảng
        static void _BT13()
        {
            Console.WriteLine("\n===== BÀI 13 =====");

            int[] arr = { 10, 5, 8, 2, 9 };

            int min = arr[0];

            foreach (int x in arr)
            {
                if (x < min)
                {
                    min = x;
                }
            }

            Console.WriteLine("Min = " + min);
        }

        //Bài 14: Tổng các chữ số
        static void _BT14()
        {
            Console.WriteLine("\n===== BÀI 14 =====");

            int n = 1234;

            int tong = 0;

            while (n > 0)
            {
                tong += n % 10;
                n /= 10;
            }

            Console.WriteLine("Tổng = " + tong);
        }

        //Bài 15: Sắp xếp mảng
        static void _BT15()
        {
            Console.WriteLine("\n===== BÀI 15 =====");

            int[] arr = { 3, 1, 4, 2 };

            Array.Sort(arr);

            foreach (int x in arr)
            {
                Console.Write(x + " ");
            }

            Console.WriteLine();
        }

        //Bài 16: Xóa ký tự trùng lặp
        static void _BT16()
        {
            Console.WriteLine("\n===== BÀI 16 =====");

            string s = "programming";
            string kq = "";

            foreach (char c in s)
            {
                if (!kq.Contains(c))
                {
                    kq += c;
                }
            }

            Console.WriteLine(kq);
        }

        //Bài 17: UCLN
        static void _BT17()
        {
            Console.WriteLine("\n===== BÀI 17 =====");

            int a = 12;
            int b = 18;

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            Console.WriteLine("UCLN = " + a);
        }

        //Bài 18: Đổi sang nhị phân
        static void _BT18()
        {
            Console.WriteLine("\n===== BÀI 18 =====");

            int n = 10;

            string binary = "";

            while (n > 0)
            {
                binary = (n % 2) + binary;
                n /= 2;
            }

            Console.WriteLine(binary);
        }

        //Bài 19: Kiểm tra năm nhuận
        static void _BT19()
        {
            Console.WriteLine("\n===== BÀI 19 =====");

            int year = 2024;

            bool check = (year % 4 == 0 && year % 100 != 0)
                         || (year % 400 == 0);

            Console.WriteLine(check);
        }

        //Bài 20: Đếm số từ
        static void _BT20()
        {
            Console.WriteLine("\n===== BÀI 20 =====");

            string s = "Hoc lap trinh C# rat thu vi";

            string[] words = s.Split(' ');

            Console.WriteLine("Số từ = " + words.Length);
        }
    }
}
        
    

