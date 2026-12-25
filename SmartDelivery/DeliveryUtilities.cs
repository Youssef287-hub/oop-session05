namespace SmartDelivery
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System", char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }
    }
}
