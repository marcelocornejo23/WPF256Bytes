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
        public string Doc = "DC";

        private int _eventtypeid;
        private int _warehid;
        private DateTime _docdate;
        private int _supplierid;
        private string _suppliername;
        private string _provcode;
        private string _cityname;
        private int _agentid;

        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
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

        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }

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
        private bool _signdispatchnotes;
        private bool _deliverypayment;
        private int _priority;
        private bool _notdispatch;
        private int _coldtype;
        private bool _largevolumes;
        private bool _fixcarrier;
        private int _carrierid;
        private int _packid;
        private int _shipid;
        private DateTime _shipdate;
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
        public bool SignDispatchNotes
        {
            get { return _signdispatchnotes; }
            set { _signdispatchnotes = value; RaisePropertyChanged("SignDispatchNote"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public bool NotDispatch
        {
            get { return _notdispatch; }
            set { _notdispatch = value; RaisePropertyChanged("NotDispatch"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public bool LargeVolumes
        {
            get { return _largevolumes; }
            set { _largevolumes = value; RaisePropertyChanged("LargeVolumes"); }
        }
        public bool FixCarrier
        {
            get { return _fixcarrier; }
            set { _fixcarrier = value; RaisePropertyChanged("FixCarrier"); }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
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
        #endregion
    }
    #endregion

    #region dgDevolutionDetail
    public class dgDevolutionDetail : EdlDRO.dgProdSerDetail
    {
        private int _quantity;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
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
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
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
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Lgroup.CollectionChanged += Lgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgDevolutionDetail> Detail = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
            if (DocID != 0)
            {
                for (int i = 0; i < Detail.Count; i++)
                {
                    Detail[i].Item = i + 1;
                }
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
                Lgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.ExpDate })
                        .Select(y => new dgDevolutionDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Batch = y.First().Batch,
                            ExpDate = y.First().ExpDate,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                for (int i = 0; i < Lgroup.Count; i++)
                {
                    Lgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgDevolutionDetail> Pgroup = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SurQuantity");
        }
        public int SurQuantity
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgDevolutionDetail> Lgroup = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        private void Lgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SulQuantity");
        }
        public int SulQuantity
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
            RaisePropertyChanged("FlagSNT");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        public string FlagSNT
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum();
                int totinf = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.SNTInf).Select(x => x.Quantity).Sum();
                int tottra = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.TransNum > 0).Select(x => x.Quantity).Sum();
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

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Pgroup != null) Pgroup.Clear();
            if (Lgroup != null) Lgroup.Clear();
            if (Series != null) Series.Clear();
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
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                for (int i = 0; i < Detail.Count; i++)
                {
                    Detail[i].Item = i + 1;
                }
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
