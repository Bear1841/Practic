using System.Text;

class Program
{
    static void Main()
    {
        // Данные.
        Console.WriteLine("Введите сумму начального вклада: ");
        float deposit = float.Parse(Console.ReadLine());
        Console.WriteLine("Введите количество лет вклада: ");
        int years = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите годовой процент: ");
        float rate = float.Parse(Console.ReadLine());
        string Data = Calculation(deposit, years, rate);
        Console.WriteLine(Data);
    }

    public static string Calculation(float initial_deposit, int years, float interest_rate)
    {
        // Проверка входных данных.
        if (initial_deposit <= 0 || years <= 0 || interest_rate <= 0)

            return " Все параметры должны быть положительными числами.";

        var result = new StringBuilder();
        float money = initial_deposit;
        // Проценты в доли.
        float rate = interest_rate / 100;

        for (int year = 1; year <= years; year++)
        {
            // Начисление процентов.
            money *= 1 + rate;
            // Округление до копеек.
            money = (float)Math.Round(money, 2);
            Console.WriteLine($"Год {year}: {money:F2} руб.");

        }
        return result.ToString().TrimEnd();

    }
}