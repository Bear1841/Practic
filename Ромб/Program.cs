using System;

public class Romb
{
    public static void DrawRomb(int N)
    {
        // Проверка, что N — положительное нечётное число.
        if (N <= 0 || N % 2 == 0)
        {
            Console.WriteLine(" Значение N должно быть положительным нечётным целым числом.");
            return;
        }
        // Центральная строка.
        int cen = N / 2;

        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                // Расстояние от текущей строки до центра.
                int Rast = Math.Abs(i - cen);
                //  Cмещение от центра по горизонтали ромба.
                int Smesch = cen - Rast;

                // Проверка, находится ли текущая позиция на границе ромба.
                bool Gran = (Math.Abs(j - cen) == Smesch);

                // Если это центр ромба, выводим пробел
                if (i == cen && j == cen)
                {
                    Console.Write(" ");
                }
                // Иначе, если позиция на границе ромба — выводим X.
                else if (Gran)
                {
                    Console.Write("X");
                }
                // В остальных случаях — пробел.
                else
                {
                    Console.Write(" ");
                }
            }

            Console.WriteLine();
        }
    }
    public static void Main(string[] args)
    {
        Console.WriteLine(" Введите значение N: ");
        // Вводится значение N.
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine($" Значение N = {a}");
        DrawRomb(a);
    }
}
