using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region rgReceiving
    public class rgReceiving: Edl256.cmRegs
    {
        #region Field
        private int _invtypeid;
        private bool _cold;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public bool Cold
        {
            get { return _cold; }
            set { _cold = value; RaisePropertyChanged("Cold"); }
        }
        #endregion
    }
    #endregion

    #region dgProductReceiving
    public class dgProductReceiving: Edl256.dgRow
    {
        #region Field
        private int _invtypeid;
        private string _invtypename;
        private int _stockid;
        private string _stockname;
        private int _docid;
        private DateTime _docdate;
        private int _priority;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _unitname;
        private int _batchid;
        private string _batch;
        private string _expdate;
        public int _ctypeid;
        public bool _sntinf;
        private bool _labelled;
        private bool _serialized;
        private int _htypeid;
        private int _qtyrem;
        private int _qtying;
        private int _qtyret;
        private int _qtydev;
        private int _sntapp;
        private int _sntpen;
        private int _snterr;
        private bool _controlled;
        private bool _retained;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public string InvTypeName
        {
            get { return _invtypename; }
            set { _invtypename = value; RaisePropertyChanged("InvTypeName"); }
        }
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public string StockName
        {
            get { return _stockname; }
            set { _stockname = value; RaisePropertyChanged("StockName"); }
        }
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
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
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
        public string UnitName
        {
            get { return _unitname; }
            set
            {
                _unitname = value;
                RaisePropertyChanged("UnitName");
            }
        }
        public string ProdDesc
        {
            get
            {
                return (!String.IsNullOrEmpty(_productname) ? _productname.Trim() : "") +
                    (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
            }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }

        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("SaleType");
            }
        }
        public string SaleType
        {
            get
            {
                string RetVal = "";
                switch (_htypeid)
                {
                    case 1:
                        RetVal = "E";
                        break;
                    case 2:
                        RetVal = "H";
                        break;
                    case 3:
                        RetVal = "I";
                        break;
                    case 4:
                        RetVal = "F";
                        break;
                    case 5:
                        RetVal = "X";
                        break;
                }
                return RetVal;
            }
        }
        public bool SNTInf
        {
            get { return _sntinf; }
            set
            {
                _sntinf = value;
                RaisePropertyChanged("SNTInf");
                RaisePropertyChanged("SNTLet");
            }
        }
        public string SNTLet
        {
            get
            {
                return _sntinf ? "T" : " ";
            }
        }
        public int CTypeID
        {
            get { return _ctypeid; }
            set
            {
                _ctypeid = value;
                RaisePropertyChanged("CTypeID");
                RaisePropertyChanged("PscLet");
                RaisePropertyChanged("EstLet");
            }
        }
        public string PscLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 2:
                        RetVal = "II";
                        break;
                    case 3:
                        RetVal = "III";
                        break;
                    case 4:
                        RetVal = "IV";
                        break;
                }
                return RetVal;
            }
        }
        public string EstLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 5:
                        RetVal = "I";
                        break;
                    case 6:
                        RetVal = "II";
                        break;
                    case 7:
                        RetVal = "III";
                        break;
                }
                return RetVal;
            }
        }
        public bool Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public bool Serialized
        {
            get { return _serialized; }
            set { _serialized = value; RaisePropertyChanged("Serialized"); }
        }
        public int QtyRem
        {
            get { return _qtyrem; }
            set { _qtyrem = value; RaisePropertyChanged("QtyRem"); }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set { _qtying = value; RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyDis");
            }
        }
        public int QtyRet
        {
            get { return _qtyret; }
            set { _qtyret = value; RaisePropertyChanged("QtyRet"); }
        }
        public int QtyDev
        {
            get { return _qtydev; }
            set { _qtydev = value; RaisePropertyChanged("QtyDev");
                RaisePropertyChanged("QtyDis");
            }
        }
        public int SntApp
        {
            get { return _sntapp; }
            set { _sntapp = value; RaisePropertyChanged("SntApp"); }
        }
        public int SntPen
        {
            get { return _sntpen; }
            set { _sntpen = value; RaisePropertyChanged("SntPen");
                RaisePropertyChanged("QtyDis");
            }
        }
        public int SntErr
        {
            get { return _snterr; }
            set { _snterr = value; RaisePropertyChanged("SntErr");
                RaisePropertyChanged("QtyDis");
            }
        }
        public int QtyDis
        {
            get { return QtyIng - QtyDev - SntPen - SntErr; }
        }
        public bool Controlled
        {
            get { return _controlled; }
            set { _controlled = value; RaisePropertyChanged("Controlled"); }
        }
        public bool Retained
        {
            get { return _retained; }
            set { _retained = value; RaisePropertyChanged("Retained"); }
        }
        #endregion

        #region Temperatura
        private int _ctempid;
        private string _ctempname;
        public int CTempID
        {
            get { return _ctempid; }
            set
            {
                _ctempid = value;
                RaisePropertyChanged("CTempID");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempName
        {
            get { return _ctempname; }
            set
            {
                _ctempname = value;
                RaisePropertyChanged("CTempName");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempLet
        {
            get
            {
                string RetVal = "";
                switch (_ctempid)
                {
                    case 1:
                        RetVal = "";
                        break;
                    case 2:
                        RetVal = "F";
                        break;
                    case 3:
                        RetVal = "C";
                        break;
                    default:
                        if (!String.IsNullOrEmpty(_ctempname))
                            RetVal = _ctempname.Substring(0, 1);
                        break;
                }
                return RetVal;
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DocID.ToString() + "*" + ProductID.ToString() + "*" + BatchID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmRegReceiving
    public class cmRegReceiving: rgReceiving
    {
        public Edl256.FullObservableCollection<dgProductReceiving> Products = new Edl256.FullObservableCollection<dgProductReceiving>();
        public cmRegReceiving()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtyRem");
            UpdSubQty();
        }

        public void UpdSubQty()
        {
            RaisePropertyChanged("SubQtyIng");
            RaisePropertyChanged("SubQtyRet");
            RaisePropertyChanged("SubQtyDev");
            RaisePropertyChanged("SubSntPen");
            RaisePropertyChanged("SubSntApp");
            RaisePropertyChanged("SubSntPen");
            RaisePropertyChanged("SubQtyDis");
        }
        public int SubQtyRem
        {
            get
            {
                return Products.Select(x => x.QtyRem).Sum();
            }
        }
        public int SubQtyIng
        {
            get
            {
                return Products.Select(x => x.QtyIng).Sum();
            }
        }
        public int SubQtyRet
        {
            get
            {
                return Products.Select(x => x.QtyRet).Sum();
            }
        }
        public int SubQtyDev
        {
            get
            {
                return Products.Select(x => x.QtyDev).Sum();
            }
        }
        public int SubSntApp
        {
            get
            {
                return Products.Select(x => x.SntApp).Sum();
            }
        }
        public int SubSntPen
        {
            get
            {
                return Products.Select(x => x.SntPen).Sum();
            }
        }
        public int SubSntErr
        {
            get
            {
                return Products.Select(x => x.SntErr).Sum();
            }
        }
        public int SubQtyDis
        {
            get
            {
                return Products.Select(x => x.QtyDis).Sum();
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
    #endregion
}
