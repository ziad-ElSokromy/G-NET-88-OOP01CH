using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_5_Ch.Strusts
{
    #region Question 2

    public struct Shipment
    {

        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string Description
        {
            get
            {
                return Description;
            }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Description = value;
                }
            }
        }

        public double Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0)
                {
                    weight = value;
                }

                else
                {
                    Console.WriteLine("Wieght must be greater than zero.");
                }
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

                else
                {
                    Console.WriteLine("Delivery Fee must be greater than Zero.");
                }
            }
        }

        public double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + (Weight * 5);
            }
        }

        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            description = "";
            weight = 0;
            deliveryFee = 0;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = "";
            this.description = "";
            this.weight = 1;
            this.deliveryFee = 50;
            Destination = destination;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }

        #endregion} 
    }
