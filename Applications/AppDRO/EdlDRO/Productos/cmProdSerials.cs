using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enProdSerial
    public class enProdSerial : Edl256.cmBaseINPC
    {
        private string _productname;
        private string _detail;
        private DateTime _vtodate;
        private string _tracecode;
        private string _labelcode;
        private string _batchname;
        private int _serielength;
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
        public string BatchName
        {
            get { return _batchname; }
            set
            {
                _batchname = value;
                RaisePropertyChanged("BatchName");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batchname))
                {
                    RetVal = _batchname.Length;
                }
                return RetVal;
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("LotDate");
            }
        }
        public string LotDate
        {
            get { return Edl256.Helper.ConvertToDD_MM_YY(VtoDate); }
        }
        public string TraceCode
        {
            get { return _tracecode; }
            set
            {
                _tracecode = value;
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public string TraceGS1
        {
            get
            {
                return Edl256.Helper.GS1Code(TraceCode);
            }
        }
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string LabelGS1
        {
            get
            {
                return Edl256.Helper.GS1Code(LabelCode, SerieLength, BatchLength);
            }
        }

        public int SerialID { get; set; }
        public int ProductID { get; set; }
        public int BatchID { get; set; }
        public bool Active { get; set; }
        public int StockID { get; set; }
        public string StockName { get; set; }
        public int WarehID { get; set; }
        public string WarehName { get; set; }
        public string Troquel { get; set; }
        public string BarCode { get; set; }
        public string Gtin { get; set; }
        public int UnitItem { get; set; }
        public int UnitPack { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }

        private int _htypeid;
        private int _ctypeid;
        private int _stypeid;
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
        public int CTypeID
        {
            get { return _ctypeid; }
            set { _ctypeid = value; RaisePropertyChanged("CTypeID"); }
        }
        public int STypeID
        {
            get { return _stypeid; }
            set { _stypeid = value; RaisePropertyChanged("STypeID"); }
        }

        #region Temperatura
        private int _ctempid;
        private string _ctempname;
        private string _ctempnote;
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
        public string CTempNote
        {
            get { return _ctempnote; }
            set
            {
                _ctempnote = value;
                RaisePropertyChanged("CTempNote");
            }
        }
        #endregion
    }

    #endregion

    #region cmProdSerial
    public class cmProdSerial : Edl256.cmCRUD
    {
        private int _serialid;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _batchid;
        private string _batchname;
        private string _vtodate;
        private DateTime _vtodateord;
        private bool? _active;
        private bool? _enabled;
        private int _stockid;
        private string _stockname;
        private int _warehid;
        private string _warehname;
        private string _tracecode;
        private string _labelcode;
        private string _doc;
        private int _ingid;
        private int _unititem;
        private bool? _sntinf;
        private bool? _labelled;
        private int _packid;
        private string _troquel;
        private string _barcode;
        private string _gtin;
        private int _serielength;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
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
        public string VtoDate
        {
            get { return _vtodate; }
            set { _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("LotDate");
            }
        }
        public string LotDate
        {
            get { return VtoDate; }
        }
        public DateTime VtoDateOrd
        {
            get { return _vtodateord; }
            set { _vtodateord = value; RaisePropertyChanged("VtoDateOrd"); }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public string BatchName
        {
            get { return _batchname; }
            set
            {
                _batchname = value;
                RaisePropertyChanged("BatchName");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batchname))
                {
                    RetVal = _batchname.Length;
                }
                return RetVal;
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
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
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public string WarehName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WarehName"); }
        }
        public string TraceCode
        {
            get { return _tracecode; }
            set
            {
                _tracecode = value;
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public string TraceGS1
        {
            get
            {
                return Edl256.Helper.GS1Code(TraceCode);
            }
        }
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string LabelGS1
        {
            get
            {
                return Edl256.Helper.GS1Code(LabelCode, SerieLength, BatchLength);
            }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public bool? SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }
        public bool? Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public string Troquel
        {
            get { return _troquel; }
            set { _troquel = value; RaisePropertyChanged("Troquel"); }
        }
        public string BarCode
        {
            get { return _barcode; }
            set { _barcode = value; RaisePropertyChanged("BarCode"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }

        private string _laboratoryname;
        private string _drugname;
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }

    }
    #endregion

    #region enGS1Sep
    public class enGS1Sep
    {
        public int Pos { get; set; }
    }
    #endregion

    #region enGS1Code
    public class enGS1Code
    {
        private string gtin = "";
        public string Gtin
        {
            get { return gtin; }
            set { gtin = value; }
        }
        private string gln = "";
        public string Gln
        {
            get { return gln; }
            set { gln = value; }
        }
        private string lote = "";
        public string Lote
        {
            get { return lote; }
            set { lote = value; }
        }
        private string fecvto = "";
        public string FecVto
        {
            get { return fecvto; }
            set { fecvto = value; }
        }
        private string fecela = "";
        public string FecEla
        {
            get { return fecela; }
            set { fecela = value; }
        }
        private string serie = "";
        public string Serie
        {
            get { return serie; }
            set { serie = value; }
        }
        private int sepuno = 0;
        public int SepUno
        {
            get { return sepuno; }
            set { sepuno = value; }
        }
        private int sepdos = 0;
        public int SepDos
        {
            get { return sepdos; }
            set { sepdos = value; }
        }
        private string lectura = "";
        public string Lectura
        {
            get { return lectura; }
            set { lectura = value; }
        }
        private string labelcode = "";
        public string LabelCode
        {
            get { return labelcode; }
            set { labelcode = value; }
        }
        private string gs1code = "";
        public string GS1Code
        {
            get { return gs1code; }
            set { gs1code = value; }
        }
        private string tracecode = "";
        public string TraceCode
        {
            get { return tracecode; }
            set { tracecode = value; }
        }
    }
    #endregion

    #region enTraceCode
    public class enTraceCode
    {
        public string TraceCode { get; set; }
    }
    #endregion
}
