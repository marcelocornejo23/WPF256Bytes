using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmPackage
    public class cmPackage : Edl256.cmDocs
    {
        #region Fields
        private int _packid;
        private int _carrierid;
        private string _carriername;
        private int _carrierzoneid;
        private string _carrierzonename;
        private int _servicetypeid;
        private int _shiptypeid;
        private int _boxes;
        private bool? _boxgeneric;
        private int _entityid;
        private string _entityname;
        private int _agentid;
        private string _agentname;
        private string _address;
        private string _postalcode;
        private int _cityid;
        private string _cityname;
        private string _provcode;
        private string _addressnote = "";
        private int _priority;
        private bool? _deliverypayment;
        private int _coldtype;
        private int _reentry;
        private int _doccopies;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value; RaisePropertyChanged("PackID");
                RaisePropertyChanged("PackCode");
            }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public int CarrierZoneID
        {
            get { return _carrierzoneid; }
            set { _carrierzoneid = value; RaisePropertyChanged("CarrierZoneID"); }
        }
        public string CarrierZoneName
        {
            get { return _carrierzonename; }
            set { _carrierzonename = value; RaisePropertyChanged("CarrierZoneName"); }
        }
        public int ServiceTypeID
        {
            get { return _servicetypeid; }
            set { _servicetypeid = value; RaisePropertyChanged("ServiceTypeID"); }
        }
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set
            {
                _shiptypeid = value; RaisePropertyChanged("ShipTypeID");
                RaisePropertyChanged("PackCode");
            }
        }
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }
        public bool? BoxGeneric
        {
            get { return _boxgeneric; }
            set { _boxgeneric = value; RaisePropertyChanged("BoxGeneric"); }
        }
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string AddressNote
        {
            get { return _addressnote; }
            set { _addressnote = value; RaisePropertyChanged("AddressNote"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public bool? DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public int ReEntry
        {
            get { return _reentry; }
            set { _reentry = value; RaisePropertyChanged("ReEntry"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int DocCopies
        {
            get { return _doccopies; }
            set { _doccopies = value; RaisePropertyChanged("DocCopies"); }
        }
        #endregion

        #region Other
        public bool CarrierDeliveryPayment;
        public bool CarrierLargeVolumes;
        public bool CarrierSignDispatchNotes;
        public bool Urgent;
        public string ServiceTypeName = "";
        public string ServiceCode = "";
        public string ShipTypeName = "";
        public string Docs = "";
        public string PackCode
        {
            get
            {
                string retval = "";
                if (ShipTypeID != 0 & PackID != 0)
                    retval = Edl256.Helper.StrZero(ShipTypeID, 1) +
                        Edl256.Helper.StrZero(PackID, 9);
                return retval;
            }
        }
        public string ServicePriority
        {
            get
            {
                string retval = Urgent ? "URGENTE" : "NORMAL";
                return retval;
            }
        }
        public string ShipPriority
        {
            get
            {
                string retval = "";
                switch (Priority)
                {
                    case 1:
                        retval = "URGENTE";
                        break;
                    case 2:
                        retval = "IMPORTANTE";
                        break;
                    case 3:
                        retval = "ALTA";
                        break;
                    case 4:
                        retval = "MEDIA";
                        break;
                    default:
                        retval = "BAJA";
                        break;
                }
                return retval;
            }
        }
        public string ColdTypeName
        {
            get
            {
                string retval = "";
                switch (ColdType)
                {
                    case 1:
                        retval = "NATURAL";
                        break;
                    case 2:
                        retval = "FRIO";
                        break;
                    case 3:
                        retval = "MIXTO";
                        break;
                }
                return retval;
            }
        }
        public string AgentType
        {
            get
            {
                string retval = "";
                switch (ShipTypeID)
                {
                    case 1:
                    case 4:
                        retval = "C";
                        break;
                    case 2:
                    case 3:
                        retval = "P";
                        break;
                    case 9:
                        retval = "T";
                        break;
                    default:
                        retval = " ";
                        break;
                }
                return retval;
            }
        }
        #endregion
    }
    #endregion

    #region dgPackDet
    public class dgPackDet : Edl256.dgRow
    {
        private int _packid;
        private int _shiptypeid;
        private int _sendid;
        private string _doctyp;
        private int _docid;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        private string _msgerr;

        #region Properties
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value; RaisePropertyChanged("PackID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set
            {
                _shiptypeid = value; RaisePropertyChanged("ShipTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int SendID
        {
            get { return _sendid; }
            set
            {
                _sendid = value;
                RaisePropertyChanged("SendID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DocTyp
        {
            get { return _doctyp; }
            set
            {
                _doctyp = value; RaisePropertyChanged("DocTyp");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int DocID
        {
            get { return _docid; }
            set
            {
                _docid = value; RaisePropertyChanged("DocID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DocLet
        {
            get { return _doclet; }
            set
            {
                _doclet = value; RaisePropertyChanged("DocLet");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value; RaisePropertyChanged("DocPto");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value; RaisePropertyChanged("DocNum");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string MsgErr
        {
            get { return _msgerr; }
            set { _msgerr = value; RaisePropertyChanged("MsgErr"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "DocID":
                    if (ShipTypeID != 1 & DocID == 0)
                        ErrorMsg = "DEBE INGRESAR EL NUMERO";
                    break;
                case "DocNum":
                    if (ShipTypeID == 1 & DocNum == 0)
                        ErrorMsg = "DEBE INGRESAR EL NUMERO DE REMITO";
                    else
                    {
                        if ((ShipTypeID == 2 || ShipTypeID == 3 || ShipTypeID == 4) & DocID == 0 & DocNum == 0)
                            ErrorMsg = "DEBE INGRESAR EL NUMERO DE REMITO";
                    }
                    break;
                case "MsgErr":
                    if (!String.IsNullOrEmpty(MsgErr))
                        ErrorMsg = MsgErr;
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return SendID.ToString() + "*" + DocTyp + "*" + DocID.ToString() + "*" + DocLet + "*" + DocPto.ToString() + "*" + DocNum.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgPackEnv
    public class dgPackEnv : Edl256.dgRow
    {
        #region Fields
        private int _packid;
        private string _packcode;
        #endregion

        #region Properties
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value; RaisePropertyChanged("PackID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string PackCode
        {
            get { return _packcode; }
            set
            {
                _packcode = value; RaisePropertyChanged("PackCode");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int ShipTypeID;
        public int EntityID;
        public string EntityName;
        public int AgentID;
        public string AgentName;
        public string StdID;
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackID.ToString();
            }
        }
        #endregion

        public Edl256.FullObservableCollection<dgPackDet> Detail = new Edl256.FullObservableCollection<dgPackDet>();
    }
    #endregion

    #region cmDocPackage
    public class cmDocPackage : cmPackage
    {
        #region Properties
        private int _customerid;
        private string _customername;
        private int _supplierid;
        private string _suppliername;
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        #endregion

        #region Agente
        public string AgentCityName { get; set; }
        public string AgentProvCode { get; set; }
        public string AgentAddress { get; set; }
        public string AgentPostalCode { get; set; }
        public string AgentGln { get; set; }
        public string AgentCuit { get; set; }
        public string AgentTypeName { get; set; }
        public bool? AgentExcepVentas { get; set; }
        public bool? AgentExcepCompras { get; set; }
        #endregion

        public override void Init()
        {
            DocTyp = "ED";
        }

        #region Detail
        public Edl256.FullObservableCollection<dgPackDet> Detail = new Edl256.FullObservableCollection<dgPackDet>();
        public Edl256.FullObservableCollection<dgPackEnv> Envios = new Edl256.FullObservableCollection<dgPackEnv>();
        public cmDocPackage()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {

        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Envios != null) Envios.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgPackDet":
                    Detail.RemoveAt(currIndex);
                    break;
                case "dgPackEnv":
                    dgPackEnv obj = Envios[currIndex];
                    List<dgPackDet> objDet = new List<dgPackDet>();
                    objDet.AddRange(Detail);
                    foreach (dgPackDet item in objDet.Where(x => x.PackID == obj.PackID))
                    {
                        Detail.Remove(item);
                    }
                    Envios.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region SetDocs
        public void SetDocs()
        {
            Docs = "";
            foreach (dgPackDet item in Detail)
            {
                if (!String.IsNullOrEmpty(Docs))
                    Docs += ",";
                Docs += item.DocLet + "-" +
                    Edl256.Helper.StrZero(item.DocPto, 2) + "-" +
                    Edl256.Helper.StrZero(item.DocNum, 8);
            }
        }
        #endregion
    }
    #endregion

    #region dgPackage
    public class dgPackage : Edl256.dgRowCrud
    {
        private int _shiptypeid;
        private int _packid;
        private int _boxes;
        private int _coldtype;
        private string _carriername;
        private string _entityname;
        private string _agentname;
        private string _cityname;
        private string _provcode;
        private int _priority;
        private bool _deliverypayment;
        private int _routeord;
        private int _reentry;
        private int _boxdes;
        private int _shipid;

        #region Properties
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set
            {
                _shiptypeid = value;
                RaisePropertyChanged("ShipTypeID");
            }
        }
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value;
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("UniqueID");
                RaisePropertyChanged("Flag");
            }
        }
        public string PackCode
        {
            get
            {
                string retval = "";
                if (ShipTypeID != 0 & PackID != 0)
                    retval = Edl256.Helper.StrZero(ShipTypeID, 1) +
                        Edl256.Helper.StrZero(PackID, 9);
                return retval;
            }
        }
        public int Boxes
        {
            get { return _boxes; }
            set
            {
                _boxes = value;
                RaisePropertyChanged("Boxes");
                RaisePropertyChanged("BoxFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set
            {
                _coldtype = value;
                RaisePropertyChanged("ColdType");
                RaisePropertyChanged("Flag1");
            }
        }
        public string Flag1
        {
            get
            {
                string retval = "";
                switch (ColdType)
                {
                    case 1:
                        retval = "lightgray";
                        break;
                    case 2:
                        retval = "blue";
                        break;
                    case 3:
                        retval = "lightblue";
                        break;
                }
                return retval;
            }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public int RouteOrd
        {
            get { return _routeord; }
            set { _routeord = value; RaisePropertyChanged("RouteOrd"); }
        }
        public int ReEntry
        {
            get { return _reentry; }
            set
            {
                _reentry = value;
                RaisePropertyChanged("ReEntry");
                RaisePropertyChanged("Flag2");
            }
        }
        public string Flag2
        {
            get
            {
                string retval = "";
                if (ReEntry > 0)
                {
                    retval = "orange";
                }
                return retval;
            }
        }
        public int BoxDes
        {
            get { return _boxdes; }
            set
            {
                _boxdes = value;
                RaisePropertyChanged("BoxDes");
                RaisePropertyChanged("BoxFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int BoxFal
        {
            get
            {
                int retval = Boxes - BoxDes;
                return retval;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (PackID > 0 & Boxes > BoxDes)
                {
                    if (BoxDes > 0) retval = "yellow"; else retval = "red";
                }
                return retval;
            }
        }
        public int ShipID
        {
            get { return _shipid; }
            set
            {
                _shipid = value;
                RaisePropertyChanged("ShipID");
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgPackCod
    public class dgPackCod : Edl256.dgRowCrud
    {
        private string _packcode = "";
        private string _agentname;
        private int _shipid;

        #region Properties
        public string PackCode
        {
            get { return _packcode; }
            set
            {
                _packcode = value;
                RaisePropertyChanged("PackCode");
                RaisePropertyChanged("ShipTypeID");
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("BoxNum");
                if (String.IsNullOrEmpty(_packcode))
                {
                    _agentname = "";
                    RaisePropertyChanged("AgentName");
                }
            }
        }
        public int ShipTypeID
        {
            get
            {
                int retval = 0;
                if (!String.IsNullOrEmpty(PackCode))
                    retval = Convert.ToInt32(PackCode.Substring(0, 1));
                return retval;
            }
        }
        public int PackID
        {
            get
            {
                int retval = 0;
                if (!String.IsNullOrEmpty(PackCode))
                    if (PackCode.Length == 13)
                        retval = Convert.ToInt32(PackCode.Substring(1, 9));
                return retval;
            }
        }
        public int BoxNum
        {
            get
            {
                int retval = 0;
                if (!String.IsNullOrEmpty(PackCode))
                    if (PackCode.Length == 13)
                        retval = Convert.ToInt32(PackCode.Substring(10, 3));
                return retval;
            }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        public int ShipID
        {
            get { return _shipid; }
            set
            {
                _shipid = value;
                RaisePropertyChanged("ShipID");
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "PackCode":
                    if (String.IsNullOrEmpty(PackCode))
                        ErrorMsg = "DEBE INGRESAR LA ETIQUETA DE DESPACHO DE LA CAJA";
                    else
                    {
                        if (PackCode.Length != 13)
                            ErrorMsg = "LA LONGITUD LEIDA DEL CODIGO DE BARRAS ES INCORRECTO";
                    }
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return String.IsNullOrEmpty(PackCode) ? "" : PackCode.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgPackRen
    public class dgPackRen : Edl256.dgDocDetail
    {
        private string _packcode = "";
        private string _agentname;
        private int _packid;
        private string _note = "";

        #region Properties
        public string PackCode
        {
            get { return _packcode; }
            set
            {
                _packcode = value;
                RaisePropertyChanged("PackCode");
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("UniqueID");
                if (String.IsNullOrEmpty(_packcode))
                {
                    _agentname = "";
                    RaisePropertyChanged("AgentName");
                }
            }
        }

        // incluyo set solo para que la incluya en xml
        // puesto q solo incluye propiedades q sean de lectura/escritura
        // necesito packid en el store procedure
        public int PackID
        {
            get
            {
                int retval = 0;
                if (!String.IsNullOrEmpty(PackCode))
                    if (PackCode.Length == 13)
                        retval = Convert.ToInt32(PackCode.Substring(1, 9));
                return retval;
            }
            set
            {
                int retval = 0;
                if (!String.IsNullOrEmpty(PackCode))
                    if (PackCode.Length == 13)
                        retval = Convert.ToInt32(PackCode.Substring(1, 9));
                _packid = retval;
            }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "PackCode":
                    if (String.IsNullOrEmpty(PackCode))
                        ErrorMsg = "DEBE INGRESAR LA ETIQUETA DE DESPACHO DE LA CAJA";
                    else
                    {
                        if (PackCode.Length != 13)
                            ErrorMsg = "LA LONGITUD LEIDA DEL CODIGO DE BARRAS ES INCORRECTO";
                    }
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackCode.ToString() + "*" + Item.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgPackBox
    public class dgPackBox : Edl256.dgRowCrud
    {
        private int _boxnum;
        private int _boxid;
        private int _weight;

        #region Properties
        public int BoxNum
        {
            get { return _boxnum; }
            set
            {
                _boxnum = value;
                RaisePropertyChanged("BoxNum");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int BoxID
        {
            get { return _boxid; }
            set { _boxid = value; RaisePropertyChanged("BoxID"); }
        }
        public int Weight
        {
            get { return _weight; }
            set { _weight = value; RaisePropertyChanged("Weight"); }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return BoxNum.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region rpPackage
    public class rpPackage : cmPackage
    {
        public int ShipID;
        public DateTime ShipDate;
        public string ProvinceName;
        public int RouteOrd;
        public int DocsCount;
        public int DPersonID;
        public string DPersonName;

        #region Properties
        private int _boxdes;
        public int BoxDes
        {
            get { return _boxdes; }
            set
            {
                _boxdes = value;
                RaisePropertyChanged("BoxDes");
                RaisePropertyChanged("BoxFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int BoxFal
        {
            get
            {
                int retval = Boxes - BoxDes;
                return retval;
            }
        }
        #endregion

    }
    #endregion

    #region rgPackage
    public class enPackageDetail
    {
        public int SendID;
    }

    public class rgPackage : cmPackage
    {
        public List<enPackageDetail> Detail = new List<enPackageDetail>();
    }
    #endregion
}
