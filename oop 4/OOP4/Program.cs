namespace OOP4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Questions
            // Q1 
            //A 
            // the process of hiding the implementation details  and showing only the essential features of an object to the user
            //B 
            // because we use it to 1- redues complextic, 2- improves maintainablitity
            //3- enhanxes security 4 - promotos flexibility

            // Q2
            // A
            // abstract class can have a fields , can use any access modifier, can have a ctor,  can have abstract and concerte methods
            // interface cannot have a fields ,  members are public by default, cannot hava a ctor , only anbstract methods thats before the C# 8 after this can have default and static methods

            //B
            // when you want to provide a common structure for related classes,
            // when you want to hide complex implementation , when multiple classes should have the same behavior


            //C
            // no you can it because C# dosent support multiple Classes inhrets ,
            // yes you can implemnet multiple interface so because think of it a person can take alot of contracts 

            #endregion
            // Create Delivery Addresses
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Nasr City", 10);
            DeliveryAddress address2 = new DeliveryAddress("Giza", "Dokki", 20);
            DeliveryAddress address3 = new DeliveryAddress("London", "Oxford Street", 30);

            // Create Shipments
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 5, 95, address1);

            ExpressShipment express = new ExpressShipment(
                50m, "EX002", "Mobile", 2, 150, address2);

            InternationalShipment international = new InternationalShipment(
                "UK", 200m, "IN003", "Electronics", 10, 300, address3);

            // Create Delivery Center
            DeliveryCenter center = new DeliveryCenter();

            // Add Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Print Shipment Details
            center.PrintAllShipments();

            // Print Tracking Statuses
            center.PrintTrackingStatuses();

            // Delivery Report
            DeliveryReport report = new DeliveryReport();

            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            // ITrackable Array
            ITrackable[] trackableShipments =
            {
        standard,
        express,
        international
    };

            foreach (ITrackable item in trackableShipments)
            {
                Console.WriteLine(item.GetTrackingStatus());
            }

            // IInsurable Array
            IInsurable[] insurableShipments =
            {
        standard,
        express,
        international
    };

            foreach (IInsurable item in insurableShipments)
            {
                Console.WriteLine(item.CalculateInsurance());
            }


        }
    }
}
