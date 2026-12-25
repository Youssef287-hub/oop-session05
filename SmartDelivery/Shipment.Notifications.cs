namespace SmartDelivery
{
    public abstract partial class Shipment
    {
        // implementation of the partial method declared in Shipment.Tracking.cs
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
