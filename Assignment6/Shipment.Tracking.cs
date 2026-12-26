using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    //PartialClass
    internal abstract partial class Shipment
    {
        private string trackingStatus = "In Transit";
        public abstract string GetTrackingStatus();

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                if (trackingStatus != newStatus)
                {
                    trackingStatus = newStatus;

                    OnTrackingStatusChanged(newStatus);
                }
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);

    }
}
