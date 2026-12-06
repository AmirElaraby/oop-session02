/*
 * Q1 --- A class is a reference type (stored on the heap, copies references, supports inheritance, and can be null), 
   whereas a struct is a value type (stored inline/stack, copies values, does not support inheritance, and cannot be null by default)
 
 * Q1 --- They support inheritance, OOP features, and shared state cleanly without copying large data repeatedly.
 
   Q2 --
    Parent class: Shipment.   
    Child class: ExpressShipment.
    Inherited members: TrackingCode property.  
    It avoids duplicate code and makes maintenance easier from one base class.
 */


using System;

namespace SmartDeliveryManagementSystem
{
    public struct DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }

        public DeliveryAddress(string street, string city, string postalCode)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
        }

        public override string ToString()
        {
            return $"{Street}, {City} ({PostalCode})";
        }
    }

    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("code is null,");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot is null");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("greater than 0.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException(" equal to 0");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress())
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination = default)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("ExtraFee must be greater than or equal to 0.");
                _extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee, DeliveryAddress destination = default)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.");
                _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("CustomsFee must be greater than or equal to 0.");
                _customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee, DeliveryAddress destination = default)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] _shipments;
        private int _count;

        public DeliveryCenter(string centerName = "")
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                    return _shipments[index];
                return null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                        return _shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count++] = shipment;
            Console.WriteLine("Shipment Added Successfully.");
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[--_count] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("------------------------------------------");

            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("///////////////////////////////////////////");
            }
        }

        public void PrintRemainingTrackingCodes()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("------------------------------------------");
            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine($"Tracking Code: {_shipments[i].TrackingCode}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            DeliveryCenter center = new DeliveryCenter();
            Console.WriteLine("Enter Delivery Center Name:");
            center.CenterName = Console.ReadLine();

            Console.WriteLine("\n--- Enter Standard Shipment Details ---");
            Console.Write("Tracking Code: ");
            string stdCode = Console.ReadLine();
            Console.Write("Description: ");
            string stdDesc = Console.ReadLine();
            Console.Write("Weight: ");
            decimal stdWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal stdFee = decimal.Parse(Console.ReadLine());
            StandardShipment stdShipment = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee);

            Console.WriteLine("\n--- Enter Express Shipment Details ---");
            Console.Write("Tracking Code: ");
            string expCode = Console.ReadLine();
            Console.Write("Description: ");
            string expDesc = Console.ReadLine();
            Console.Write("Weight: ");
            decimal expWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal expFee = decimal.Parse(Console.ReadLine());
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());
            ExpressShipment expShipment = new ExpressShipment(expCode, expDesc, expWeight, expFee, extraFee);

            Console.WriteLine("\n--- Enter International Shipment Details ---");
            Console.Write("Tracking Code: ");
            string intCode = Console.ReadLine();
            Console.Write("Description: ");
            string intDesc = Console.ReadLine();
            Console.Write("Weight: ");
            decimal intWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal intFee = decimal.Parse(Console.ReadLine());
            Console.Write("Destination Country: ");
            string country = Console.ReadLine();
            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());
            InternationalShipment intShipment = new InternationalShipment(intCode, intDesc, intWeight, intFee, country, customsFee);

            Console.WriteLine();
            center.AddShipment(stdShipment);
            center.AddShipment(expShipment);
            center.AddShipment(intShipment);

            Console.WriteLine();
            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine("Shipment Found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine("\nEnter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();
            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            center.PrintRemainingTrackingCodes();
        }
    }
}