namespace SmartDelivery
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        // sealed: any class that inherits from this one can't override this method
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report: {TrackingCode} to {DestinationCountry}, fee {CustomsFee} EGP");
        }
    }
}
