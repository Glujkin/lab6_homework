using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Калькулятор с обработкой ошибок");

        while (true)
        {
            try
            {
                Console.Write("\nВведите первое число (или 'exit' для выхода): ");
                string input1 = Console.ReadLine();

                if (input1?.ToLower() == "exit")
                    break;

                Console.Write("Введите второе число: ");
                string input2 = Console.ReadLine();

                Console.Write("Введите операцию (+, -, *, /, ^): ");
                string operation = Console.ReadLine();

                // исправление: замена Convert.ToDouble на TryParse для обработки неверного формата ввода
                if (!double.TryParse(input1, out double number1))
                    throw new FormatException("Первое число имеет неверный формат!");

                // исправление: замена Convert.ToDouble на TryParse для обработки неверного формата ввода
                if (!double.TryParse(input2, out double number2))
                    throw new FormatException("Второе число имеет неверный формат!");

                double result = operation switch
                {
                    // исправление: правильные переменные для сложения (было number1 + number1)
                    "+" => number1 + number2,
                    "-" => number1 - number2,
                    "*" => number1 * number2,
                    // исправление: добавлена проверка деления на ноль
                    "/" => number2 != 0 ? number1 / number2 : throw new DivideByZeroException(),
                    "^" => Math.Pow(number1, number2),
                    _ => throw new ArgumentException("Неизвестная операция! Допустимые: +, -, *, /, ^")
                };
                // исправление: улучшенное форматирование вывода (было только число)
                Console.WriteLine($"Результат: {number1} {operation} {number2} = {result}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Ошибка: Деление на ноль невозможно!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка операции: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
            }
        }

        Console.WriteLine("Работа калькулятора завершена.");
    }
}