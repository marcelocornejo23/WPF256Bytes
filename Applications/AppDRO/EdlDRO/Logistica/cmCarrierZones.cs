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

    #region dgZoneItem
    public class dgZoneItem : Edl256.dgRow
    {
        #region Validation Unique
        private int _provinceid;
        private int _cityid;
        private int _logagentid;
        public int ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int CityID
        {
            get { return _cityid; }
            set
            {
                _cityid = value;
                RaisePropertyChanged("CityID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int LogAgentID
        {
            get { return _logagentid; }
            set
            {
                _logagentid = value;
                RaisePropertyChanged("LogAgentID");
                RaisePropertyChanged("UniqueID");
            }
        }

        public override string UniqueID
        {
            get
            {
                return ProvinceID.ToString() + "*" + CityID.ToString() + "*" + LogAgentID.ToString();
            }
        }
        #endregion

        #region Fields
        private bool _active;
        private int _deliveryhour;
        private bool _dmon;
        private bool _dtue;
        private bool _dwed;
        private bool _dthu;
        private bool _dfri;
        private bool _dsat;
        private bool _cday;
        private bool _cfri;
        private bool _csat;
        private bool _deliverypayment;
        private bool _highvalue;
        private bool _largevolumes;
        private bool _fragile;
        private bool _devorders;
        private bool _documents;
        #endregion

        #region Properties
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public int DeliveryHour
        {
            get { return _deliveryhour; }
            set { _deliveryhour = value; RaisePropertyChanged("DeliveryHour"); }
        }
        public bool DMon
        {
            get { return _dmon; }
            set { _dmon = value; RaisePropertyChanged("DMon"); }
        }
        public bool DTue
        {
            get { return _dtue; }
            set { _dtue = value; RaisePropertyChanged("DTue"); }
        }
        public bool DWed
        {
            get { return _dwed; }
            set { _dwed = value; RaisePropertyChanged("DWed"); }
        }
        public bool DThu
        {
            get { return _dthu; }
            set { _dthu = value; RaisePropertyChanged("DThu"); }
        }
        public bool DFri
        {
            get { return _dfri; }
            set { _dfri = value; RaisePropertyChanged("DFri"); }
        }
        public bool DSat
        {
            get { return _dsat; }
            set { _dsat = value; RaisePropertyChanged("DSat"); }
        }
        public bool CDay
        {
            get { return _cday; }
            set { _cday = value; RaisePropertyChanged("CDay"); }
        }
        public bool CFri
        {
            get { return _cfri; }
            set { _cfri = value; RaisePropertyChanged("CFri"); }
        }
        public bool CSat
        {
            get { return _csat; }
            set { _csat = value; RaisePropertyChanged("CSat"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public bool HighValue
        {
            get { return _highvalue; }
            set { _highvalue = value; RaisePropertyChanged("HighValue"); }
        }
        public bool LargeVolumes
        {
            get { return _largevolumes; }
            set { _largevolumes = value; RaisePropertyChanged("LargeVolumes"); }
        }
        public bool Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }
        public bool DevOrders
        {
            get { return _devorders; }
            set { _devorders = value; RaisePropertyChanged("DevOrders"); }
        }
        public bool Documents
        {
            get { return _documents; }
            set { _documents = value; RaisePropertyChanged("Documents"); }
        }
        #endregion
    }
    #endregion

    #region cmRegsCarrierZone
    public class cmRegsCarrierZone: Edl256.cmBaseINPC
    {
        #region Fields
        private int _carrierid;
        private int _carrierzoneid;
        private int _provinceid;
        private int _cityid;
        private int _searchtype;
        #endregion

        #region Properties
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set { _carrierzoneid = value; RaisePropertyChanged("CarrierZoneID"); }
        }
        public int ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public int SearchType
        {
            get { return _searchtype; }
            set { _searchtype = value; RaisePropertyChanged("SearchType"); }
        }
        #endregion

        public enCarrierZoneParam ZoneParam = new enCarrierZoneParam();

        public Edl256.FullObservableCollection<EdlDRO.dgZoneItem> ZoneItems = new Edl256.FullObservableCollection<EdlDRO.dgZoneItem>();

        #region ResetList
        public override void ResetList()
        {
            if (ZoneItems != null) ZoneItems.Clear();
        }
        #endregion
    }
    #endregion
}
