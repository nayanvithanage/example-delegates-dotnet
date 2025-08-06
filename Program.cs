using example_delegate_dotnet.delegates;
using example_delegate_dotnet.DelegateConsumers;

namespace example_delegate_dotnet
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            //following code demonstrates the use of delegates for performing calculations
            //using oop concepts : Polymorphism and encapsulation
            // this shows Polymorphism when we use the same delegate type to refer to different methods (Add and Subtract)


            // ADDITION
            // create an instance of the delegate for addition
            Calculations.PerformCalculationInt _add = CalculationConsumers.Add;
            // invoke the delegate
            int additionResult = _add(10, 5);
            Console.WriteLine($"Addition Result: {additionResult}");

            // SUBTRACTION
            // create an instance of the delegate for subtraction
            Calculations.PerformCalculationInt _subtract = CalculationConsumers.Subtract;
            // invoke the delegate
            int subtractionResult = _subtract(10, 5);
            Console.WriteLine($"Subtraction Result: {subtractionResult}");

        }
    }
}