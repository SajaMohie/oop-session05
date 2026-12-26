using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal abstract partial class Shipment : ITrackable
    {
        public static int TotalShipmentsCreated;
        private string trackingCode;
        private string description;
        private decimal totalWeight;
        private decimal deliveryFee;
        private DeliveryAddress destination;


        //StaticConstructor
        static Shipment()
        {
            TotalShipmentsCreated = 0;

            Console.WriteLine("Shipment System Initialized");
        }
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get
            {
                return totalWeight;
            }
            set
            {
                if (value > 0)
                    totalWeight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get
            {
                return destination;
            }
            set
            {
                destination = value;
            }
        }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode) : this(trackingCode, "Un", 1, 50m, default) {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.totalWeight = 1;
            this.deliveryFee = 50m;
            this.destination = default;

            TrackingCode = trackingCode;
            Description = description;
            totalWeight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        // Overloading Methods
        //Update the weight
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        //Updating the weight after packaging
        public void UpdateWeight(decimal newWeight, decimal extraPacking)
        {
            if (newWeight > 0 && extraPacking >= 0)
                Weight = newWeight + extraPacking;
        }

        

        public abstract void PrintShipment();

        public Shipment CopyShipment()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            return copy;
        }

        //ShallowCopy
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        //DeepCopy
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            copy.Destination = new DeliveryAddress(
                this.Destination.city,
                this.Destination.street,
                this.Destination.buildingNumber
            );
            return copy;
        }

        //StaticMethod
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine("Tracking status changed to: " + newStatus);
        }

    }
}
