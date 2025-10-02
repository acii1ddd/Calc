namespace Calc;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            
            Console.Write("\nВведите первое число: ");
            var num1 = InputInt();

            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("1. +");
            Console.WriteLine("2. -");
            Console.WriteLine("3. *");
            Console.WriteLine("4. /");
            Console.Write("Выбор: ");
            
            var choice = InputInt();

            Operation op;
            try
            {
                op = choice switch
                {
                    1 => Operation.Add,
                    2 => Operation.Sub,
                    3 => Operation.Mul,
                    4 => Operation.Div,
                    _ => throw new InvalidOperationException("Недопустимый выбор!")
                };
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                continue;
            }
            
            Console.Write("\nВведите второе число: ");
            var num2 = InputInt();

            // res
            double res = 0;
            try
            {
                res = CalcResult(num1, num2, op);
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                continue;
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                continue;
            }
            
            Console.WriteLine($"Результат: {res}");
            
            Console.WriteLine("\n1. Выполнить новую операцию");
            Console.WriteLine("2. Выйти");
            Console.Write("Выбор: ");

            choice = InputInt();
            switch (choice)
            {
                case 1:
                    continue;
                case 2:
                    break;
                default:
                    Console.WriteLine("Выберите корректный пункт!");
                    break;
            }
            break;
        }
    }

    private static double CalcResult(int num1, int num2, Operation op)
    {
        switch (op)
        {
            case Operation.Add:
                return num1 + num2;
            case Operation.Sub:
                return num1 - num2;
            case Operation.Mul:
                return num1 * num2;
            case Operation.Div:
                if (num2 == 0)
                {
                    throw new DivideByZeroException("Нельзя делить на ноль!");
                }
                return (double)num1 / num2;
            default:
                throw new ArgumentOutOfRangeException(nameof(op), op, "Операция не поддерживается");
        }
    }

    public enum Operation
    {
        Add,
        Sub,
        Mul,
        Div
    }
    
    public static int InputInt()
    {
        var num = Console.ReadLine();
        while (true)
        {
            if (int.TryParse(num, out var res))
            {
                return res;
            }
            
            Console.WriteLine("Введите корректное число!");
            num = Console.ReadLine();
        }
    }
}
