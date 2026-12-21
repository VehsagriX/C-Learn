internal class Program
{
    public static void Main(string[] args)
    {
        var count = 0;
        var sum = 0;

        while (true)
        {
            Console.WriteLine("Введи число (пустая строка = конец):");
            string input = Console.ReadLine() ?? "";   // ИСПРАВЛЕНО (4): null → "" → выходим из цикла

            if (input == "")
            {
                break;                                 // ИСПРАВЛЕНО (1): здесь только выход, без сообщения
            }

            if (int.TryParse(input, out int number))
            {
                count += 1;
                sum += number;
            }
            else
            {
                Console.WriteLine("Это не число");
            }
        }

        // ИСПРАВЛЕНО (1, 2): проверяем ПОСЛЕ цикла, были ли числа
        if (count == 0)
        {
            Console.WriteLine("Чисел не было");
            return;                                    // выходим из Main, до деления не доходим
        }

        double average = (double)sum / count;          // ИСПРАВЛЕНО (3): дробное деление

        Console.WriteLine($"Количество: {count}");
        Console.WriteLine($"Сумма: {sum}");
        Console.WriteLine($"Среднее: {average:F2}");   // ИСПРАВЛЕНО (5): двоеточие; F2 = 2 знака после запятой
    }
}
