using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }
        ExpressShipment()
        {

        }

        ExpressShipment() : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            this.ExtraFee = ExtraFee;
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;


        }

        public decimal ExtraFee
        {
            get { return ExtraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("not correct value");

                extraFee = value;
            }
        }

        public override double EstimatedCost
        {
            return base.EstimatedCost + ExtraFee ;
        }
}
}
