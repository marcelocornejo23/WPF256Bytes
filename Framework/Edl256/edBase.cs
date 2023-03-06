using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    #region enCollectionItems
    public class enCollectionItems
    {
        public int IdInt { get; set; }
        public string IdStr { get; set; }
        public string Name { get; set; }
        public int Items { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region edComboBox
    public class edComboBox
    {
        private int? _idint;
        private string _idstr;
        private string _name;
        private string _valstr0;
        private string _valstr1;
        private string _valstr2;
        private string _valstr3;
        private string _valstr4;
        private string _valstr5;
        private string _valstr6;
        private string _valstr7;
        private string _valstr8;
        private string _valstr9;
        private string _valstra;
        private string _valstrb;
        private string _valstrc;
        private string _valstrd;
        private string _valstre;
        private string _valstrf;
        private string _valstrg;
        private string _valstrh;
        private string _valstri;
        private string _valstrj;
        private string _valstrk;
        private string _valstrl;
        private string _valstrm;
        private string _valstrn;
        private string _valstro;
        private string _valstrp;
        private string _valstrq;
        private string _valstrr;
        private bool _vallog0;
        private bool _vallog1;
        private bool _vallog2;
        private bool _vallog3;
        private bool _vallog4;
        private bool _vallog5;
        private bool _vallog6;
        private bool _vallog7;
        private bool _vallog8;
        private bool _vallog9;
        private DateTime _valdte0;
        private DateTime _valdte1;
        private DateTime _valdte2;
        private DateTime _valdte3;
        private int _valint0;
        private int _valint1;
        private int _valint2;
        private int _valint3;
        private int _valint4;
        private int _valint5;
        private int _valint6;
        private int _valint7;
        private int _valint8;
        private int _valint9;
        private int _valinta;
        private int _valintb;
        private int _valintc;
        private int _valintd;
        private int _valinte;
        private int _valintf;
        private int _valintg;
        private int _valinth;
        private decimal _valdec0;
        private decimal _valdec1;
        private decimal _valdec2;
        private decimal _valdec3;
        private decimal _valdec4;
        private decimal _valdec5;
        private decimal _valdec6;
        private decimal _valdec7;
        private decimal _valdec8;
        private decimal _valdec9;
        private string _isheader;
        private bool? _isenabled;
        private bool? _active;
        private string _flag;

        public int? IdInt
        {
            get
            {
                int? retval = _idint;
                if (_idint == null)
                    retval = 0;
                return retval;
            }
            set { _idint = value; }
        }

        public string IdStr
        {
            get
            {
                string retval = _idstr;
                if (_idstr == null)
                    retval = "";
                return retval;
            }
            set { _idstr = value; }
        }

        public string Name
        {
            get
            {
                string retval = _name;
                if (_name == null)
                    retval = "";
                return retval;
            }
            set { _name = value; }
        }

        public string ValStr0
        {
            get
            {
                string retval = _valstr0;
                if (_valstr0 == null)
                    retval = "";
                return retval;
            }
            set { _valstr0 = value; }
        }

        public string ValStr1
        {
            get
            {
                string retval = _valstr1;
                if (_valstr1 == null)
                    retval = "";
                return retval;
            }
            set { _valstr1 = value; }
        }

        public string ValStr2
        {
            get
            {
                string retval = _valstr2;
                if (_valstr2 == null)
                    retval = "";
                return retval;
            }
            set { _valstr2 = value; }
        }

        public string ValStr3
        {
            get
            {
                string retval = _valstr3;
                if (_valstr3 == null)
                    retval = "";
                return retval;
            }
            set { _valstr3 = value; }
        }

        public string ValStr4
        {
            get
            {
                string retval = _valstr4;
                if (_valstr4 == null)
                    retval = "";
                return retval;
            }
            set { _valstr4 = value; }
        }

        public string ValStr5
        { 
            get
            {
                string retval = _valstr5;
                if (_valstr5 == null)
                    retval = "";
                return retval;
            }
            set { _valstr5 = value; }
        }

        public string ValStr6
        {
            get
            {
                string retval = _valstr6;
                if (_valstr6 == null)
                    retval = "";
                return retval;
            }
            set { _valstr6 = value; }
        }

        public string ValStr7
        {
            get
            {
                string retval = _valstr7;
                if (_valstr7 == null)
                    retval = "";
                return retval;
            }
            set { _valstr7 = value; }
        }
        public string ValStr8
        {
            get
            {
                string retval = _valstr8;
                if (_valstr8 == null)
                    retval = "";
                return retval;
            }
            set { _valstr8 = value; }
        }
        public string ValStr9
        {
            get
            {
                string retval = _valstr9;
                if (_valstr9 == null)
                    retval = "";
                return retval;
            }
            set { _valstr9 = value; }
        }
        public string ValStra
        {
            get
            {
                string retval = _valstra;
                if (_valstra == null)
                    retval = "";
                return retval;
            }
            set { _valstra = value; }
        }
        public string ValStrb
        {
            get
            {
                string retval = _valstrb;
                if (_valstrb == null)
                    retval = "";
                return retval;
            }
            set { _valstrb = value; }
        }

        public string ValStrc
        {
            get
            {
                string retval = _valstrc;
                if (_valstrc == null)
                    retval = "";
                return retval;
            }
            set { _valstrc = value; }
        }
        public string ValStrd
        {
            get
            {
                string retval = _valstrd;
                if (_valstrd == null)
                    retval = "";
                return retval;
            }
            set { _valstrd = value; }
        }
        public string ValStre
        {
            get
            {
                string retval = _valstre;
                if (_valstre == null)
                    retval = "";
                return retval;
            }
            set { _valstre = value; }
        }
        public string ValStrf
        {
            get
            {
                string retval = _valstrf;
                if (_valstrf == null)
                    retval = "";
                return retval;
            }
            set { _valstrf = value; }
        }
        public string ValStrg
        {
            get
            {
                string retval = _valstrg;
                if (_valstrg == null)
                    retval = "";
                return retval;
            }
            set { _valstrg = value; }
        }
        public string ValStrh
        {
            get
            {
                string retval = _valstrh;
                if (_valstrh == null)
                    retval = "";
                return retval;
            }
            set { _valstrh = value; }
        }
        public string ValStri
        {
            get
            {
                string retval = _valstri;
                if (_valstri == null)
                    retval = "";
                return retval;
            }
            set { _valstri = value; }
        }
        public string ValStrj
        {
            get
            {
                string retval = _valstrj;
                if (_valstrj == null)
                    retval = "";
                return retval;
            }
            set { _valstrj = value; }
        }
        public string ValStrk
        {
            get
            {
                string retval = _valstrk;
                if (_valstrk == null)
                    retval = "";
                return retval;
            }
            set { _valstrk = value; }
        }
        public string ValStrl
        {
            get
            {
                string retval = _valstrl;
                if (_valstrl == null)
                    retval = "";
                return retval;
            }
            set { _valstrl = value; }
        }
        public string ValStrm
        {
            get
            {
                string retval = _valstrm;
                if (_valstrm == null)
                    retval = "";
                return retval;
            }
            set { _valstrm = value; }
        }
        public string ValStrn
        {
            get
            {
                string retval = _valstrn;
                if (_valstrn == null)
                    retval = "";
                return retval;
            }
            set { _valstrn = value; }
        }
        public string ValStro
        {
            get
            {
                string retval = _valstro;
                if (_valstro == null)
                    retval = "";
                return retval;
            }
            set { _valstro = value; }
        }
        public string ValStrp
        {
            get
            {
                string retval = _valstrp;
                if (_valstrp == null)
                    retval = "";
                return retval;
            }
            set { _valstrp = value; }
        }
        public string ValStrq
        {
            get
            {
                string retval = _valstrq;
                if (_valstrq == null)
                    retval = "";
                return retval;
            }
            set { _valstrq = value; }
        }
        public string ValStrr
        {
            get
            {
                string retval = _valstrr;
                if (_valstrr == null)
                    retval = "";
                return retval;
            }
            set { _valstrr = value; }
        }
        public bool ValLog0
        {
            get { return _vallog0;  }
            set { _vallog0 = value; }
        }
        public bool ValLog1
        {
            get { return _vallog1; }
            set { _vallog1 = value; }
        }
        public bool ValLog2
        {
            get { return _vallog2; }
            set { _vallog2 = value; }
        }
        public bool ValLog3
        {
            get { return _vallog3; }
            set { _vallog3 = value; }
        }
        public bool ValLog4
        {
            get { return _vallog4; }
            set { _vallog4 = value; }
        }
        public bool ValLog5
        {
            get { return _vallog5; }
            set { _vallog5 = value; }
        }
        public bool ValLog6
        {
            get { return _vallog6; }
            set { _vallog6 = value; }
        }
        public bool ValLog7
        {
            get { return _vallog7; }
            set { _vallog7 = value; }
        }
        public bool ValLog8
        {
            get { return _vallog8; }
            set { _vallog8 = value; }
        }
        public bool ValLog9
        {
            get { return _vallog9; }
            set { _vallog9 = value; }
        }
        public DateTime ValDte0
        {
            get
            {
                DateTime RetVal = new DateTime(2000, 01, 01);
                try
                {
                    if (!String.IsNullOrEmpty(_valdte0.ToString()))
                        RetVal = (DateTime)(_valdte0);
                }
                catch { }
                return RetVal;
            }
            set { _valdte0 = value; }
        }
        public DateTime ValDte1
        {
            get
            {
                DateTime RetVal = new DateTime(2000, 01, 01);
                try
                {
                    if (!String.IsNullOrEmpty(_valdte1.ToString()))
                        RetVal = (DateTime)(_valdte1);
                }
                catch { }
                return RetVal;
            }
            set { _valdte1 = value; }
        }
        public DateTime ValDte2
        {
            get
            {
                DateTime RetVal = new DateTime(2000, 01, 01);
                try
                {
                    if (!String.IsNullOrEmpty(_valdte2.ToString()))
                        RetVal = (DateTime)(_valdte2);
                }
                catch { }
                return RetVal;
            }
            set { _valdte2 = value; }
        }
        public DateTime ValDte3
        {
            get
            {
                DateTime RetVal = new DateTime(2000, 01, 01);
                try
                {
                    if (!String.IsNullOrEmpty(_valdte3.ToString()))
                        RetVal = (DateTime)(_valdte3);
                }
                catch { }
                return RetVal;
            }
            set { _valdte3 = value; }
        }
        public int ValInt0
        {
            get { return _valint0; }
            set { _valint0 = value; }
        }
        public int ValInt1
        {
            get { return _valint1; }
            set { _valint1 = value; }
        }
        public int ValInt2
        {
            get { return _valint2; }
            set { _valint2 = value; }
        }
        public int ValInt3
        {
            get { return _valint3; }
            set { _valint3 = value; }
        }
        public int ValInt4
        {
            get { return _valint4; }
            set { _valint4 = value; }
        }
        public int ValInt5
        {
            get { return _valint5; }
            set { _valint5 = value; }
        }
        public int ValInt6
        {
            get { return _valint6; }
            set { _valint6 = value; }
        }
        public int ValInt7
        {
            get { return _valint7; }
            set { _valint7 = value; }
        }
        public int ValInt8
        {
            get { return _valint8; }
            set { _valint8 = value; }
        }
        public int ValInt9
        {
            get { return _valint9; }
            set { _valint9 = value; }
        }
        public int ValInta
        {
            get { return _valinta; }
            set { _valinta = value; }
        }
        public int ValIntb
        {
            get { return _valintb; }
            set { _valintb = value; }
        }
        public int ValIntc
        {
            get { return _valintc; }
            set { _valintc = value; }
        }
        public int ValIntd
        {
            get { return _valintd; }
            set { _valintd = value; }
        }
        public int ValInte
        {
            get { return _valinte; }
            set { _valinte = value; }
        }
        public int ValIntf
        {
            get { return _valintf; }
            set { _valintf = value; }
        }
        public int ValIntg
        {
            get { return _valintg; }
            set { _valintg = value; }
        }
        public int ValInth
        {
            get { return _valinth; }
            set { _valinth = value; }
        }
        public decimal ValDec0
        {
            get { return _valdec0; }
            set { _valdec0 = value; }
        }
        public decimal ValDec1
        {
            get { return _valdec1; }
            set { _valdec1 = value; }
        }
        public decimal ValDec2
        {
            get { return _valdec2; }
            set { _valdec2 = value; }
        }
        public decimal ValDec3
        {
            get { return _valdec3; }
            set { _valdec3 = value; }
        }
        public decimal ValDec4
        {
            get { return _valdec4; }
            set { _valdec4 = value; }
        }
        public decimal ValDec5
        {
            get { return _valdec5; }
            set { _valdec5 = value; }
        }
        public decimal ValDec6
        {
            get { return _valdec6; }
            set { _valdec6 = value; }
        }
        public decimal ValDec7
        {
            get { return _valdec7; }
            set { _valdec7 = value; }
        }
        public decimal ValDec8
        {
            get { return _valdec8; }
            set { _valdec8 = value; }
        }
        public decimal ValDec9
        {
            get { return _valdec9; }
            set { _valdec9 = value; }
        }
        public string IsHeader
        {
            get
            {
                string retval=_isheader;
                if (_isheader == null)
                    retval = "false";
                return retval;
            }
            set {_isheader = value;}
        }

        public bool? IsEnabled
        {
            get
            {
                bool? retval = _isenabled;
                if (_isenabled == null)
                    retval = true;
                return retval;
            }
            set { _isenabled = value; }
        }
        public bool? Active
        {
            get
            {
                bool? retval = _active;
                if (_active == null)
                    retval = true;
                return retval;
            }
            set { _active = value; }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (_flag == null)
                {
                    if (_active == false) retval = "D";
                }
                else retval = _flag;
                return retval;
            }
            set { _flag = value; }
        }
    }
    #endregion

    #region dgComboBox
    public class dgComboBox
    {
        public int ColNum;
        public List<Edl256.edComboBox> CboItems = new List<Edl256.edComboBox>();
    }
    #endregion

    #region edComboDec
    public class edComboDec
    {
        private decimal _valdec;
        public decimal ValDec
        {
            get { return _valdec; }
            set { _valdec = value; }
        }
    }
    #endregion

    #region edReportType
    public class edReportType
    {
        private string _name;
        private bool _verticalorientation = true;
        private string _printform = "GENERAL";
        private int _userlevelid = 99;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string PrintForm
        {
            get { return _printform; }
            set { _printform = value; }
        }
        public bool VerticalOrientation
        {
            get { return _verticalorientation; }
            set { _verticalorientation = value; }
        }
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value; }
        }
        public string Orientation
        {
            get
            {
                return _verticalorientation ? "VERTICAL" : "HORIZONTAL";
            }
        }
    }
    #endregion

    #region enTxtLine
    public class enTxtLine
    {
        public string Line;
    }
    #endregion

    #region enXlsLine
    public class enXlsCell
    {
        public string Value;
    }
    public class enXlsRow
    {
        public List<enXlsCell> Columns = new List<enXlsCell>();
    }
    #endregion

    #region dtColumnFormat
    public class dtColumnFormat
    {
        private string _caption;
        private string _datatype;
        private int _maxlength=0;
        private int _decimalprecision=2;
        private string _format="";
        private string _note = "";
        public string Caption
        {
            get { return _caption; }
            set { _caption = value; }
        }
        public string DataType
        {
            get { return _datatype; }
            set { _datatype = value; }
        }
        public int MaxLength
        {
            get { return _maxlength; }
            set { _maxlength = value; }
        }
        public int DecimalPrecision
        {
            get { return _decimalprecision; }
            set { _decimalprecision = value; }
        }
        public string Format
        {
            get { return _format; }
            set { _format = value; }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; }
        }
    }
    #endregion

    #region dtFileFormat
    public class dtFileFormat
    {
        public string Extension = "TXT";
        public string DateFolderType = "";
        public string DateFileType = "";
        public bool WriteHeader = false;
        public bool WriteSchema = false;
        public bool FixColumnWidth = true;
        public string Separator = "";
        public string DecimalSeparator = ".";

        public List<dtColumnFormat> ColumnsFormat = new List<dtColumnFormat>();
    }
    #endregion
}