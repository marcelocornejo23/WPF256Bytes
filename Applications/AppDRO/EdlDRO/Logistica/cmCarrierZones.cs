using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enCarrierZone
    public class enCarrierZone
    {
        public int CarrierZoneID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int CarrierID { get; set; }
        public string CarrierName { get; set; }
        public bool ZonDefault { get; set; }
        public string PickupTime { get; set; }
    }
    #endregion

    #region dgCarrierZone
    public class dgCarrierZone : Edl256.dgRowCrud
    {
        private int _carrierzoneid;
        private string _name;
        private bool _active=true;
        private bool _zondefault;
        private string _pickuptime="";

        #region Validation Unique
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set
            {
                _carrierzoneid = value;
                RaisePropertyChanged("CarrierZoneID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                RaisePropertyChanged("Name");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CarrierZoneID.ToString() + "*" + Name.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        //public override string CheckColumns(string ColumnName)
        //{

        //    string ErrorMsg = "";
        //    switch (ColumnName)
        //    {
        //        case "Name":
        //            if (string.IsNullOrEmpty(Name))
        //                ErrorMsg = "EL NOMBRE DE LA ZONA NO PUEDE QUEDAR VACIO";
        //            break;
        //    }
        //    return ErrorMsg;
        //}
        #endregion
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool ZonDefault
        {
            get { return _zondefault; }
            set { _zondefault = value; RaisePropertyChanged("ZonDefault"); }
        }
        public string PickupTime
        {
            get { return _pickuptime; }
            set { _pickuptime = value; RaisePropertyChanged("PickupTime"); }
        }
    }
    #endregion
}
