namespace C50_GSat_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

namespace SmartDeliverySystem
    {
        public class DeliveryAddress
        {
            public string Street { get; set; }
            public string City { get; set; }
            public string Country { get; set; }

            public DeliveryAddress(string street, string city, string country)
            {
                Street = street;
                City = city;
                Country = country;
            }
        }

        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        public class Shipment
        {
            public string TrackingCode { get; set; }
            public string Description { get; set; }
            public double Weight { get; set; }
            public decimal DeliveryFee { get; set; }
            public DeliveryAddress Address { get; private set; }

            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress address)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Address = address ?? throw new ArgumentNullException(nameof(address));
            }

            public virtual decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);

            public virtual void PrintShipment()
            {
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }

            public void UpdateWeight(double newWeight)
            {
                Weight = newWeight;
            }

            public void UpdateWeight(double newWeight, double extraPackingWeight)
            {
                Weight = newWeight + extraPackingWeight;
            }
        }

        public class StandardShipment : Shipment
        {
            public StandardShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress address)
                : base(trackingCode, description, weight, deliveryFee, address)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                base.PrintShipment();
            }
        }

        public class ExpressShipment : Shipment
        {
            public decimal ExtraFee { get; set; }

            public ExpressShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                decimal extraFee,
                DeliveryAddress address)
                : base(trackingCode, description, weight, deliveryFee, address)
            {
                ExtraFee = extraFee;
            }

            public override decimal EstimatedCost =>
                DeliveryFee + ((decimal)Weight * 5m) + ExtraFee;

            public override void PrintShipment()
            {
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {
    



            }
        }
}
