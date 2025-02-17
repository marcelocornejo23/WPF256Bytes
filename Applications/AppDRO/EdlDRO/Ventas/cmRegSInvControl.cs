using EdlDRO.Compras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmSInvControl
    public class cmSInvControl : Edl256.cmBaseINPC
    {
        private int _invtypeid;
        private int _customerid;
        private int _productid;
        private DateTime _dateini;
        private DateTime _dateend;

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
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }
    }
    #endregion

    #region dgRegSInvControl
    public class dgRegSInvControl : Edl256.dgRow
    {
        #region Fields
        private int _docid;
        private DateTime _docdate;
        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        private int _customerid;
        private string _customername;
        private int _plistid;
        private int _prodcliid;
        private string _prodcliname;
        private int _unitscli;
        private decimal _invdisc1;
        private decimal _invdisc2;
        private decimal _invprice;
        private int _productid;
        private string _productname;
        private string _detail;
        private decimal _uprice;
        private int _units;
        private decimal _lisdisc1;
        private decimal _lisdisc2;
        #endregion

        #region Properties
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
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
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value; RaisePropertyChanged("DocNum");
                RaisePropertyChanged("DocFull");
            }
        }
        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 5) + Edl256.Helper.StrZero(_docnum, 8);
                }
                return RetVal;
            }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public int ProdCliID
        {
            get { return _prodcliid; }
            set { _prodcliid = value; RaisePropertyChanged("ProdCliID"); }
        }
        public string ProdCliName
        {
            get { return _prodcliname; }
            set { _prodcliname = value; RaisePropertyChanged("ProdCliName"); }
        }
        public int UnitsCli
        {
            get { return _unitscli; }
            set { _unitscli = value; RaisePropertyChanged("UnitsCli"); }
        }
        public decimal InvDisc1
        {
            get { return _invdisc1; }
            set
            {
                _invdisc1 = value; RaisePropertyChanged("InvDisc1");
                RaisePropertyChanged("FlagDisc1");
                RaisePropertyChanged("FlagLista");
            }
        }
        public decimal InvDisc2
        {
            get { return _invdisc2; }
            set { _invdisc2 = value; RaisePropertyChanged("InvDisc2"); }
        }
        public decimal InvPrice
        {
            get { return _invprice; }
            set
            {
                _invprice = value; RaisePropertyChanged("InvPrice");
                RaisePropertyChanged("FlagPrice");
            }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("Description");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("Description");
            }
        }
        public string Description
        {
            get
            {
                string retval = "";
                if (!string.IsNullOrEmpty(_productname) & !string.IsNullOrEmpty(_detail))
                    retval = _productname.Trim() + " " + _detail.Trim();
                return retval;
            }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public decimal LisDisc1
        {
            get { return _lisdisc1; }
            set
            {
                _lisdisc1 = value; RaisePropertyChanged("LisDisc1");
                RaisePropertyChanged("FlagDisc1");
            }
        }
        public decimal LisDisc2
        {
            get { return _lisdisc2; }
            set { _lisdisc2 = value; RaisePropertyChanged("LisDisc2"); }
        }
        public decimal UPrice
        {
            get { return _uprice; }
            set
            {
                _uprice = value; RaisePropertyChanged("UPrice");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("FlagPrice");
            }
        }

        public decimal Price
        {
            get
            {
                return Math.Round(_uprice / (_units/_unitscli), 2);
            }
        }

        public bool FlagDisc1
        {
            get
            {
                return _lisdisc1>0 & Math.Round(_invdisc1, 0) != Math.Round(_lisdisc1, 0) ? true : false;
            }
        }
        public bool FlagLista
        {
            get
            {
                return _lisdisc1 == 0 ? true : false;
            }
        }
        public bool FlagPrecio
        {
            get
            {
                return Math.Round(_invprice, 2) != Math.Round(_uprice / (_units / _unitscli), 2) ? true : false;
            }
        }
        #endregion

        #region Flag
        private bool _updreplcost;
        private bool _updreplcosn;
        private bool _updbasecost;
        private int _costctrldays;
        private DateTime _costctrldate;
        private decimal _basecost;

        public bool UpdReplCost
        {
            get { return _updreplcost; }
            set
            {
                _updreplcost = value; RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public bool UpdReplCosN
        {
            get { return _updreplcosn; }
            set
            {
                _updreplcosn = value; RaisePropertyChanged("UpdReplCosN");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public bool UpdBaseCost
        {
            get { return _updbasecost; }
            set
            {
                _updbasecost = value; RaisePropertyChanged("UpdBaseCost");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public decimal BaseCost
        {
            get { return _basecost; }
            set
            {
                _basecost = value; RaisePropertyChanged("BaseCost");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public int CostCtrlDays
        {
            get { return _costctrldays; }
            set
            {
                _costctrldays = value; RaisePropertyChanged("CostCtrlDays");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public DateTime CostCtrlDate
        {
            get { return _costctrldate; }
            set
            {
                _costctrldate = value; RaisePropertyChanged("CostCtrlDate");
                RaisePropertyChanged("FlagColor1");
            }
        }

        public string FlagColor1
        {
            get
            {
                string retval = "white";
                if (ProductID != 0)
                {
                    DateTime Hoy = DateTime.Today;
                    if (UpdReplCosN)
                    {
                        retval = "brown";
                    }
                    else
                    {
                        if (UpdReplCost)
                        {
                            if (BaseCost <= 0) retval = "red";
                            else
                            {
                                if (CostCtrlDate.AddDays(CostCtrlDays) >= Hoy)
                                {
                                    if (UpdBaseCost)
                                        retval = "greenyellow";
                                    else
                                        retval = "violeta";
                                }
                                else
                                {
                                    if (CostCtrlDate.AddDays(CostCtrlDays + CostCtrlDays) <= Hoy)
                                        retval = "red";
                                    else
                                        retval = "yellow";
                                }
                            }
                        }
                    }
                }
                return retval;
            }
        }
        #endregion
    }
    #endregion
    public class cmRegSInvControl: cmSInvControl
    {
        public Edl256.FullObservableCollection<dgRegSInvControl> Products = new Edl256.FullObservableCollection<dgRegSInvControl>();
        public cmRegSInvControl()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyReg");
        }
        public int SumQtyReg
        {
            get
            {
                return Products.Count();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion
    }
}
