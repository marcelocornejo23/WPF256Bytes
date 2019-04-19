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

    #region cmCarrierZone
    public class cmCarrierZone : Edl256.cmCRUD
    {
        private int _carrierzoneid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _carrierid;
        private bool? _zondefault;
        private string _pickuptime;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set { _carrierzoneid = value; RaisePropertyChanged("CarrierZoneID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public bool? ZonDefault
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

    #region dgCarrierZone
    public class dgCarrierZone : Edl256.dgRowCrud
    {
        private int _carrierzoneid;
        private string _carrierzonename;
        private bool? _active;
        private bool? _zondefault;
        private string _pickuptime;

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
        public override string UniqueID
        {
            get
            {
                return CarrierZoneID.ToString();
            }
        }
        #endregion
        public string CarrierZoneName
        {
            get { return _carrierzonename; }
            set { _carrierzonename = value; RaisePropertyChanged("CarrierZoneName"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? ZonDefault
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
