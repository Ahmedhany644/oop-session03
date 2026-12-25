namespace deleted2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question_1
            // Q1 Overloading, Overriding, and Binding
            // a) What is the difference between Method Overloading and Method Overriding?
            // b) What is the difference between Static Binding and Dynamic Binding?

            //SOLUTION

            // a) Method Overloading: several methods with the SAME name but DIFFERENT parameters (number, type, or order)
            //    in the same class. Example: UpdateWeight(decimal) and UpdateWeight(decimal, decimal).
            //    It's resolved at compile time.
            //    Method Overriding: a child class gives a NEW implementation to a virtual/abstract method of its parent,
            //    with the SAME name and signature, using virtual in the parent and override in the child.
            //    It's resolved at runtime.

            // b) Static Binding (early binding): the compiler decides which method to call at compile time,
            //    based on the declared type. Used for overloaded methods, non-virtual methods, and static methods.
            //    Dynamic Binding (late binding): the method to call is decided at runtime, based on the ACTUAL
            //    object type, not the declared type. Used for virtual/override methods.
            //    Example: Shipment s = new ExpressShipment(...); s.PrintShipment(); runs the Express version.

            #endregion

            #region question_2
            // Q2 Sealed Classes and Methods
            // a) What is the purpose of the sealed keyword when applied to a class?
            // b) What is the difference between a sealed class and a sealed method?
            // c) Can a sealed method be overridden? Why?

            //SOLUTION

            // a) It prevents the class from being inherited. Used when the class is complete and its behavior
            //    must not be changed or extended (like CompletedShipment).

            // b) - A sealed class can't be inherited at all.
            //    - A sealed method can't be overridden any more in the classes below, but the class itself
            //      can still be inherited. It's used only together with override.

            // c) No. Marking an override as sealed stops the chain of overriding, so the child classes can use
            //    the method but can't change it again. This protects the behavior that the designer
            //    wants to stay fixed.

            #endregion

            #region practical_Driver
            // 5 Class Relationships (Aggregation)
            // Create a Driver class (DriverId, FullName, PhoneNumber).
            // The driver must be able to exist independently of the delivery center.

            //SOLUTION

            //public class Driver
            //{
            //    public int DriverId { get; set; }
            //    public string FullName { get; set; }
            //    public string PhoneNumber { get; set; }
            //
            //    public Driver(int driverId, string fullName, string phoneNumber)
            //    {
            //        DriverId = driverId;
            //        FullName = fullName;
            //        PhoneNumber = phoneNumber;
            //    }
            //}

            #endregion

            #region practical_Shipment
            // 1 Update the Shipment Class
            // Keep every member from Assignment 02, then:
            // - EstimatedCost becomes a virtual property
            // - PrintShipment() becomes a virtual method
            // - Method Overloading: two versions of UpdateWeight:
            //   1) updates the shipment weight
            //   2) updates the shipment weight after adding the extra packing weight
            // 5 Composition: every Shipment owns exactly one DeliveryAddress (Destination), created with the shipment.

            //SOLUTION

            //public class Shipment
            //{
            //    private string _trackingCode = "UNKNOWN";
            //    private string _description = "Unknown";
            //    private decimal _weight = 1;
            //    private decimal _deliveryFee = 50;
            //
            //    public string TrackingCode
            //    {
            //        get => _trackingCode;
            //        private set
            //        {
            //            if (!string.IsNullOrWhiteSpace(value))
            //                _trackingCode = value;
            //        }
            //    }
            //
            //    public string Description
            //    {
            //        get => _description;
            //        set
            //        {
            //            if (!string.IsNullOrWhiteSpace(value))
            //                _description = value;
            //        }
            //    }
            //
            //    public decimal Weight
            //    {
            //        get => _weight;
            //        set
            //        {
            //            if (value > 0)
            //                _weight = value;
            //        }
            //    }
            //
            //    public decimal DeliveryFee
            //    {
            //        get => _deliveryFee;
            //        private set
            //        {
            //            if (value > 0)
            //                _deliveryFee = value;
            //        }
            //    }
            //
            //    // Composition: the address belongs to this shipment only (a struct is stored inside the shipment itself)
            //    public DeliveryAddress Destination { get; set; }
            //
            //    // virtual: each child class can override it to calculate its own cost
            //    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);
            //
            //    // Constructor Overloading
            //    public Shipment(string trackingCode)
            //        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            //    {
            //    }
            //
            //    public Shipment(string trackingCode, string description, decimal weight,
            //                    decimal deliveryFee, DeliveryAddress destination)
            //    {
            //        TrackingCode = trackingCode;
            //        Description = description;
            //        Weight = weight;
            //        DeliveryFee = deliveryFee;
            //        Destination = destination;
            //    }
            //
            //    public void UpdateDeliveryFee(decimal newFee)
            //    {
            //        if (newFee > 0)
            //            DeliveryFee = newFee;
            //    }
            //
            //    // Method Overloading (resolved at compile time by the parameters)
            //    public void UpdateWeight(decimal newWeight)
            //    {
            //        Weight = newWeight;
            //    }
            //
            //    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            //    {
            //        Weight = newWeight + extraPackingWeight;
            //    }
            //
            //    // virtual: every child class will override it
            //    public virtual void PrintShipment()
            //    {
            //        Console.WriteLine($"Tracking Code : {TrackingCode}");
            //        Console.WriteLine($"Description   : {Description}");
            //        Console.WriteLine($"Weight        : {Weight} KG");
            //        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //}

            #endregion

            #region practical_StandardShipment
            // StandardShipment: constructor chaining with base(...), uses the inherited EstimatedCost unmodified,
            // overrides PrintShipment().

            //SOLUTION

            //public class StandardShipment : Shipment
            //{
            //    public StandardShipment(string trackingCode, string description, decimal weight,
            //                            decimal deliveryFee, DeliveryAddress destination)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //    }
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("Standard Shipment\n");
            //        base.PrintShipment();
            //    }
            //}

            #endregion

            #region practical_ExpressShipment
            // ExpressShipment: EstimatedCost = DeliveryFee + (Weight x 5) + ExtraFee, prints Extra Fee as well.

            //SOLUTION

            //public class ExpressShipment : Shipment
            //{
            //    private decimal _extraFee;
            //
            //    public decimal ExtraFee
            //    {
            //        get => _extraFee;
            //        set
            //        {
            //            if (value >= 0)
            //                _extraFee = value;
            //        }
            //    }
            //
            //    public ExpressShipment(string trackingCode, string description, decimal weight,
            //                           decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //        ExtraFee = extraFee;
            //    }
            //
            //    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("Express Shipment\n");
            //        Console.WriteLine($"Tracking Code : {TrackingCode}");
            //        Console.WriteLine($"Description   : {Description}");
            //        Console.WriteLine($"Weight        : {Weight} KG");
            //        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            //        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //}

            #endregion

            #region practical_InternationalShipment
            // InternationalShipment: EstimatedCost = DeliveryFee + (Weight x 5) + CustomsFee,
            // prints Destination Country and Customs Fee.
            // 9 Sealed Method: add a virtual GenerateCustomsReport() here.
            // PriorityInternationalShipment overrides it and marks the override sealed.

            //SOLUTION

            //public class InternationalShipment : Shipment
            //{
            //    private string _destinationCountry = "Unknown";
            //    private decimal _customsFee;
            //
            //    public string DestinationCountry
            //    {
            //        get => _destinationCountry;
            //        set
            //        {
            //            if (!string.IsNullOrWhiteSpace(value))
            //                _destinationCountry = value;
            //        }
            //    }
            //
            //    public decimal CustomsFee
            //    {
            //        get => _customsFee;
            //        set
            //        {
            //            if (value >= 0)
            //                _customsFee = value;
            //        }
            //    }
            //
            //    public InternationalShipment(string trackingCode, string description, decimal weight,
            //                                 decimal deliveryFee, DeliveryAddress destination,
            //                                 string destinationCountry, decimal customsFee)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //        DestinationCountry = destinationCountry;
            //        CustomsFee = customsFee;
            //    }
            //
            //    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("International Shipment\n");
            //        Console.WriteLine($"Tracking Code       : {TrackingCode}");
            //        Console.WriteLine($"Description         : {Description}");
            //        Console.WriteLine($"Weight              : {Weight} KG");
            //        Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            //        Console.WriteLine($"Destination Country : {DestinationCountry}");
            //        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            //        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
            //    }
            //
            //    public virtual void GenerateCustomsReport()
            //    {
            //        Console.WriteLine($"Customs report for {TrackingCode} to {DestinationCountry}: customs fee {CustomsFee} EGP");
            //    }
            //}
            //
            //public class PriorityInternationalShipment : InternationalShipment
            //{
            //    public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
            //                                         decimal deliveryFee, DeliveryAddress destination,
            //                                         string destinationCountry, decimal customsFee)
            //        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
            //    {
            //    }
            //
            //    // sealed override: PriorityInternationalShipment's children (if any) can't override this method again
            //    public sealed override void GenerateCustomsReport()
            //    {
            //        Console.WriteLine($"[PRIORITY] Customs report for {TrackingCode}: fast-track clearance to {DestinationCountry}");
            //    }
            //}

            #endregion

            #region practical_CompletedShipment
            // 8 Sealed Class: CompletedShipment inherits from Shipment and is sealed.

            //SOLUTION

            //public sealed class CompletedShipment : Shipment
            //{
            //    public CompletedShipment(string trackingCode, string description, decimal weight,
            //                             decimal deliveryFee, DeliveryAddress destination)
            //        : base(trackingCode, description, weight, deliveryFee, destination)
            //    {
            //    }
            //
            //    public override void PrintShipment()
            //    {
            //        Console.WriteLine("Completed Shipment\n");
            //        base.PrintShipment();
            //    }
            //}

            #endregion

            #region practical_DeliveryCenter
            // 6 Update DeliveryCenter
            // Keep: the Shipment array, AddShipment(), RemoveShipment(), and both indexers.
            // Add a Driver property (Aggregation: the Driver is created outside and only referenced here).
            // PrintAllShipments() just calls shipment.PrintShipment(), with no type checking: dynamic binding.

            //SOLUTION

            //public class DeliveryCenter
            //{
            //    private Shipment[] _shipments = new Shipment[20];
            //
            //    public string CenterName { get; set; }
            //
            //    // Aggregation: the driver exists independently, the center only holds a reference to it
            //    public Driver Driver { get; set; }
            //
            //    public Shipment this[int index]
            //    {
            //        get
            //        {
            //            if (index < 0 || index >= _shipments.Length)
            //                return null;
            //            return _shipments[index];
            //        }
            //        set
            //        {
            //            if (index >= 0 && index < _shipments.Length)
            //                _shipments[index] = value;
            //        }
            //    }
            //
            //    public Shipment this[string trackingCode]
            //    {
            //        get
            //        {
            //            foreach (Shipment shipment in _shipments)
            //            {
            //                if (shipment != null && shipment.TrackingCode == trackingCode)
            //                    return shipment;
            //            }
            //            return null;
            //        }
            //    }
            //
            //    public bool AddShipment(Shipment shipment)
            //    {
            //        for (int i = 0; i < _shipments.Length; i++)
            //        {
            //            if (_shipments[i] == null)
            //            {
            //                _shipments[i] = shipment;
            //                return true;
            //            }
            //        }
            //        return false;
            //    }
            //
            //    public bool RemoveShipment(string trackingCode)
            //    {
            //        for (int i = 0; i < _shipments.Length; i++)
            //        {
            //            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            //            {
            //                _shipments[i] = null;
            //                return true;
            //            }
            //        }
            //        return false;
            //    }
            //
            //    public void PrintAllShipments()
            //    {
            //        Console.WriteLine("==========================================");
            //        Console.WriteLine("Delivery Center");
            //        Console.WriteLine("==========================================\n");
            //        Console.WriteLine($"Driver : {Driver?.FullName}\n");
            //
            //        foreach (Shipment shipment in _shipments)
            //        {
            //            if (shipment != null)
            //            {
            //                Console.WriteLine("------------------------------------------\n");
            //                shipment.PrintShipment();   // Dynamic binding: the real type decides which override runs
            //                Console.WriteLine();
            //            }
            //        }
            //    }
            //}

            #endregion

            #region practical_DeliveryHelper
            // 7 Create DeliveryHelper
            // A static class with void PrintShipmentDetails(Shipment shipment).
            // It calls shipment.PrintShipment(): whichever override matches the real type runs automatically.

            //SOLUTION

            //public static class DeliveryHelper
            //{
            //    public static void PrintShipmentDetails(Shipment shipment)
            //    {
            //        shipment.PrintShipment();
            //    }
            //}

            #endregion

            #region practical_Main
            // 10 Main() Checklist
            // a. Create a Driver.
            // b. Create a DeliveryCenter.
            // c. Assign the Driver to the DeliveryCenter.
            // d. Create one StandardShipment.
            // e. Create one ExpressShipment.
            // f. Create one InternationalShipment.
            // g. Add all shipments to the DeliveryCenter.
            // h. Print all shipments using PrintAllShipments().
            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            // j. Demonstrate both versions of UpdateWeight().
            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            // l. Demonstrate the sealed class and sealed method (comments or code).

            //SOLUTION

            //// a, b, c
            //Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            //DeliveryCenter center = new DeliveryCenter();
            //center.Driver = driver;
            //
            //// d, e, f
            //StandardShipment standard = new StandardShipment(
            //    "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir St", 15));
            //ExpressShipment express = new ExpressShipment(
            //    "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Nasr St", 20), 30);
            //InternationalShipment international = new InternationalShipment(
            //    "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main St", 5), "Germany", 100);
            //
            //// g
            //center.AddShipment(standard);
            //center.AddShipment(express);
            //center.AddShipment(international);
            //
            //// h
            //center.PrintAllShipments();
            //
            //// i
            //Console.WriteLine("==========================================");
            //Console.WriteLine("Printing Using DeliveryHelper...\n");
            //DeliveryHelper.PrintShipmentDetails(standard);
            //Console.WriteLine("\nStandard Shipment Printed Successfully.\n");
            //DeliveryHelper.PrintShipmentDetails(express);
            //Console.WriteLine("\nExpress Shipment Printed Successfully.\n");
            //DeliveryHelper.PrintShipmentDetails(international);
            //Console.WriteLine("\nInternational Shipment Printed Successfully.\n");
            //
            //// j: both overloads of UpdateWeight
            //Console.WriteLine("==========================================");
            //Console.WriteLine("Updating Weight...\n");
            //Console.WriteLine($"Original Weight : {standard.Weight} KG");
            //standard.UpdateWeight(5);
            //Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            //standard.UpdateWeight(5, 0.5m);
            //Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG\n");
            //
            //// k: Shipment[] with mixed types (one declared type, different real types)
            //Console.WriteLine("==========================================");
            //Console.WriteLine("Printing Using Shipment[]...\n");
            //Shipment[] shipments = { standard, express, international };
            //foreach (Shipment shipment in shipments)
            //{
            //    shipment.PrintShipment();   // dynamic binding
            //    Console.WriteLine();
            //}
            //Console.WriteLine("==========================================");
            //
            //// l: sealed class and sealed method
            //CompletedShipment completed = new CompletedShipment(
            //    "SH004", "Book", 1, 40, new DeliveryAddress("Cairo", "Tahrir St", 15));
            //completed.PrintShipment();
            //
            //PriorityInternationalShipment priority = new PriorityInternationalShipment(
            //    "SH005", "Documents", 1, 150, new DeliveryAddress("Paris", "Rue 1", 3), "France", 20);
            //priority.GenerateCustomsReport();
            //
            //// This would NOT compile (CS0509: cannot derive from sealed type 'CompletedShipment'):
            //// public class ArchivedShipment : CompletedShipment { }
            //
            //// This would NOT compile (CS0239: cannot override because it is sealed):
            //// public class SuperPriorityShipment : PriorityInternationalShipment
            //// {
            ////     public override void GenerateCustomsReport() { }
            //// }

            #endregion
        }
    }
}
