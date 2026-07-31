using Route_Assignment_5_Ch.Strusts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_5_Ch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1 

            //DeliveryAddress delivery1 = new DeliveryAddress()
            //{
            //    City = "Cairo",
            //    Street = "Talaat Harb",
            //    BuildingNumber = 19
            //};

            //DeliveryAddress delivery2 = delivery1;
            //delivery2.BuildingNumber = 10;

            //Console.WriteLine(delivery1.GetFullAddress());
            //Console.WriteLine("====================================");
            //Console.WriteLine(delivery2.GetFullAddress()); // Struct is value type

            #endregion

            #region Question 2

            //DeliveryAddress address =  new DeliveryAddress("Cairo", "Ramses", 20);
            //Shipment shipment = new Shipment("TR100","Laptop",5,100,address);

            //Console.WriteLine(shipment.TrackingCode);
            //Console.WriteLine(shipment.Description);
            //Console.WriteLine(shipment.Weight);
            //Console.WriteLine(shipment.DeliveryFee);
            //Console.WriteLine(shipment.EstimatedCost);
            //Console.WriteLine(shipment.Destination.GetFullAddress());

            //shipment.UpdateDeliveryFee(150);
            //shipment.PrintShipment();
            #endregion

            #region Question 3 

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();
                Console.Write("Description: ");
                string description = Console.ReadLine();
                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city = Console.ReadLine();
                Console.Write("Street: ");
                string street = Console.ReadLine();
                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                center.AddShipment(shipment);
            }

            #endregion
        }
    }
}
