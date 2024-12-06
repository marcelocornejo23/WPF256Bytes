using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.General
{
    #region dgMenFlag
    public class dgMenFlag : Edl256.dgRow
    {
        private string _flagene;
        private string _flagfeb;
        private string _flagmar;
        private string _flagabr;
        private string _flagmay;
        private string _flagjun;
        private string _flagjul;
        private string _flagago;
        private string _flagsep;
        private string _flagoct;
        private string _flagnov;
        private string _flagdic;
        private string _flagtot;
        private string _flagpro;

        #region Properties
        public string FlagENE
        {
            get { return _flagene; }
            set { _flagene = value; RaisePropertyChanged("FlagENE"); }
        }
        public string FlagFEB
        {
            get { return _flagfeb; }
            set { _flagfeb = value; RaisePropertyChanged("FlagFEB"); }
        }
        public string FlagMAR
        {
            get { return _flagmar; }
            set { _flagmar = value; RaisePropertyChanged("FlagMAR"); }
        }
        public string FlagABR
        {
            get { return _flagabr; }
            set { _flagabr = value; RaisePropertyChanged("FlagABR"); }
        }
        public string FlagMAY
        {
            get { return _flagmay; }
            set { _flagmay = value; RaisePropertyChanged("FlagMAY"); }
        }
        public string FlagJUN
        {
            get { return _flagjun; }
            set { _flagjun = value; RaisePropertyChanged("FlagJUN"); }
        }
        public string FlagJUL
        {
            get { return _flagjul; }
            set { _flagjul = value; RaisePropertyChanged("FlagJUL"); }
        }
        public string FlagAGO
        {
            get { return _flagago; }
            set { _flagago = value; RaisePropertyChanged("FlagAGO"); }
        }
        public string FlagSEP
        {
            get { return _flagsep; }
            set { _flagsep = value; RaisePropertyChanged("FlagSEP"); }
        }
        public string FlagOCT
        {
            get { return _flagoct; }
            set { _flagoct = value; RaisePropertyChanged("FlagOCT"); }
        }
        public string FlagNOV
        {
            get { return _flagnov; }
            set { _flagnov = value; RaisePropertyChanged("FlagNOV"); }
        }
        public string FlagDIC
        {
            get { return _flagdic; }
            set { _flagdic = value; RaisePropertyChanged("FlagDIC"); }
        }
        public string FlagTOT
        {
            get { return _flagtot; }
            set { _flagtot = value; RaisePropertyChanged("FlagTOT"); }
        }
        public string FlagPRO
        {
            get { return _flagpro; }
            set { _flagpro = value; RaisePropertyChanged("FlagPRO"); }
        }
        #endregion
    }
    #endregion

    #region dgMensual
    public class dgMensual : Edl256.dgRow
    {
        private int _entityid;
        private string _entityname;
        private decimal _ene;
        private decimal _feb;
        private decimal _mar;
        private decimal _abr;
        private decimal _may;
        private decimal _jun;
        private decimal _jul;
        private decimal _ago;
        private decimal _sep;
        private decimal _oct;
        private decimal _nov;
        private decimal _dic;
        private decimal _zero;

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
        public decimal ENE
        {
            get { return _ene; }
            set
            {
                _ene = value;
                RaisePropertyChanged("ENE");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal FEB
        {
            get { return _feb; }
            set
            {
                _feb = value;
                RaisePropertyChanged("FEB");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal MAR
        {
            get { return _mar; }
            set
            {
                _mar = value;
                RaisePropertyChanged("MAR");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal ABR
        {
            get { return _abr; }
            set
            {
                _abr = value;
                RaisePropertyChanged("ABR");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal MAY
        {
            get { return _may; }
            set
            {
                _may = value;
                RaisePropertyChanged("MAY");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal JUN
        {
            get { return _jun; }
            set
            {
                _jun = value;
                RaisePropertyChanged("JUN");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal JUL
        {
            get { return _jul; }
            set
            {
                _jul = value;
                RaisePropertyChanged("JUL");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal AGO
        {
            get { return _ago; }
            set
            {
                _ago = value;
                RaisePropertyChanged("AGO");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal SEP
        {
            get { return _sep; }
            set
            {
                _sep = value;
                RaisePropertyChanged("SEP");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal OCT
        {
            get { return _oct; }
            set
            {
                _oct = value;
                RaisePropertyChanged("OCT");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal NOV
        {
            get { return _nov; }
            set
            {
                _nov = value;
                RaisePropertyChanged("NOV");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal DIC
        {
            get { return _dic; }
            set
            {
                _dic = value;
                RaisePropertyChanged("DIC");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal ZERO
        {
            get { return _zero; }
            set { _zero = value; RaisePropertyChanged("ZERO"); }
        }
        public decimal TOT
        {
            get
            {
                return ENE + FEB + MAR + ABR + MAY + JUN +
                  JUL + AGO + SEP + OCT + NOV + DIC;
            }
        }

        public decimal PRX
        {
            get
            {
                return (ENE + FEB + MAR + ABR + MAY + JUN +
                  JUL + AGO + SEP + OCT + NOV + DIC) / 12;
            }
        }
        public decimal PRO
        {
            get
            {
                decimal RetVal = 0;
                int meses = 0;
                if (ENE > 0) meses += 1;
                if (FEB > 0) meses += 1;
                if (MAR > 0) meses += 1;
                if (ABR > 0) meses += 1;
                if (MAY > 0) meses += 1;
                if (JUN > 0) meses += 1;
                if (JUL > 0) meses += 1;
                if (AGO > 0) meses += 1;
                if (SEP > 0) meses += 1;
                if (OCT > 0) meses += 1;
                if (NOV > 0) meses += 1;
                if (DIC > 0) meses += 1;
                RetVal = meses == 0 ? 0 : (ENE + FEB + MAR + ABR + MAY + JUN +
                  JUL + AGO + SEP + OCT + NOV + DIC) / meses;
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region dgPendientes
    public class dgPendientes : Edl256.dgRow
    {
        public int LimCredDay;
        public int GenDaysTol;

        private int _entityid;
        private string _entityname;
        private string _doc;
        private DateTime _duedate;
        private DateTime _docdate;
        private DateTime _findate;
        private DateTime _toldate;
        private decimal _discfinc;
        private decimal _amountdoc;
        private decimal _amountpay;
        private decimal _amountpan;
        private decimal _amountdeu;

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
                RaisePropertyChanged("Flag2");
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set
            {
                _docdate = value;
                RaisePropertyChanged("DocDate");
                RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("DaysVal");
                RaisePropertyChanged("DaysExd");
                RaisePropertyChanged("Flag");
            }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set
            {
                _duedate = value;
                RaisePropertyChanged("DueDate");
                RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("DaysCre");
            }
        }
        public DateTime FinDate
        {
            get { return _findate; }
            set
            {
                _findate = value;
                RaisePropertyChanged("FinDate");
                RaisePropertyChanged("DaysCre");
            }
        }
        public DateTime TolDate
        {
            get { return _toldate; }
            set
            {
                _toldate = value;
                RaisePropertyChanged("TolDate");
                RaisePropertyChanged("DaysExd");
                RaisePropertyChanged("DaysTol");
                RaisePropertyChanged("Flag");
            }
        }
        public int DaysDue
        {
            get
            {
                return Convert.ToInt32((DueDate - DocDate).TotalDays);
            }
        }
        public int DaysCre
        {
            get
            {
                return Convert.ToInt32((FinDate - DueDate).TotalDays);
            }
        }
        public int DaysTol
        {
            get
            {
                return Convert.ToInt32((TolDate - FinDate).TotalDays);
            }
        }

        public string DaysPlz
        {
            get
            {
                string RetVal = DaysDue > 0 ? DaysDue.ToString("###") : "";
                if (string.IsNullOrEmpty(RetVal))
                    RetVal = DaysCre > 0 ? DaysCre.ToString("###") : "";
                else
                    RetVal = RetVal + (DaysCre > 0 ? "+" + DaysCre.ToString("###") : "");
                if (string.IsNullOrEmpty(RetVal))
                    RetVal = DaysTol > 0 ? DaysTol.ToString("###") : "";
                else
                    RetVal = RetVal + (DaysTol > 0 ? "+" + DaysTol.ToString("###") : "");
                return RetVal;
            }
        }
        public int DaysVal
        {
            get { return Convert.ToInt32((DateTime.Now - DocDate).TotalDays); }
        }
        public int DaysExd
        {
            get
            {
                int RetVal = 0;
                if (Doc.Substring(0, 2) == "FC" || Doc.Substring(0, 2) == "ND")
                {
                    RetVal = Convert.ToInt32((DateTime.Now - DocDate).TotalDays) - Convert.ToInt32((TolDate - DocDate).TotalDays);
                }
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                if (Doc.Substring(0, 2) == "FC" || Doc.Substring(0, 2) == "ND")
                {
                    int plazo = Convert.ToInt32((TolDate - DocDate).TotalDays);
                    int pagos = Convert.ToInt32((DateTime.Now - DocDate).TotalDays);
                    //RetVal = pagos <= plazo ? "" : pagos <= plazo + LimCredDay ? "yellow" : "red";
                    RetVal = pagos <= plazo ? "" : pagos <= plazo  ? "yellow" : "red";
                }
                return RetVal;
            }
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
                RaisePropertyChanged("AmountPar");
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
                RaisePropertyChanged("AmountPar");
                RaisePropertyChanged("AmountSal");
            }
        }
        public decimal AmountDeu
        {
            get { return _amountdeu; }
            set { _amountdeu = value; RaisePropertyChanged("AmountDeu"); }
        }
        public decimal AmountPar
        {
            get { return AmountPay + AmountPan; }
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
        public string Flag2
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
        private int _bankid;
        private string _checknum;
        private DateTime _checkdate;
        private decimal _amount;
        private string _bankname;
        private string _cityname;
        private string _provcode;
        private bool _own;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set { _checknum = value; RaisePropertyChanged("CheckNum"); }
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
            set
            {
                _own = value;
                RaisePropertyChanged("Own");
            }
        }
        public string FlagOwn
        {
            get
            {
                return _own ? "X" : "";
            }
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
        public string ProvCode
        {
            get { return _provcode; }
            set
            {
                _provcode = value;
                RaisePropertyChanged("ProvCode");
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
                    if (!String.IsNullOrEmpty(ProvCode))
                    {
                        RetVal = RetVal + " (" + ProvCode.Trim() + ")";
                    }
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region enPaymentDoc
    public class enPaymentDoc
    {
        public int DocID { get; set; }
        public DateTime PayDate { get; set; }
        public int PayNum { get; set; }
        public int EntityID { get; set; }
        public string DocInv { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal Imputado { get; set; }
    }
    #endregion

    #region enPaymentVal
    public class enPaymentVal
    {
        public int DocID { get; set; }
        public string DocVal { get; set; }
        public DateTime ValDate { get; set; }
        public DateTime PagDate { get; set; }
        public decimal Amount { get; set; }
        public decimal Imputado { get; set; }
    }
    #endregion

    #region dgPaymentExp
    public class dgPaymentExp : Edl256.dgRow
    {
        public int LimCredDay;
        public int GenDaysTol;

        private DateTime _paydate;
        private int _paynum;
        private int _entityid;
        private string _docinv;
        private DateTime _docdate;
        private DateTime _duedate;
        private string _docval;
        private DateTime _pagdate;
        private DateTime _valdate;
        private decimal _amount;

        #region Properties
        public DateTime PayDate
        {
            get { return _paydate; }
            set { _paydate = value; RaisePropertyChanged("PayDate"); }
        }
        public int PayNum
        {
            get { return _paynum; }
            set { _paynum = value; RaisePropertyChanged("PayNum"); }
        }
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string DocInv
        {
            get { return _docinv; }
            set { _docinv = value; RaisePropertyChanged("DocInv"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set
            {
                _docdate = value;
                RaisePropertyChanged("DocDate");
                RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("DaysVal");
            }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set
            {
                _duedate = value;
                RaisePropertyChanged("DueDate");
                RaisePropertyChanged("DaysDue");
            }
        }

        public int DaysDue
        {
            get { return Convert.ToInt32((DueDate - DocDate).TotalDays); }
        }
        public DateTime ValDate
        {
            get { return _valdate; }
            set
            {
                _valdate = value;
                RaisePropertyChanged("ValDate");
                RaisePropertyChanged("DaysVal");
            }
        }

        public DateTime PagDate
        {
            get { return _pagdate; }
            set
            {
                _pagdate = value;
                RaisePropertyChanged("PagDate");
                RaisePropertyChanged("DaysVal");
            }
        }
        public int DaysVal
        {
            get { return Convert.ToInt32(((ValDate < PagDate ? (_docval.Contains("TRANSFER") ? ValDate : PagDate) : ValDate) - DocDate).TotalDays); }
        }
        public string DocVal
        {
            get { return _docval; }
            set { _docval = value; RaisePropertyChanged("DocVal"); }
        }
        public bool IsValPay
        {
            get
            {
                return _docval.Contains("CHEQUE") ||
                    _docval.Contains("EFECTIVO") ||
                    _docval.Contains("TRANSFER") ? true : false;
            }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public int DaysExd
        {
            get
            {
                int RetVal = 0;
                if (DocInv.Substring(0, 2) == "FC" || DocInv.Substring(0, 2) == "ND")
                {
                    RetVal = Convert.ToInt32(((ValDate < PagDate ? (_docval.Contains("TRANSFER") ? ValDate : PagDate) : ValDate) - DocDate).TotalDays) - Convert.ToInt32((DueDate - DocDate).TotalDays);
                }
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                if (DocInv.Substring(0, 2) == "FC" || DocInv.Substring(0, 2) == "ND")
                {
                    int plazo = Convert.ToInt32((DueDate - DocDate).TotalDays);
                    int pagos = Convert.ToInt32(((ValDate < PagDate ? (_docval.Contains("TRANSFER") ? ValDate : PagDate) : ValDate) - DocDate).TotalDays);
                    RetVal = pagos <= plazo ? "" : pagos <= plazo + LimCredDay + GenDaysTol ? "yellow" : "red";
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

        private int _selmonth;
        private DateTime _dateini;
        private DateTime _dateend;
        private int _daysdue;
        private string _note;

        #region Properties
        public int SelMonth
        {
            get { return _selmonth; }
            set
            {
                _selmonth = value;
                RaisePropertyChanged("SelMonth");
                if (_selmonth != 0 & Imputaciones != null)
                {
                    ImputacionMensual.Clear();
                    ImputacionMensual.AddRange(Imputaciones.Where(x => x.PayDate.Month == SelMonth).OrderBy(x => x.PayDate).ThenBy(x => x.PayNum).ThenBy(x => x.DueDate));
                }
            }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set
            {
                _dateini = value;
                _dateend = _dateend != _dateini.AddDays(364) ? Edl256.Helper.LastDayOfMonth(_dateini.AddDays(364)) : _dateend;
                RaisePropertyChanged("DateIni");
                RaisePropertyChanged("DateEnd");
            }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set
            {
                _dateend = value;
                _dateini = _dateini != _dateend.AddDays(-365) ? Edl256.Helper.FirstDayOfMonth(_dateini.AddDays(-365)) : _dateini;
                RaisePropertyChanged("DateEnd");
                RaisePropertyChanged("DateIni");
            }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        #endregion

        #region Docs
        public Edl256.FullObservableCollection<dgMensual> Facturas = new Edl256.FullObservableCollection<dgMensual>();
        public Edl256.FullObservableCollection<dgMensual> Pagos = new Edl256.FullObservableCollection<dgMensual>();
        public Edl256.FullObservableCollection<dgMensual> Plazos = new Edl256.FullObservableCollection<dgMensual>();
        public Edl256.FullObservableCollection<dgMenFlag> Comparativa = new Edl256.FullObservableCollection<dgMenFlag>();
        public Edl256.FullObservableCollection<dgPaymentExp> ImputacionMensual = new Edl256.FullObservableCollection<dgPaymentExp>();
        public List<dgPaymentExp> Imputaciones = new List<dgPaymentExp>();
        public Edl256.FullObservableCollection<dgPendientes> Pendientes = new Edl256.FullObservableCollection<dgPendientes>();
        public Edl256.FullObservableCollection<dgCheques> Cheques = new Edl256.FullObservableCollection<dgCheques>();
        public cmAccountControl()
        {
            Pendientes.CollectionChanged += Pendientes_CollectionChanged;
            Cheques.CollectionChanged += Cheques_CollectionChanged;
            ImputacionMensual.CollectionChanged += ImputacionMensual_CollectionChanged;
        }

        private void Pendientes_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDoc");
            RaisePropertyChanged("SumAmountPay");
            RaisePropertyChanged("SumAmountSal");
            RaisePropertyChanged("SumAmountFin");
            UpdLimCredDis();
        }
        public virtual void UpdLimCredDis() { }
        private void Cheques_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecTTot");
            RaisePropertyChanged("QtyChecTTot");
            UpdLimCredDis();
        }
        private void ImputacionMensual_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecTTot");
            RaisePropertyChanged("QtyChecTTot");
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDoc
        {
            get { return Pendientes.Select(x => x.AmountDoc).Sum(); }
        }
        public decimal SumAmountPar
        {
            get { return Pendientes.Select(x => x.AmountPar).Sum(); }
        }
        public decimal SumAmountSal
        {
            get { return Pendientes.Select(x => x.AmountSal).Sum(); }
        }
        public decimal SumAmountFin
        {
            get { return Pendientes.Select(x => x.AmountFin).Sum(); }
        }
        public decimal SumChecTTot
        {
            get { return Cheques.Select(x => x.Amount).Sum(); }
        }
        public int QtyChecTTot
        {
            get { return Cheques.Count(); }
        }
        public decimal QtyDaysDue
        {
            get { return ImputacionMensual.Count() == 0 ? 0 : ImputacionMensual.Select(x => x.DaysDue).Sum() / ImputacionMensual.Count(); }
        }
        public decimal QtyDaysVal
        {
            get { return ImputacionMensual.Count() == 0 ? 0 : ImputacionMensual.Select(x => x.DaysVal).Sum() / ImputacionMensual.Count(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Facturas != null) Facturas.Clear();
            if (Pagos != null) Pagos.Clear();
            if (Plazos != null) Plazos.Clear();
            if (Comparativa != null) Comparativa.Clear();
            if (Imputaciones != null) Imputaciones.Clear();
            if (Pendientes != null) Pendientes.Clear();
            if (Cheques != null) Cheques.Clear();
        }
        #endregion
    }
    #endregion
}
