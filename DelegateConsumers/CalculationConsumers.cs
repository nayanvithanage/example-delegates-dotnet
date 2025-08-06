//lets create a class consists of methods that match the delegate signature
using example_delegate_dotnet.delegates;

namespace example_delegate_dotnet.DelegateConsumers
{ 
    public static class CalculationConsumers
    {
        //Method to ADD two integers
        public static int Add(int x, int y)
        {
            return x + y;
        }

        //Method to SUBTRACT two integers
        public static int Subtract(int x, int y)
        {
            return x - y;
        }
    }
}


