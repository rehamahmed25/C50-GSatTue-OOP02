using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class InternationalShipment
    {
        string DestinationCountry;
        decimal CustomsFee;

        InternationalShipment(): base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            this.CustomsFee = CustomsFee;
            this.DestinationCountry = DestinationCountry;
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;

        }

        public string DestinationCountry
        {
            get { return DestinationCountry;
            }
            set{
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("invalid ");

                DestinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return CustomsFee;
            }
            set { 
            
                if (value < 0)
                    throw new ArgumentException("invalid");

                CustomsFee = value;
            }
        }

        
       public override double EstimatedCost
        {
            return base.EstimatedCost + CustomsFee;
    }
        
}
