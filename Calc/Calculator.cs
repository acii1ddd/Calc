namespace Calc;

public class Calculator(Printer printer, InputHandler inputHandler)
{
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            
            Console.Write("\nВведите первое число: ");
            var num1 = inputHandler.ReadInt();

            printer.PrintOperationMenu();
            Operation op;
            
            try
            {
                op = inputHandler.ReadOperation();
            }
            catch (InvalidOperationException e)
            {
                printer.ShowError(e.Message);
                continue;
            }
            
            Console.Write("\nВведите второе число: ");
            var num2 = inputHandler.ReadInt();

            double res = 0;
            try
            {
                res = CalcResult(num1, num2, op);
            }
            catch (DivideByZeroException e)
            {
                printer.ShowError(e.Message);
                continue;
            }
            catch (ArgumentOutOfRangeException e)
            {
                printer.ShowError(e.Message);
                continue;
            }
            
            Console.WriteLine($"Результат: {res}");
            
            if (!AskToContinue()) break;
        }
    }

    private bool AskToContinue()
    {
        printer.AskToContinueMenu();
        var choice = inputHandler.ReadInt();

        switch (choice)
        {
            case 1:
                return true;
            case 2:
                return false;
            default:
                Console.WriteLine("Некорректный пункт меню!");
                return false;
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
}