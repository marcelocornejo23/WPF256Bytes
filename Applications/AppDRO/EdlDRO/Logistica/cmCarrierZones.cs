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
        public int DeliveryHour { get; set; }
        public string PickupTime { get; set; }
        public bool ZonDefault { get; set; }
        public bool Consolidado { get; set; }
        public string Note { get; set; }
        public int InvTypeID { get; set; }
        public int EntityID { get; set; }


        public bool DMon { get; set; }
        public bool DTue{ get; set; }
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

    #region dgCarrierZone
    public class dgCarrierZone : Edl256.dgRowCrud
    {
        #region Fields
        private int _carrierzoneid;
        private string _name;
        private bool _active=true;
        private int _deliveryhour;
        private string _pickuptime="";
        private bool _zondefault;
        private bool _consolidado;
        private string _note;
        private int _invtypeid;
        private int _customerid;
        #endregion

        #region FieldsParameters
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
        public string PickupTime
        {
            get { return _pickuptime; }
            set { _pickuptime = value; RaisePropertyChanged("PickupTime"); }
        }
        public bool ZonDefault
        {
            get { return _zondefault; }
            set { _zondefault = value; RaisePropertyChanged("ZonDefault"); }
        }
        public bool Consolidado
        {
            get { return _consolidado; }
            set { _consolidado = value; RaisePropertyChanged("Consolidado"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        #endregion

        #region PropertiesParameters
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
}
