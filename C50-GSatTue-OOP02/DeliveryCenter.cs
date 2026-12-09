using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class DeliveryCenter
    {
        string CenterNameType;

        private Shipment[] shipment = new Shipment[20];

        public DeliveryCenter()
        {

        }
        public bool AddShipment(string element)
        {

            Shipment[] += element;
            if (Shipment.Length < 10) return true;
            if (Shipment.Length > 10) return false;


        }
        public bool RemoveShipment(string TrackingCode) {
            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i]== TrackingCode)
                {
                    return true;
                }
                return false;
            }
        }
        public int PrintAllShipments()
        {
            for (int i = 0; i < shipment.Length; i++)
            {
               Console.WriteLine(shipment[i]);
            }
        }

    }
}
