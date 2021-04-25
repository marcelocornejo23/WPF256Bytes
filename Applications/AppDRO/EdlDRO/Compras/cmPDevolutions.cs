using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enDevolution
    public class enDevolution : Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmDevolution
    public class cmDevolution : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "DC";
        }

        private int _workid;
        private int _disid;
        private int _eventtypeid;
        private string _eventtypename;
        private int _warehid;
        private DateTime _docdate;

        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        public int DisID
        {
            get { return _disid; }
            set { _disid = value; RaisePropertyChanged("DisID"); }
        }
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public string EventTypeName
        {
            get { return _eventtypename; }
            set { _eventtypename = value; RaisePropertyChanged("EventTypeName"); }
        }
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }

        #region Entidad
        private int _supplierid;
        private string _suppliername;
        private string _provcode;
        private string _cityname;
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

        #region DispatchNote
        private string _doclet;
        private int _docpto;
        private string _cai;
        private DateTime _caiexp;
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public string Cai
        {
            get { return _cai; }
            set { _cai = value; RaisePropertyChanged("Cai"); }
        }
        public DateTime CaiExp
        {
            get { return _caiexp; }
            set { _caiexp = value; RaisePropertyChanged("CaiExp"); }
        }
        #endregion

        #region DispatchCarrier
        private int _shiptypeid;
        private int _priority;
        private int _coldtype;
        private int _carrierid;
        private string _carriername;
        private int _packid;
        private int _shipid;
        private DateTime _shipdate;
        private bool? _signdispatchnotes;
        private bool? _deliverypayment;
        private bool? _notdispatch;
        private bool? _largevolumes;
        private bool? _fixcarrier;
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set
            {
                _shiptypeid = value;
                RaisePropertyChanged("ShipTypeID");
                RaisePropertyChanged("PackCode");
            }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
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
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value;
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("PackCode");
            }
        }
        public int ShipID
        {
            get { return _shipid; }
            set { _shipid = value; RaisePropertyChanged("ShipID"); }
        }
        public DateTime ShipDate
        {
            get { return _shipdate; }
            set { _shipdate = value; RaisePropertyChanged("ShipDate"); }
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
        public bool? SignDispatchNotes
        {
            get { return _signdispatchnotes; }
            set { _signdispatchnotes = value; RaisePropertyChanged("SignDispatchNote"); }
        }
        public bool? DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public bool? NotDispatch
        {
            get { return _notdispatch; }
            set { _notdispatch = value; RaisePropertyChanged("NotDispatch"); }
        }
        public bool? LargeVolumes
        {
            get { return _largevolumes; }
            set { _largevolumes = value; RaisePropertyChanged("LargeVolumes"); }
        }
        public bool? FixCarrier
        {
            get { return _fixcarrier; }
            set { _fixcarrier = value; RaisePropertyChanged("FixCarrier"); }
        }
        #endregion

        #region Observaciones
        private string _noteheader = "";
        public string NoteHeader
        {
            get { return _noteheader; }
            set { _noteheader = value; RaisePropertyChanged("NoteHeader"); }
        }
        private string _notefooter = "";
        public string NoteFooter
        {
            get { return _notefooter; }
            set { _notefooter = value; RaisePropertyChanged("NoteFooter"); }
        }

        private string _obsadicionales1 = "";
        public string ObsAdicionales1
        {
            get { return _obsadicionales1; }
            set { _obsadicionales1 = value; RaisePropertyChanged("ObsAdicionales1"); }
        }
        private string _obsadicionales2 = "";
        public string ObsAdicionales2
        {
            get { return _obsadicionales2; }
            set { _obsadicionales2 = value; RaisePropertyChanged("ObsAdicionales2"); }
        }
        private string _obsadicionales3 = "";
        public string ObsAdicionales3
        {
            get { return _obsadicionales3; }
            set { _obsadicionales3 = value; RaisePropertyChanged("ObsAdicionales3"); }
        }
        #endregion
    }
    #endregion

    #region dgDevolutionDetail
    public class dgDevolutionDetail : EdlDRO.dgProdSerDetail
    {
        public int EventTypeID;
        private int _quantity;
        private int _ordid;
        private int _costid;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public int OrdID
        {
            get { return _ordid; }
            set { _ordid = value; RaisePropertyChanged("OrdID"); }
        }
        public int CostID
        {
            get { return _costid; }
            set { _costid = value; RaisePropertyChanged("CostID"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProductID":
                    if (ProductID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "Quantity":
                    if ((Quantity > QtyDisp || Quantity < 1) & ProductID != 0)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL AL STOCK DISPONIBLE";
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
                return OrdID.ToString() + "*" + PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmDocDevolution
    public class cmDocDevolution : cmDevolution
    {
        public cmDocDevolution()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgDevolutionDetail> Detail = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgDevolutionDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.VtoDate })
                        .Select(y => new dgDevolutionDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Batch = y.First().Batch,
                            VtoDate = y.First().VtoDate,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                for (int i = 0; i < Lgroup.Count; i++)
                {
                    Lgroup[i].Item = i + 1;
                }
            }
            RaisePropertyChanged("SumQuantity");
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SulQuantity");
            RaisePropertyChanged("FlagSnt");
        }
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        public string FlagSnt
        {
            get
            {
                string retval = "";
                int totser = Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
                int totinf = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.SNTInf).Select(x => x.Quantity).Sum();
                int tottra = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.TransNum > 0).Select(x => x.Quantity).Sum();
                if (totser > 0)
                {
                    if (totinf == 0)
                        retval = "l";
                    else
                    {
                        if (tottra == 0)
                            retval = "r";
                        else
                            retval = totinf > tottra ? "y" : "g";
                    }
                }
                return retval;
            }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgDevolutionDetail> Pgroup = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        public int SupQuantity
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgDevolutionDetail> Lgroup = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        public int SulQuantity
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Pgroup != null) Pgroup.Clear();
            if (Lgroup != null) Lgroup.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Detail.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Detail.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            int i = 0;
            foreach (dgDevolutionDetail item in Detail.OrderBy(x => x.ProductName).ThenBy(x => x.Detail)
                .ThenBy(x => x.VtoDate).ThenBy(x => x.Batch).ThenBy(x => x.TraceCode))
            {
                i++;
                item.Item = i;
            }
        }
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Detail.Count; i++)
            {
                if (Detail[i].PackID != 0)
                {
                    retval = "PackID=" + Detail[i].PackID.ToString();
                    break;
                }
                if (Detail[i].SerialID != 0)
                {
                    retval = "SerialID=" + Detail[i].SerialID.ToString();
                    break;
                }
                if (Detail[i].ProductID != 0)
                {
                    retval = "ProductID=" + Detail[i].ProductID.ToString();
                    break;
                }

            }
            return retval;
        }
        #endregion
    }
    #endregion
}
