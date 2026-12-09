using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class Shipment
    {
        private string TrackingCode;
        private string Description;
        private double Weight;
        private decimal DeliveryFee;

        public string DeliveryAddress destination;

       public Shipment()
        {

        }

         public Shipment(string TrackingCode)
        {
            this.TrackingCode = TrackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = dafault;
        }


        public Shipment(string TrackingCode, string Description, int Weight,
            int DeliveryFee, DeliveryAddress destination)
        {

            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.destination = destination;

        }

        public double UpdateDeliveryFee(decimal newFee)
        {
            if (DeliveryFee > 0)
            {
                DeliveryFee += newFee;
                return DeliveryFee;
            }
        }


        public string PrintShipment()
        {
            return "TrackingCode : " + TrackingCode + "Description : " + Description + "Weight : " + Weight
                + "Delivery Fee:" + DeliveryFee + "Estimated Cost: " EstimatedCost;
        }

        public double EstimatedCost
        {
            return DeliveryFee + (Weight*5);
        }


}
}
