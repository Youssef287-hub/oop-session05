namespace SmartDelivery
{
    // changed from struct to class so a shallow copy can share the same object
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public DeliveryAddress Copy()
        {
            return new DeliveryAddress(City, Street, BuildingNumber);
        }

        public override string ToString()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
