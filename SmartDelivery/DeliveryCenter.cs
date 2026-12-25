namespace SmartDelivery
{
    public class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];
        private int count = 0;

        public string CenterName { get; set; }

        // aggregation: the driver is created outside and passed to the center
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    return null;
                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count == shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    // shift the rest one step back
                    for (int j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }
            return false;
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                ITrackable item = shipments[i];
                Console.WriteLine(item.GetTrackingStatus());
            }
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle($"Delivery Center : {CenterName}");

            if (Driver != null)
                Console.WriteLine($"Driver : {Driver.FullName}");

            for (int i = 0; i < count; i++)
            {
                DeliveryUtilities.PrintSeparator('-');
                shipments[i].PrintShipment(); // dynamic binding
            }

            DeliveryUtilities.PrintSeparator();
        }
    }
}
