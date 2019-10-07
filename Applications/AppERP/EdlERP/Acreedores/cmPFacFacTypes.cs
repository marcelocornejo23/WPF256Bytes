using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Acreedores
{
    public class cmFacCommercial : Edl256.cmBaseINPC
    {
        #region ID
        private int _faccomid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int FacComID
        {
            get { return _faccomid; }
            set { _faccomid = value; RaisePropertyChanged("FacComID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        #endregion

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

    public class cmFacAccounting : Edl256.cmBaseINPC
    {
        #region ID
        private int _facaccid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int FacAccID
        {
            get { return _facaccid; }
            set { _facaccid = value; RaisePropertyChanged("FacAccID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        #endregion

        #region Fields
        private int _gciatypeid;
        private string _accacrid;
        private string _accacrname;
        #endregion

        #region Properties
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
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

    public class cmFacType : Edl256.cmCRUD
    {
        #region ID
        private int _factypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        #endregion

        #region Fields
        private int _invtypeid;
        private int _faccomid;
        private int _facaccid;
        private bool? _active;
        private bool? _enabled;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int FacComID
        {
            get { return _faccomid; }
            set { _faccomid = value; RaisePropertyChanged("FacComID"); }
        }
        public int FacAccID
        {
            get { return _facaccid; }
            set { _facaccid = value; RaisePropertyChanged("FacAccID"); }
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
        #endregion

        #region FacCommercial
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
        #endregion

        #region FacAccounting
        #region Fields
        private int _gciatypeid;
        private string _accacrid;
        private string _accacrname;
        #endregion

        #region Properties
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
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
        #endregion
    }

    #region enFacType
    public class enFacType
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int InvTypeID { get; set; }
    }
    #endregion

    #region enFacTypeSupp
    public class enFacTypeSupp
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool IsDefault { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public string AccAcrID { get; set; }
        public string AccAcrName { get; set; }
        public int GciaTypeID { get; set; }
        public int OrdNum { get; set; }
    }
    #endregion
}
