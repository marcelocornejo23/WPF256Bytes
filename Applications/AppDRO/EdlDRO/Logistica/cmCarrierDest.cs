using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region enCarrierDest
    public class enCarrierDest
    {
        public int CarrierID;
        public string CarrierName;
        public int CarrierZoneID;
        public string CarrierZoneName;
        public bool Active;
        public int OrdNum;
        public int DeliveryHour;
        public string PickupTime;
        public bool PickupRequest;
        public bool Consolidado;
        public string Note;
        public int InvTypeID;
        public int CustomerID;

        public bool DMon;
        public bool DTue;
        public bool DWed;
        public bool DThu;
        public bool DFri;
        public bool DSat;
        public bool CDay;
        public bool CFri;
        public bool CSat;
        public bool DeliveryPayment;
        public bool LargeVolumes;
        public bool HighValue;
        public bool Fragile;
        public bool DevOrders;
        public bool Documents;
        public int NotDispatch;
    }
    #endregion
}
