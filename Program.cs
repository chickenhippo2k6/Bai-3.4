using System;

class Program
{
    static void Calculator()
    {
        Console.Clear();

        double a = double.Parse(Console.ReadLine());
        double b = double.Parse(Console.ReadLine());
        char op = Console.ReadLine()[0];

        if (op == '+')
            Console.WriteLine((a + b).ToString("F2"));
        else if (op == '-')
            Console.WriteLine((a - b).ToString("F2"));
        else if (op == '*')
            Console.WriteLine((a * b).ToString("F2"));
        else if (op == '/')
        {
            if (b == 0)
                Console.WriteLine("Khong the chia cho 0!");
            else
                Console.WriteLine((a / b).ToString("F2"));
        }
        else if (op == '%')
        {
            if (b == 0)
                Console.WriteLine("Khong the chia lay du cho 0!");
            else
                Console.WriteLine((a % b).ToString("F2"));
        }
        else
            Console.WriteLine("Phep toan khong hop le!");

        Console.ReadKey();
    }

    static void PhuongTrinhBac2()
    {
        Console.Clear();

        double a = double.Parse(Console.ReadLine());
        double b = double.Parse(Console.ReadLine());
        double c = double.Parse(Console.ReadLine());

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0)
                    Console.WriteLine("Vo so nghiem");
                else
                    Console.WriteLine("Vo nghiem");
            }
            else
            {
                double x = -c / b;
                Console.WriteLine("x = " + x.ToString("F2"));
            }
        }
        else
        {
            double delta = b * b - 4 * a * c;

            if (delta < 0)
                Console.WriteLine("Vo nghiem");
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine("Nghiem kep x = " + x.ToString("F2"));
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine("x1 = " + x1.ToString("F2"));
                Console.WriteLine("x2 = " + x2.ToString("F2"));
            }
        }

        Console.ReadKey();
    }

    static bool IsPrime(int n)
    {
        if (n < 2)
            return false;

        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static bool IsPerfectNumber(int n)
    {
        if (n <= 1)
            return false;

        int sum = 1;

        for (int i = 2; i <= n / 2; i++)
        {
            if (n % i == 0)
                sum += i;
        }

        return sum == n;
    }

    static void Bai3()
    {
        Console.Clear();

        int N = int.Parse(Console.ReadLine());

        if (IsPrime(N))
            Console.WriteLine(N + " la So nguyen to!");
        else
            Console.WriteLine(N + " KHONG la So nguyen to.");

        if (IsPerfectNumber(N))
            Console.WriteLine(N + " la So hoan hao!");
        else
            Console.WriteLine(N + " KHONG la So hoan hao.");

        Console.Write("Day Fibonacci " + N + " so: ");

        int a = 0;
        int b = 1;

        for (int i = 0; i < N; i++)
        {
            Console.Write(a);

            if (i < N - 1)
                Console.Write(", ");

            int temp = a + b;
            a = b;
            b = temp;
        }

        Console.WriteLine();
        Console.ReadKey();
    }

    static void Main()
    {
        int choice;

        do
        {
            Console.Clear();

            Console.WriteLine("1. Chay Bai tap 1 (Calculator)");
            Console.WriteLine("2. Chay Bai tap 2 (Phuong trinh bac 2)");
            Console.WriteLine("3. Chay Bai tap 3 (So nguyen to & Fibonacci)");
            Console.WriteLine("0. Thoat chuong trinh");
            Console.Write("Nhap lua chon: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                Calculator();
            else if (choice == 2)
                PhuongTrinhBac2();
            else if (choice == 3)
                Bai3();
            else if (choice == 0)
                Console.WriteLine("Da thoat chuong trinh!");
            else
            {
                Console.WriteLine("Lua chon khong hop le!");
                Console.ReadKey();
            }

        } while (choice != 0);
    }
}