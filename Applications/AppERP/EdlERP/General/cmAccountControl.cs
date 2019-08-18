using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.General
{
    #region dgMensual
    public class dgMensual : Edl256.dgRow
    {
        private int _entityid;
        private string _entityname;
        private decimal _amountene;
        private decimal _amountfeb;
        private decimal _amountmar;
        private decimal _amountabr;
        private decimal _amountmay;
        private decimal _amountjun;
        private decimal _amountjul;
        private decimal _amountago;
        private decimal _amountsep;
        private decimal _amountoct;
        private decimal _amountnov;
        private decimal _amountdic;

        #region Properties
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
        public decimal AmountEne
        {
            get { return _amountene; }
            set
            {
                _amountene = value;
                RaisePropertyChanged("AmountEne");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountFeb
        {
            get { return _amountfeb; }
            set
            {
                _amountfeb = value;
                RaisePropertyChanged("AmountFeb");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountMar
        {
            get { return _amountmar; }
            set
            {
                _amountmar = value;
                RaisePropertyChanged("AmountMar");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountAbr
        {
            get { return _amountabr; }
            set
            {
                _amountabr = value;
                RaisePropertyChanged("AmountAbr");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountMay
        {
            get { return _amountmay; }
            set
            {
                _amountmay = value;
                RaisePropertyChanged("AmountMay");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountJun
        {
            get { return _amountjun; }
            set
            {
                _amountjun = value;
                RaisePropertyChanged("AmountJun");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountJul
        {
            get { return _amountjul; }
            set
            {
                _amountjul = value;
                RaisePropertyChanged("AmountJul");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountAgo
        {
            get { return _amountago; }
            set
            {
                _amountago = value;
                RaisePropertyChanged("AmountAgo");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountSep
        {
            get { return _amountsep; }
            set
            {
                _amountsep = value;
                RaisePropertyChanged("AmountSep");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountOct
        {
            get { return _amountoct; }
            set
            {
                _amountoct = value;
                RaisePropertyChanged("AmountOct");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountNov
        {
            get { return _amountnov; }
            set
            {
                _amountnov = value;
                RaisePropertyChanged("AmountNov");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountDic
        {
            get { return _amountdic; }
            set
            {
                _amountdic = value;
                RaisePropertyChanged("AmountDic");
                RaisePropertyChanged("AmountTot");
            }
        }
        public decimal AmountTot
        {
            get
            {
                return AmountEne + AmountFeb + AmountMar + AmountAbr + AmountMay + AmountJun +
                  AmountJul + AmountAgo + AmountSep + AmountOct + AmountNov + AmountDic;
            }
        }
        #endregion
    }
    #endregion

    #region dgPendientes
    public class dgPendientes : Edl256.dgRow
    {
        private int _entityid;
        private string _entityname;
        private string _doc;
        private DateTime _expdate;
        private DateTime _docdate;
        private DateTime _findate;
        private decimal _discfinc;
        private decimal _amountdoc;
        private decimal _amountpay;
        private decimal _amountpan;

        #region Properties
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
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                RaisePropertyChanged("Flag");
            }
        }
        public DateTime ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime FinDate
        {
            get { return _findate; }
            set { _findate = value; RaisePropertyChanged("FinDate"); }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountFin");
            }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountSal");
            }
        }
        public decimal AmountPay
        {
            get { return _amountpay; }
            set
            {
                _amountpay = value;
                RaisePropertyChanged("AmountPay");
                RaisePropertyChanged("AmountSal");
            }
        }
        public decimal AmountPan
        {
            get { return _amountpan; }
            set
            {
                _amountpan = value;
                RaisePropertyChanged("AmountPan");
                RaisePropertyChanged("AmountSal");
            }
        }

        public decimal AmountSal
        {
            get { return AmountDoc - AmountPay - AmountPan; }
        }
        public decimal AmountFin
        {
            get
            {
                return (AmountDoc - AmountPay - AmountPan) - Math.Round((AmountDoc - AmountPay - AmountPan) * DiscFinc / 100, 2);
            }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                switch (Doc.Substring(0, 2))
                {
                    case "RE":
                        RetVal = "blue";
                        break;
                    case "NC":
                        RetVal = "green";
                        break;
                    case "ND":
                        RetVal = "red";
                        break;
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region dgCheques
    public class dgCheques : Edl256.dgRow
    {
        private string _bankcityid;
        private int _bankid;
        private int _cityid;
        private string _checknum;
        private DateTime _checkdate;
        private decimal _amount;
        private string _bankname;
        private string _cityname;
        private string _provinceid;
        private bool _own;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set { _checknum = value; RaisePropertyChanged("CheckNum"); }
        }
        public string BankCityID
        {
            get { return _bankcityid; }
            set { _bankcityid = value; RaisePropertyChanged("BankCityID"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public DateTime CheckDate
        {
            get { return _checkdate; }
            set { _checkdate = value; RaisePropertyChanged("CheckDate"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public bool Own
        {
            get { return _own; }
            set { _own = value; RaisePropertyChanged("Own"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set
            {
                _cityname = value;
                RaisePropertyChanged("CityName");
                RaisePropertyChanged("City");
            }
        }
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("City");
            }
        }
        public string City
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(CityName))
                {
                    RetVal = CityName.Trim();
                    if (!String.IsNullOrEmpty(ProvinceID))
                    {
                        RetVal = RetVal + " (" + ProvinceID.Trim() + ")";
                    }
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region cmAccountControl
    public class cmAccountControl : Edl256.cmRegs
    {
        private DateTime _dateini;
        private DateTime _dateend;

        #region Properties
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
        #endregion

        #region Docs
        public Edl256.FullObservableCollection<dgPendientes> Pendientes = new Edl256.FullObservableCollection<dgPendientes>();
        public Edl256.FullObservableCollection<dgCheques> Cheques = new Edl256.FullObservableCollection<dgCheques>();
        public Edl256.FullObservableCollection<dgMensual> Ventas = new Edl256.FullObservableCollection<dgMensual>();
        public Edl256.FullObservableCollection<dgMensual> Cobranzas = new Edl256.FullObservableCollection<dgMensual>();
        public Edl256.FullObservableCollection<dgMensual> Plazos = new Edl256.FullObservableCollection<dgMensual>();
        public cmAccountControl()
        {
            Pendientes.CollectionChanged += Pendientes_CollectionChanged;
            Cheques.CollectionChanged += Cheques_CollectionChanged;
        }

        private void Pendientes_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDoc");
            RaisePropertyChanged("SumAmountPay");
            RaisePropertyChanged("SumAmountSal");
            RaisePropertyChanged("SumAmountFin");
        }
        private void Cheques_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountChe");
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDoc
        {
            get { return Pendientes.Select(x => x.AmountDoc).Sum(); }
        }
        public decimal SumAmountPay
        {
            get { return Pendientes.Select(x => x.AmountPay).Sum(); }
        }
        public decimal SumAmountSal
        {
            get { return Pendientes.Select(x => x.AmountSal).Sum(); }
        }
        public decimal SumAmountFin
        {
            get { return Pendientes.Select(x => x.AmountFin).Sum(); }
        }
        public decimal SumAmountChe
        {
            get { return Cheques.Select(x => x.Amount).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Pendientes != null) Pendientes.Clear();
            if (Cheques != null) Cheques.Clear();
        }
        #endregion
    }
    #endregion
}
