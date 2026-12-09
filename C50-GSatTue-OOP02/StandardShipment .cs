using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class StandardShipment : Shipment
    {
        StandardShipment()
        {

        }


        StandardShipmen() : base(trackingCode, description, weight,
                   deliveryFee, destination) {
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;

        }

    }

}
}
