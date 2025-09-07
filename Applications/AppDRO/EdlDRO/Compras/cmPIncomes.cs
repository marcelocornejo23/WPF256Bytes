using EdlDRO.Estadisticas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enIncome
    public class enIncome : Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmIncome
    public class cmIncome : Edl256.cmDocs
    {
        public override void Init()
        {
            DocTyp = "IT";
        }

        #region Entidad
        private int _supplierid;
        private string _suppliername;
        private string _provcode;
        private string _cityname;

        [Edl256.Help(HelpText = "EntityKey")]
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        private string _cuit;
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        private string _ivaname;
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }

        private string _address;
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        private string _postalcode;
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }

        private string _provincename;
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        #endregion

        #region Agente
        private int _agentid;
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        private string _agentname;
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        private string _agentcuit;
        public string AgentCuit
        {
            get { return _agentcuit; }
            set { _agentcuit = value; RaisePropertyChanged("AgentCuit"); }
        }

        private string _agentgln;
        public string AgentGln
        {
            get { return _agentgln; }
            set { _agentgln = value; RaisePropertyChanged("AgentGln"); }
        }
        private string _agenttypename;
        public string AgentTypeName
        {
            get { return _agenttypename; }
            set { _agenttypename = value; RaisePropertyChanged("AgentTypeName"); }
        }
        private string _agentaddress;
        public string AgentAddress
        {
            get { return _agentaddress; }
            set { _agentaddress = value; RaisePropertyChanged("AgentAddress"); }
        }
        private string _agentaddressnote;
        public string AgentAddressNote
        {
            get { return _agentaddressnote; }
            set { _agentaddressnote = value; RaisePropertyChanged("AgentAddressNote"); }
        }
        private string _agentcityname;
        public string AgentCityName
        {
            get { return _agentcityname; }
            set { _agentcityname = value; RaisePropertyChanged("AgentCityName"); }
        }

        private string _agentprovcode;
        public string AgentProvCode
        {
            get { return _agentprovcode; }
            set { _agentprovcode = value; RaisePropertyChanged("AgentProvCode"); }
        }

        private string _agentpostalcode;
        public string AgentPostalCode
        {
            get { return _agentpostalcode; }
            set { _agentpostalcode = value; RaisePropertyChanged("AgentPostalCode"); }
        }
        #endregion

        #region Carrier
        private int _carrierid;
        private string _carriername;
        private int _boxes;
        private int _condvehid;
        private int _condembid;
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
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }
        public int CondVehID
        {
            get { return _condvehid; }
            set { _condvehid = value; RaisePropertyChanged("CondVehID"); }
        }
        public int CondEmbID
        {
            get { return _condembid; }
            set { _condembid = value; RaisePropertyChanged("CondEmbID"); }
        }
        #endregion

        #region Fecha
        private DateTime _docdate;
        private DateTime _fechadia;
        private int _fechahor;
        private int _fechamin;
        public DateTime FechaDia
        {
            get { return _fechadia; }
            set
            {
                _fechadia = value; RaisePropertyChanged("FechaDia");
                RaisePropertyChanged("DocDate");
            }
        }
        public int FechaHor
        {
            get { return _fechahor; }
            set
            {
                _fechahor = value; RaisePropertyChanged("FechaHor");
                RaisePropertyChanged("DocDate");
            }
        }
        public int FechaMin
        {
            get { return _fechamin; }
            set
            {
                _fechamin = value; RaisePropertyChanged("FechaMin");
                RaisePropertyChanged("DocDate");
            }
        }
        public DateTime DocDate
        {
            get
            {
                DateTime RetVal = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                if (FechaDia != null)
                {
                    RetVal = FechaDia.Date.AddHours(FechaHor).AddMinutes(FechaMin);
                }
                return RetVal;
            }
            set
            {
                DateTime RetVal = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                if (FechaDia != null)
                {
                    RetVal = FechaDia.Date.AddHours(FechaHor).AddMinutes(FechaMin);
                }
                _docdate =RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region dgIncomeDetail
    public class dgIncomeDetail : Edl256.dgDocDetail
    {
        #region Fields
        private int _ingid;
        private bool _ingstd;
        private DateTime _credate;
        private string _remlet;
        private int _rempto;
        private int _remnum;
        private string _invlet;
        private int _invpto;
        private int _invnum;
        #endregion

        #region Properties
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
        public bool IngStd
        {
            get { return _ingstd; }
            set { _ingstd = value; RaisePropertyChanged("IngStd"); }
        }
        public DateTime CreDate
        {
            get { return _credate; }
            set { _credate = value; RaisePropertyChanged("CreDate"); }
        }
        public string RemLet
        {
            get { return _remlet; }
            set { _remlet = value; RaisePropertyChanged("RemLet"); }
        }
        public int RemPto
        {
            get { return _rempto; }
            set { _rempto = value; RaisePropertyChanged("RemPto"); }
        }
        public int RemNum
        {
            get { return _remnum; }
            set { _remnum = value; RaisePropertyChanged("RemNum"); }
        }
        public string InvLet
        {
            get { return _invlet; }
            set { _invlet = value; RaisePropertyChanged("InvLet"); }
        }
        public int InvPto
        {
            get { return _invpto; }
            set { _invpto = value; RaisePropertyChanged("InvPto"); }
        }
        public int InvNum
        {
            get { return _invnum; }
            set { _invnum = value; RaisePropertyChanged("InvNum"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "IngID":
                    if (IngID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR UN INGRESO";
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
                return IngID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmDocIncome
    public class cmDocIncome : cmIncome
    {
        public cmDocIncome()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgIncomeDetail> Detail = new Edl256.FullObservableCollection<dgIncomeDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (DocID != 0)
            {
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
    #endregion

    #region rfPIncomes
    public class rfPIncomes : Edl256.cmReps
    {
        #region Fields
        private int _supplierid;
        private int _carrierid;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set
            {
                _supplierid = value;
                RaisePropertyChanged("SupplierID");
                IsParamsChanged = true;
            }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set
            {
                _carrierid = value;
                RaisePropertyChanged("CarrierID");
                IsParamsChanged = true;
            }
        }
        #endregion
     }
    #endregion

    #region rpIncomes
    public class rpIncomes : cmProduct
    {
        public int DocID { get; set; }
        public string DocTyp { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime FechaDia { get; set; }
        public int FechaHor { get; set; }
        public int FechaMin { get; set; }
        public string StdID { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public int AgentID { get; set; }
        public string AgentName { get; set; }
        public int CarrierID { get; set; }
        public string CarrierName { get; set; }
        public int Boxes { get; set; }
        public string CondVehName { get; set; }
        public string CondEmbName { get; set; }
        public int IngID { get; set; }
        public string RemLet { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public string InvLet { get; set; }
        public int InvPto { get; set; }
        public int InvNum { get; set; }

    }
    #endregion
}
