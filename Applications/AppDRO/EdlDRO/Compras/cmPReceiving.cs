using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enReceiving
    public class enReceiving : Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public string LaboratoryName { get; set; }
    }
    #endregion

    #region cmReceiving
    public class cmReceiving : EdlDRO.cmDroDocs
    {
        public string Doc = "IC";
        private int _eventtypeid;
        private int _invtypeid;
        private int _factypeid;
        private int _facitemid;
        private string _factipoid;
        private DateTime _docdate;
        private int _supplierid;
        private string _suppliername;
        private string _provcode;
        private string _cityname;
        private int _laboratoryid;
        private string _laboratoryname;
        private int _supppayid;
        private int _carrierid;
        private int _priority;
        private int _logagentid;
        private string _remlet;
        private int _rempto;
        private int _remnum;
        private string _invlet;
        private int _invpto;
        private int _invnum;
        private int _ordid;

        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public int FacItemID
        {
            get { return _facitemid; }
            set
            {
                _facitemid = value;
                RaisePropertyChanged("FacItemID");
                if (String.IsNullOrEmpty(_factipoid))
                {
                    _factipoid = Edl256.Helper.StrZero(_factypeid, 3) + Edl256.Helper.StrZero(_facitemid, 3);
                    RaisePropertyChanged("FacTipoID");
                }
            }
        }

        [Edl256.Help(HelpText = "NoQuery")]
        public string FacTipoID
        {
            get { return _factipoid; }
            set
            {
                _factipoid = value;
                RaisePropertyChanged("FacTipoID");
                if (!String.IsNullOrEmpty(_factipoid) && _factipoid.Length == 6)
                {
                    _factypeid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(0, 3));
                    _facitemid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(3, 3));
                    RaisePropertyChanged("FacTypeID");
                    RaisePropertyChanged("FacItemID");
                }
            }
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
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }

        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int LogAgentID
        {
            get { return _logagentid; }
            set { _logagentid = value; RaisePropertyChanged("LogAgentID"); }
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
        public int OrdID
        {
            get { return _ordid; }
            set { _ordid = value; RaisePropertyChanged("OrdID"); }
        }
    }
    #endregion

    #region dgReceivingDetail
    public class dgReceivingDetail : EdlDRO.dgProdStoDetail
    {
        private int _qtyrem;
        private int _qtying;
        private int _qtydev;
        private int _qtyser;
        private bool _retained;
        private bool _controlled;
        private string _conuser;
        private DateTime _condate;

        #region Properties
        public bool Retained
        {
            get { return _retained; }
            set { _retained = value; RaisePropertyChanged("Retained"); }
        }
        public bool Controlled
        {
            get { return _controlled; }
            set { _controlled = value; RaisePropertyChanged("Controlled"); }
        }
        public string ConUser
        {
            get { return _conuser; }
            set { _conuser = value; RaisePropertyChanged("ConUser"); }
        }
        public DateTime ConDate
        {
            get { return _condate; }
            set { _condate = value; RaisePropertyChanged("ConDate"); }
        }
        public int QtyRem
        {
            get { return _qtyrem; }
            set
            {
                _qtyrem = value;
                RaisePropertyChanged("QtyRem");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDev
        {
            get { return _qtydev; }
            set
            {
                _qtydev = value;
                RaisePropertyChanged("QtyDev");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtySer
        {
            get { return _qtyser; }
            set
            {
                _qtyser = value;
                RaisePropertyChanged("QtySer");
                RaisePropertyChanged("Flag");
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0)
                {
                    retval = _qtyrem != _qtying ? "E" :
                        _qtydev > 0 ? "Q" :
                        _qtying > _qtyser ? "V" :
                        _retained ? "D" :
                        _controlled ? " " : "P";
                }
                return retval;
            }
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
                case "Batch":
                    if (String.IsNullOrWhiteSpace(Batch))
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "ExpDate":
                    if (String.IsNullOrWhiteSpace(ExpDate))
                        ErrorMsg = "DEBE ESPECIFICAR EL VENCIMIENTO (AA/MM)";
                    else
                    {
                        if (ExpDate.Length != 4)
                            ErrorMsg = "VENCIMIENTO INVALIDO";
                        else
                        {
                            try
                            {
                                DateTime expdate = DateTime.ParseExact("20" + ExpDate + "01", "yyyyMMdd", null);
                            }
                            catch
                            {
                                ErrorMsg = "VENCIMIENTO INVALIDO";
                            }

                        }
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
                return ProductID.ToString() + "*" + Batch;
            }
        }
        #endregion
    }
    #endregion

    #region dgReceivingOrders
    public class dgReceivingOrders : Edl256.dgDocDetail
    {
        private int _ordid;
        private DateTime _docdate;
        private int _priority;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _qtyord;
        private int _qtying;

        #region Validation Unique
        public int OrdID
        {
            get { return _ordid; }
            set
            {
                _ordid = value;
                RaisePropertyChanged("OrdID");
            }
        }
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value;
                RaisePropertyChanged("ProductID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return OrdID.ToString() + "*" + ProductID.ToString();
            }
        }
        #endregion
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string ProdDesc
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_productname) & !String.IsNullOrEmpty(_detail))
                    RetVal = _productname.Trim() + " " + _detail;
                return RetVal;
            }
        }
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyord - _qtying;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & _productid != 0)
                {
                    retval = _qtyord > _qtying ? "V" : " ";
                }
                return retval;
            }
        }
    }
    #endregion

    #region cmDocReceiving
    public class cmDocReceiving : cmReceiving
    {
        public cmDocReceiving()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
            Orders.CollectionChanged += Orders_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgReceivingDetail> Detail = new Edl256.FullObservableCollection<dgReceivingDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyRem");
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyDev");
            RaisePropertyChanged("SumQtySer");
            if (DocID != 0)
            {
                for (int i = 0; i < Detail.Count; i++)
                {
                    Detail[i].Item = i + 1;
                }
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail })
                        .Select(y => new dgReceivingDetail
                        {
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            QtyRem = y.Sum(z => z.QtyRem),
                            QtyIng = y.Sum(z => z.QtyIng),
                            QtyDev = y.Sum(z => z.QtyDev),
                            QtySer = y.Sum(z => z.QtySer)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQtyRem
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyRem).Sum(); }
        }
        public int SumQtyIng
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SumQtyDev
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDev).Sum(); }
        }
        public int SumQtySer
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtySer).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgReceivingDetail> Pgroup = new Edl256.FullObservableCollection<dgReceivingDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SurQtyRem");
            RaisePropertyChanged("SurQtyIng");
            RaisePropertyChanged("SurQtyDev");
            RaisePropertyChanged("SurQtySer");
        }
        public int SurQtyRem
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyRem).Sum(); }
        }
        public int SurQtyIng
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SurQtyDev
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyDev).Sum(); }
        }
        public int SurQtySer
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtySer).Sum(); }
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
            get { return Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public string FlagSNT
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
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

        #region Orders
        public Edl256.FullObservableCollection<dgReceivingOrders> Orders = new Edl256.FullObservableCollection<dgReceivingOrders>();
        private void Orders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtyOrd");
            RaisePropertyChanged("SubQtyIng");
            RaisePropertyChanged("SubQtyFal");
        }
        public int SubQtyOrd
        {
            get { return Orders.Where(x => x.ProductID != 0).Select(x => x.QtyOrd).Sum(); }
        }
        public int SubQtyIng
        {
            get { return Orders.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SubQtyFal
        {
            get { return Orders.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Pgroup != null) Pgroup.Clear();
            if (Series != null) Series.Clear();
            if (Orders != null) Orders.Clear();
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
            dgRow.Clear();
            dgRow.AddRange(Orders.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Orders.RemoveAt(j);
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
