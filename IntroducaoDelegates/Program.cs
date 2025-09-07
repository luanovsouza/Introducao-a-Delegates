using IntroducaoDelegates.Service;

namespace IntroducaoDelegates;

//Criação de um delegate
delegate double BinaryNumericOperation(double n1, double n2);

public class Program
{
    static void Main(string[] args)
    {
        double a = 10;
        double b = 12;
        
        //Aqui eu chamo o delegate e a funçao que vai fazer
        BinaryNumericOperation op = CalculationService.Max;

        double result = op.Invoke(a, b);

        Console.WriteLine($"Resultado: {result}");
    }
}