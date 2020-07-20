using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enCarrier
    public class enCarrier: Edl256.cmBaseINPC
    {
        public string Name { get; set; }
        public bool Active { get; set; }
        public string DCarrierName { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public int CityID { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public bool PickupRequest { get; set; }

        private int _carrierid;
        private int _dcarrierzoneid;
        private bool _owncarrier;
        private bool _dirdispatch;
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID");}
        }
        public int DCarrierZoneID
        {
            get { return _dcarrierzoneid; }
            set { _dcarrierzoneid = value; RaisePropertyChanged("DCarrierZoneID"); }
        }
        public bool OwnCarrier
        {
            get { return _owncarrier; }
            set
            {
                _owncarrier = value;
                RaisePropertyChanged("OwnCarrier");
            }
        }
        public bool DirDispatch
        {
            get { return _dirdispatch; }
            set
            {
                _dirdispatch = value;
                RaisePropertyChanged("DirDispatch");
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (_owncarrier)
                    retval = "R";
                else
                {
                    if (_dcarrierzoneid != 0)
                    {
                        retval = "O";
                    }
                    else
                    {
                        if (_carrierid == 0 || _carrierid == 999)
                            retval = "D";
                        else
                            retval = _dirdispatch ? "G" : "Y";
                    }
                }
                return retval;
            }
        }
        public bool NotDispatch
        {
            get
            {
                bool retval = false;
                if (_carrierid==999)
                    retval = true;
                return retval;
            }
        }
        public bool PreDispatch
        {
            get
            {
                bool retval = false;
                if (_dcarrierzoneid != 0)
                    retval = true;
                return retval;
            }
        }
    }
    #endregion

    #region cmCarrier
    public class cmCarrier : Edl256.cmCRUD
    {
        private int _carrierid;
        private string _name;
        private string _shortname;
        private bool? _active;
        private bool? _enabled;
        private int _dcarrierzoneid;
        private int _supplierid;
        private int _cityid;
        private string _postalcode;
        private string _provcode;
        private string _provincename;
        private string _cityname;
        private string _citypostalcode;
        private string _addressstreet;
        private string _addressnumber;
        private int _addressfloor;
        private string _contact;
        private string _schedule;
        private string _email;
        private string _phone;
        private string _fax;
        private string _note;

        private string _pickuptime;
        private bool? _pickuprequest;
        private bool? _pickuptimestop;
        private bool? _owncarrier;
        private bool? _dirdispatch;

        private string _shipfileemail;
        private bool? _shipfileesp;
        private bool? _shipfiletxt;
        private bool? _shipfilexls;
        private bool? _shipfilepdf;
        private bool? _shipfilezip;
        private bool? _shiptxtheader;
        private bool? _shiptxtschema;
        private bool? _shiptxtfixed;
        private string _shiptxtseparator;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string ShortName
        {
            get { return _shortname; }
            set { _shortname = value; RaisePropertyChanged("ShortName"); }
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
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public int DCarrierZoneID
        {
            get { return _dcarrierzoneid; }
            set { _dcarrierzoneid = value; RaisePropertyChanged("DCarrierZoneID"); }
        }
        public string AddressStreet
        {
            get { return _addressstreet; }
            set { _addressstreet = value; RaisePropertyChanged("AddressStreet"); }
        }
        public string AddressNumber
        {
            get { return _addressnumber; }
            set { _addressnumber = value; RaisePropertyChanged("AddressNumber"); }
        }
        public int AddressFloor
        {
            get { return _addressfloor; }
            set { _addressfloor = value; RaisePropertyChanged("AddressFlor"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string CityPostalCode
        {
            get { return _citypostalcode; }
            set { _citypostalcode = value; RaisePropertyChanged("CityPostalCode"); }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; RaisePropertyChanged("Email"); }
        }
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; RaisePropertyChanged("Phone"); }
        }
        public string Fax
        {
            get { return _fax; }
            set { _fax = value; RaisePropertyChanged("Fax"); }
        }
        public string Contact
        {
            get { return _contact; }
            set { _contact = value; RaisePropertyChanged("Contact"); }
        }
        public string Schedule
        {
            get { return _schedule; }
            set { _schedule = value; RaisePropertyChanged("Schedule"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public string PickupTime
        {
            get { return _pickuptime; }
            set { _pickuptime = value; RaisePropertyChanged("PickupTime"); }
        }
        public bool? PickupRequest
        {
            get { return _pickuprequest; }
            set { _pickuprequest = value; RaisePropertyChanged("PickupRequest"); }
        }
        public bool? PickupTimeStop
        {
            get { return _pickuptimestop; }
            set { _pickuptimestop = value; RaisePropertyChanged("PickupTimeStop"); }
        }
        public bool? OwnCarrier
        {
            get { return _owncarrier; }
            set { _owncarrier = value; RaisePropertyChanged("OwnCarrier"); }
        }
        public bool? DirDispatch
        {
            get { return _dirdispatch; }
            set { _dirdispatch = value; RaisePropertyChanged("DirDispatch"); }
        }

        public string ShipFileEmail
        {
            get { return _shipfileemail; }
            set { _shipfileemail = value; RaisePropertyChanged("ShipFileEmail"); }
        }
        public bool? ShipFileEsp
        {
            get { return _shipfileesp; }
            set { _shipfileesp = value; RaisePropertyChanged("ShipFileEsp"); }
        }
        public bool? ShipFileTxt
        {
            get { return _shipfiletxt; }
            set { _shipfiletxt = value; RaisePropertyChanged("ShipFileTxt"); }
        }
        public bool? ShipFileXls
        {
            get { return _shipfilexls; }
            set { _shipfilexls = value; RaisePropertyChanged("ShipFileXls"); }
        }
        public bool? ShipFilePdf
        {
            get { return _shipfilepdf; }
            set { _shipfilepdf = value; RaisePropertyChanged("ShipFilePdf"); }
        }
        public bool? ShipFileZip
        {
            get { return _shipfilezip; }
            set { _shipfilezip = value; RaisePropertyChanged("ShipFileZip"); }
        }
        public bool? ShipTxtHeader
        {
            get { return _shiptxtheader; }
            set { _shiptxtheader = value; RaisePropertyChanged("ShipTxtHeader"); }
        }
        public bool? ShipTxtSchema
        {
            get { return _shiptxtschema; }
            set { _shiptxtschema = value; RaisePropertyChanged("ShipTxtSchema"); }
        }
        public bool? ShipTxtFixed
        {
            get { return _shiptxtfixed; }
            set { _shiptxtfixed = value; RaisePropertyChanged("ShipTxtFixed"); }
        }
        public string ShipTxtSeparator
        {
            get { return _shiptxtseparator; }
            set { _shiptxtseparator = value; RaisePropertyChanged("ShipTxtSeparator"); }
        }
    }
    #endregion

    #region dgCarrierZone
    public class dgCarrierZone : Edl256.dgRowCrud
    {
        #region Fields
        private int _carrierzoneid;
        private string _name;
        private bool _active = true;
        private int _deliveryhour;
        private string _pickuptime = "";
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
        public override string CheckColumns(string ColumnName)
        {

            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Name":
                    if (string.IsNullOrEmpty(Name))
                        ErrorMsg = "EL NOMBRE DE LA ZONA NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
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

    #region cmCrudCarrier
    public class cmCrudCarrier : cmCarrier
    {
        public Edl256.FullObservableCollection<EdlDRO.dgCarrierZone> CarrierZones = new Edl256.FullObservableCollection<EdlDRO.dgCarrierZone>();

        #region ResetList
        public override void ResetList()
        {
            if (CarrierZones != null) CarrierZones.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(CarrierZones.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    CarrierZones.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgCarrierZone":
                    CarrierZones.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region DuplicateItemList
        public override void DuplicateItemList(Edl256.dgRow oRow)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgCarrierZone":
                    EdlDRO.dgCarrierZone obj = new EdlDRO.dgCarrierZone();
                    Edl256.InpcHelper.CopyObject((EdlDRO.dgCarrierZone)oRow, obj);
                    obj.CarrierZoneID = 0;
                    obj.Name = "";
                    CarrierZones.Add(obj);
                    break;
            }
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgCarrierZone":
                    CarrierZones.RemoveAt(prevIndex);
                    CarrierZones.Insert(currIndex, (EdlDRO.dgCarrierZone)oRow);
                    break;
            }
        }
        #endregion
    }
    #endregion





    #region enCarrierDestination
    //REVISAR//
    public class enCarrierDestination
    {
        public int CarrierID;
        public string CarrierName;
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
    }
    #endregion
}
