using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Deudores
{
    public class cmFacComercial : Edl256.cmBaseINPC
    {
        #region Fields
        private int _paytypeid;
        private string _paytypename;
        private int _paymethid;
        private string _paymethname;
        private int _daysval;
        private int _daysexp;
        private decimal _discexp;
        private int _daysfin;
        private decimal _discfin;
        private bool? _fdiscount;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discountg;
        #endregion

        #region Properties
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal"); }
        }
        public int DaysExp
        {
            get { return _daysexp; }
            set { _daysexp = value; RaisePropertyChanged("DaysExp"); }
        }
        public decimal DiscExp
        {
            get { return _discexp; }
            set { _discexp = value; RaisePropertyChanged("DiscExp"); }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set { _daysfin = value; RaisePropertyChanged("DaysFin"); }
        }
        public decimal DiscFin
        {
            get { return _discfin; }
            set { _discfin = value; RaisePropertyChanged("DiscFin"); }
        }
        public bool? FDiscount
        {
            get { return _fdiscount; }
            set { _fdiscount = value; RaisePropertyChanged("FDiscount"); }
        }
        public decimal Discount1
        {
            get { return _discount1; }
            set { _discount1 = value; RaisePropertyChanged("Discount1"); }
        }
        public decimal Discount2
        {
            get { return _discount2; }
            set { _discount2 = value; RaisePropertyChanged("Discount2"); }
        }
        public decimal DiscountG
        {
            get { return _discountg; }
            set { _discountg = value; RaisePropertyChanged("DiscountG"); }
        }
        #endregion
    }

    public class cmFacAccounting: Edl256.cmBaseINPC
    {
        #region Fields
        private string _accacrid;
        private string _accacrname;
        #endregion

        #region Properties
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID"); }
        }
        public string AccAcrName
        {
            get { return _accacrname; }
            set { _accacrname = value; RaisePropertyChanged("AccAcrName"); }
        }
        #endregion
    }

    public class cmFacDocuments : Edl256.cmBaseINPC
    {
        #region Fields
        private int _doctypeid;
        private int _invcopies;
        private int _invcopdif;
        private string _notedoc;
        #endregion

        #region Properties
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies"); }
        }
        public int InvCopDif
        {
            get { return _invcopdif; }
            set { _invcopdif = value; RaisePropertyChanged("InvCopDif"); }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        #endregion
    }
    public class cmFacComission: Edl256.cmBaseINPC
    {
        #region Fields
        private int _spersonid;
        private decimal _persale;
        private decimal _perpaid;
        #endregion

        #region Properties
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID"); }
        }
        public decimal PerSale
        {
            get { return _persale; }
            set { _persale = value; RaisePropertyChanged("PerSale"); }
        }
        public decimal PerPaid
        {
            get { return _perpaid; }
            set { _perpaid = value; RaisePropertyChanged("PerPaid"); }
        }
        #endregion
    }
}
