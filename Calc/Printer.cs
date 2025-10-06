namespace Calc;

public class Printer
{
    public void PrintOperationMenu()
    {
        Console.WriteLine("\nВыберите операцию:");
        Console.WriteLine("1. +");
        Console.WriteLine("2. -");
        Console.WriteLine("3. *");
        Console.WriteLine("4. /");
        Console.Write("Выбор: ");
    }
    
    public void AskToContinueMenu()
    {
        Console.WriteLine("\n1. Выполнить новую операцию");
        Console.WriteLine("2. Выйти");
        Console.Write("Выбор: ");
    }
    
    public void ShowError(string msg)
    {
        Console.WriteLine(msg);
        Console.WriteLine("Нажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}