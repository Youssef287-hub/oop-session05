namespace SmartDelivery
{
    public abstract partial class Shipment : ITrackable
    {
        private static int TotalShipmentsCreated;

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code is required");
                trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description is required");
                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than 0");
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee can't be negative");
                deliveryFee = value;
            }
        }

        // composition: the address is part of the shipment
        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }

        // default delivery fee
        public Shipment(string trackingCode, string description, decimal weight, DeliveryAddress destination)
            : this(trackingCode, description, weight, 50, destination)
        {
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight < 0)
                throw new ArgumentException("Packing weight can't be negative");
            Weight = newWeight + packingWeight;
        }

        protected void PrintBasicInfo()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        public abstract void PrintShipment();

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            // MemberwiseClone keeps the real type (Standard, Express, ...)
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = Destination.Copy();
            return copy;
        }
    }
}
