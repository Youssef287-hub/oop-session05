namespace SmartDelivery
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment.GetType().Name.Replace("Shipment", " Shipment");
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():0.00} EGP");
        }
    }
}
