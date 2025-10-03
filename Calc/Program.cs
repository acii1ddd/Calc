namespace Calc;

public class Program()
{
    public static void Main(string[] args)
    {
        var printer = new Printer();
        var inputHandler = new InputHandler();
        var calculator = new Calculator(printer, inputHandler);
        calculator.Run();
    }
}