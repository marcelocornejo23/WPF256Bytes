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
    public class cmReceiving : EdlDRO.Compras.cmDocPur
    {
        public override void Init()
        {
            DocTyp = "IC";
        }

        #region Fields
        private int _eventtypeid;
        private DateTime _docdate;
        private int _supppayid;
        private int _priority;
        private string _remlet;
        private int _rempto;
        private int _remnum;
        private string _invlet;
        private int _invpto;
        private int _invnum;
        private int _ordid;
        #endregion

        #region Properties
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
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

        #region Transporte
        private int _ingid;

        [Edl256.Help(HelpText = "NotQuery")]
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
        private bool _ingstd;

        [Edl256.Help(HelpText = "NotQuery")]
        public bool IngStd
        {
            get { return _ingstd; }
            set { _ingstd = value; RaisePropertyChanged("IngStd"); }
        }
        private int _carrierid;
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        private string _carriername;
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        private int _boxes;
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }
        #endregion
    }
    #endregion

    #region enDocReg
    public class enDocReg
    {
        public int DocID { get; set; }
        public int SupplierID { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public int InvPto { get; set; }
        public int InvNum { get; set; }
        public string CreUser { get; set; }
        public DateTime CreDate { get; set; }
    }
    #endregion

    #region dgReceivingDetail
    public class dgReceivingDetail : EdlDRO.dgProdStoDetail
    {
        private int _qtyrem;
        private int _qtying;
        private int _qtyret;
        private int _sntpen;
        private int _sntapp;
        private int _snterr;
        private bool _controlled;
        private string _conuser;
        private DateTime _condate;
        private bool _incidence;

        #region Properties
        public bool Incidence
        {
            get { return _incidence; }
            set { _incidence = value; RaisePropertyChanged("Incidence"); }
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
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyRet
        {
            get { return _qtyret; }
            set
            {
                _qtyret = value;
                RaisePropertyChanged("QtyRet");
                RaisePropertyChanged("Flag");
            }
        }
        public int SntPen
        {
            get { return _sntpen; }
            set
            {
                _sntpen = value;
                RaisePropertyChanged("SntPen");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int SntApp
        {
            get { return _sntapp; }
            set
            {
                _sntapp = value;
                RaisePropertyChanged("SntApp");
                RaisePropertyChanged("Flag");
            }
        }
        public int SntErr
        {
            get { return _snterr; }
            set
            {
                _snterr = value;
                RaisePropertyChanged("SntErr");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }

        public int QtyDis
        {
            get { return QtyIng - SntPen - SntErr; }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyRem > QtyIng)
                {
                    if (QtyIng > 0) retval = "yellow"; else retval = "red";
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
                    if (ProductID == 0 & (QtyRem > 0 || QtyIng > 0))
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "Batch":
                    if (String.IsNullOrWhiteSpace(Batch) & QtyRem > 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "ExpDate":
                    if (!String.IsNullOrEmpty(Batch))
                    {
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
                    }
                    break;
                case "QtyRem":
                    if (QtyRem < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtyRem > 0)
                        {
                            if (ProductID == 0 || String.IsNullOrWhiteSpace(Batch))
                            {
                                ErrorMsg = "DEBE ESPECIFICAR PRODUCTO Y LOTE";
                            }
                        }
                    }
                    break;
            }
            return ErrorMsg;
        }

        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if (ProductID == 0 & String.IsNullOrEmpty(Batch))
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") +
                    "DEBE INGRESAR PRODUCTO Y LOTE");
            }
            return error;
        }
        #endregion

        #region Validation Unique

        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "*" + (String.IsNullOrEmpty(Batch) ? "" : Batch);
            }
        }
        #endregion

        #region IsNotRowReset
        public override bool IsNotRowReset
        {
            get
            {
                IsLocked = QtyRem > 0 & QtyRem == QtyIng ? true : false;
                MsgLocked = IsLocked ? "EL PRODUCTO YA FUE COMPLETADO, SE REGISTRARON LAS UNIDADES INGRESADAS" : "";
                RaisePropertyChanged("MsgNotRowReset");
                return QtyIng > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                return QtyIng + QtyRet > 0 ? "EL PRODUCTO TIENE UNIDADES REGISTRADAS" : "";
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
                if (!String.IsNullOrEmpty(_productname))
                    RetVal = _productname.Trim() + (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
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
        public Compras.cmIncome Income = new cmIncome();
        public cmDocReceiving()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
            Orders.CollectionChanged += Orders_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgReceivingDetail> Detail = new Edl256.FullObservableCollection<dgReceivingDetail>();
        public Edl256.FullObservableCollection<dgIncomeControl> IncomesControl = new Edl256.FullObservableCollection<dgIncomeControl>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyRem");
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyRet");
            RaisePropertyChanged("SumSntApp");
            RaisePropertyChanged("SumSntPen");
            RaisePropertyChanged("SumSntErr");
            RaisePropertyChanged("SumQtyDis");
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail })
                        .Select(y => new dgReceivingDetail
                        {
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            QtyRem = y.Sum(z => z.QtyRem),
                            QtyIng = y.Sum(z => z.QtyIng),
                            QtyRet = y.Sum(z => z.QtyRet),
                            SntApp = y.Sum(z => z.SntApp),
                            SntPen = y.Sum(z => z.SntPen),
                            SntErr = y.Sum(z => z.SntErr)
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
        public int SumQtyRet
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyRet).Sum(); }
        }
        public int SumSntApp
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.SntApp).Sum(); }
        }
        public int SumSntPen
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.SntPen).Sum(); }
        }
        public int SumSntErr
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.SntErr).Sum(); }
        }
        public int SumQtyDis
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDis).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgReceivingDetail> Pgroup = new Edl256.FullObservableCollection<dgReceivingDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQtyRem");
            RaisePropertyChanged("SupQtyIng");
            RaisePropertyChanged("SupQtyRet");
            RaisePropertyChanged("SupSntApp");
            RaisePropertyChanged("SupSntPen");
            RaisePropertyChanged("SupSntErr");
            RaisePropertyChanged("SupQtyDis");
        }
        public int SupQtyRem
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyRem).Sum(); }
        }
        public int SupQtyIng
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SupQtyRet
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyRet).Sum(); }
        }
        public int SupSntApp
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.SntApp).Sum(); }
        }
        public int SupSntPen
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.SntPen).Sum(); }
        }
        public int SupSntErr
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.SntErr).Sum(); }
        }
        public int SupQtyDis
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyDis).Sum(); }
        }
        #endregion

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
            RaisePropertyChanged("FlagAct");
            RaisePropertyChanged("FlagSnt");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }

        public string FlagAct
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
                int totact = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.Active).Select(x => x.Quantity).Sum();
                if (totser > 0)
                {
                    if (totact == 0)
                        retval = "lightgray";
                    else
                    {
                        if (totact < totser)
                            retval = "yellow";
                    }
                }
                return retval;
            }
        }
        public string FlagSnt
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
            if (IncomesControl != null) IncomesControl.Clear();
            Income = new Compras.cmIncome();
        }
        #endregion

        #region DuplicateList
        public override void DuplicateList()
        {
            if (Pgroup != null) Pgroup.Clear();
            if (Series != null) Series.Clear();
            if (Orders != null) Orders.Clear();
            Detail.ToList().ForEach(x =>
            {
                x.QtyIng = 0;
                x.QtyRet = 0;
                x.SntApp = 0;
                x.SntPen = 0;
                x.SntErr = 0;
                x.Controlled = false;
                x.ConUser = "";
                x.ConDate = new DateTime(2001, 01, 01);
            });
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
            if (Edl256.Helper.ConvertToBool(InEdition) || (Detail.Count > 0 && Detail[0].Item == 0))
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

        #region ValidLocked
        public override string ValidLocked()
        {
            string RetVal = "";
            if (SumQtyIng + SumQtyRet > 0)
                RetVal += "Existen Unidades Ingresadas";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
