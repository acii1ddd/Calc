namespace Calc;

public class InputHandler
{
    public Operation ReadOperation()
    {
        var choice = ReadInt();

        return choice switch
        {
            1 => Operation.Add,
            2 => Operation.Sub,
            3 => Operation.Mul,
            4 => Operation.Div,
            _ => throw new InvalidOperationException("Недопустимый выбор!")
        };
    }
    
    public int ReadInt()
    {
        var num = Console.ReadLine();
        while (true)
        {
            if (int.TryParse(num, out var val))
            {
                return val;
            }
            
            Console.WriteLine("Введите корректное число!");
            num = Console.ReadLine();
        }
    }
}