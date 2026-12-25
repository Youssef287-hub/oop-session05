namespace SmartDelivery
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; set; } = "Ready";

        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            if (TrackingStatus == "Delivered")
                return $"Shipment {TrackingCode} has been Delivered.";

            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("Status is required");

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
