using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enCarrierZoneParam
    public class enCarrierZoneParam
    {
        public int DeliveryHour { get; set; }
        public bool DMon { get; set; }
        public bool DTue { get; set; }
        public bool DWed { get; set; }
        public bool DThu { get; set; }
        public bool DFri { get; set; }
        public bool DSat { get; set; }
        public bool CDay { get; set; }
        public bool CFri { get; set; }
        public bool CSat { get; set; }

        public bool DeliveryPayment { get; set; }
        public bool LargeVolumes { get; set; }
        public bool HighValue { get; set; }
        public bool Fragile { get; set; }
        public bool DevOrders { get; set; }
        public bool Documents { get; set; }
    }
    #endregion

    #region enCarrierZone
    public class enCarrierZone: enCarrierZoneParam
    {
        public int CarrierZoneID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int CarrierID { get; set; }
        public string CarrierName { get; set; }
        public string PickupTime { get; set; }
        public bool ZonDefault { get; set; }
        public bool Consolidado { get; set; }
        public string Note { get; set; }
        public int InvTypeID { get; set; }
        public int CustomerID { get; set; }
    }
    #endregion

    #region enCarrierZones
    public class enCarrierZones
    {
        public int CarrierZoneID { get; set; }
        public string CarrierZoneName { get; set; }
        public bool Active { get; set; }
        public int CarrierID { get; set; }
        public string CarrierName { get; set; }
        public int DCarrierZoneID { get; set; }
    }
    #endregion
}
