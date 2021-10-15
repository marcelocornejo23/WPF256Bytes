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
        private int _daysdue;
        private decimal _discdue;
        private int _daysfin;
        private decimal _discfin;
        private bool _fdiscount;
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
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue"); }
        }
        public decimal DiscDue
        {
            get { return _discdue; }
            set { _discdue = value; RaisePropertyChanged("DiscDue"); }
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
        public bool FDiscount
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
        private string _gciatypename;
        private string _accdeuid;
        private string _accdeuname;
        private string _accacrid;
        private string _accacrname;
        #endregion

        #region Properties
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public string GciaTypeName
        {
            get { return _gciatypename; }
            set { _gciatypename = value; RaisePropertyChanged("GciaTypeName"); }
        }
        public string AccDeuID
        {
            get { return _accdeuid; }
            set { _accdeuid = value; RaisePropertyChanged("AccDeuID"); }
        }
        public string AccDeuName
        {
            get { return _accdeuname; }
            set { _accdeuname = value; RaisePropertyChanged("AccDeuName"); }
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
        private bool? _active;
        private bool? _enabled;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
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
        private int _faccomid;
        private bool? _faccomro;
        private int _paytypeid;
        private string _paytypename;
        private int _paymethid;
        private string _paymethname;
        private int _daysval;
        private int _daysdue;
        private decimal _discdue;
        private int _daysfin;
        private decimal _discfin;
        private bool? _fdiscount;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discountg;
        #endregion

        #region Properties
        public int FacComID
        {
            get { return _faccomid; }
            set { _faccomid = value; RaisePropertyChanged("FacComID"); }
        }
        public bool? FacComRO
        {
            get { return _faccomro; }
            set { _faccomro = value; RaisePropertyChanged("FacComRO"); }
        }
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
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue"); }
        }
        public decimal DiscDue
        {
            get { return _discdue; }
            set { _discdue = value; RaisePropertyChanged("DiscDue"); }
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
        private int _facaccid;
        private bool? _facaccro;
        private int _gciatypeid;
        private string _gciatypename;
        private string _accdeuid;
        private string _accdeuname;
        private string _accacrid;
        private string _accacrname;
        #endregion

        #region Properties
        public int FacAccID
        {
            get { return _facaccid; }
            set { _facaccid = value; RaisePropertyChanged("FacAccID"); }
        }
        public bool? FacAccRO
        {
            get { return _facaccro; }
            set { _facaccro = value; RaisePropertyChanged("FacAccRO"); }
        }
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public string GciaTypeName
        {
            get { return _gciatypename; }
            set { _gciatypename = value; RaisePropertyChanged("GciaTypeName"); }
        }
        public string AccDeuID
        {
            get { return _accdeuid; }
            set { _accdeuid = value; RaisePropertyChanged("AccDeuID"); }
        }
        public string AccDeuName
        {
            get { return _accdeuname; }
            set { _accdeuname = value; RaisePropertyChanged("AccDeuName"); }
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

    #region enFacTypeMod
    public class enFacTypeMod: enFacType
    {
        #region FacCommercials
        public int FacComID;
        public bool FacComRO;
        public int PayTypeID;
        public int PayMethID;
        public int DaysVal;
        public int DaysDue;
        public decimal DiscDue;
        public int DaysFin;
        public decimal DiscFin;
        public bool FDiscount;
        public decimal DiscountG;
        public decimal Discount1;
        public decimal Discount2;
        #endregion

        #region FacAccounting
        public int FacAccID;
        public bool FacAccRO;
        public int GciaTypeID;
        public string AccDeuID;
        public string AccDeuName;
        public string AccAcrID;
        public string AccAcrName;
        #endregion
    }
    #endregion

    #region cmFacTypesEnt
    public class cmFacTypesEnt: Edl256.cmBaseINPC
    {
        private int _factypeid;
        private int _facitemid;
        public int FacTypeID
        {
            get { return _factypeid; }
            set
            {
                _factypeid = value;
                RaisePropertyChanged("FacTypeID");
                RaisePropertyChanged("FacTipoID");
            }
        }
        public int FacItemID
        {
            get { return _facitemid; }
            set
            {
                _facitemid = value;
                RaisePropertyChanged("FacItemID");
                RaisePropertyChanged("FacTipoID");
            }
        }
        public string FacTipoID
        {
            get
            {
                return Edl256.Helper.StrZero(FacTypeID, 3) + Edl256.Helper.StrZero(FacItemID, 3);
            }
        }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool IsDefault { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public int OrdNum { get; set; }

        #region FacCommercials
        public int PayTypeID { get; set; }
        public string PayTypeName { get; set; }
        public int PayMethID { get; set; }
        public string PayMethName { get; set; }
        public int DaysVal { get; set; }
        public int DaysDue { get; set; }
        public decimal DiscDue { get; set; }
        public int DaysFin { get; set; }
        public decimal DiscFin { get; set; }
        public bool FDiscount { get; set; }
        public decimal DiscountG { get; set; }
        public decimal Discount1 { get; set; }
        public decimal Discount2 { get; set; }
        #endregion

        #region FacAccounting
        public string AccDeuID { get; set; }
        public string AccDeuName { get; set; }
        public string AccAcrID { get; set; }
        public string AccAcrName { get; set; }
        public int GciaTypeID { get; set; }
        public string GciaTypeName { get; set; }
        #endregion
    }
    #endregion

    #region dgFacTypesEnt
    public class dgFacTypesEnt : Edl256.dgRowCrud
    {
        #region Fields
        private int _factypeid;
        private int _facitemid;
        private string _factypename;
        private string _description="";
        private int _invtypeid;
        private bool _active;
        private bool _isdefault;
        #endregion

        #region Properties
        public int FacItemID
        {
            get { return _facitemid; }
            set { _facitemid = value; RaisePropertyChanged("FacItemID"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string FacTypeName
        {
            get { return _factypename; }
            set { _factypename = value; RaisePropertyChanged("FacTypeName"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool IsDefault
        {
            get { return _isdefault; }
            set { _isdefault = value; RaisePropertyChanged("IsDefault"); }
        }
        #endregion

        #region FacCommercial
        #region Fields
        private int _faccomid;
        private int _paytypeid;
        private string _paytypename;
        private int _paymethid;
        private string _paymethname;
        private int _daysval;
        private int _daysdue;
        private decimal _discdue;
        private int _daysfin;
        private decimal _discfin;
        private bool? _fdiscount;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discountg;
        #endregion

        #region Properties
        public int FacComID
        {
            get { return _faccomid; }
            set { _faccomid = value; RaisePropertyChanged("FacComID"); }
        }
        public bool FacComRO { get; set; }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal DiscDue
        {
            get { return _discdue; }
            set { _discdue = value; RaisePropertyChanged("DiscDue");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set { _daysfin = value; RaisePropertyChanged("DaysFin");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal DiscFin
        {
            get { return _discfin; }
            set { _discfin = value; RaisePropertyChanged("DiscFin");
                RaisePropertyChanged("UniqueID");
            }
        }
        public bool? FDiscount
        {
            get { return _fdiscount; }
            set { _fdiscount = value; RaisePropertyChanged("FDiscount");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal Discount1
        {
            get { return _discount1; }
            set { _discount1 = value; RaisePropertyChanged("Discount1");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal Discount2
        {
            get { return _discount2; }
            set { _discount2 = value; RaisePropertyChanged("Discount2");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal DiscountG
        {
            get { return _discountg; }
            set { _discountg = value; RaisePropertyChanged("DiscountG");
                RaisePropertyChanged("UniqueID");
            }
        }
        #endregion
        #endregion

        #region FacAccounting
        #region Fields
        private int _facaccid;
        private int _gciatypeid;
        private string _gciatypename;
        private string _accdeuid;
        private string _accdeuname;
        private string _accacrid;
        private string _accacrname;
        #endregion

        #region Properties
        public int FacAccID
        {
            get { return _facaccid; }
            set { _facaccid = value; RaisePropertyChanged("FacAccID"); }
        }
        public bool FacAccRO { get; set; }
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string GciaTypeName
        {
            get { return _gciatypename; }
            set { _gciatypename = value; RaisePropertyChanged("GciaTypeName"); }
        }
        public string AccDeuID
        {
            get { return _accdeuid; }
            set { _accdeuid = value; RaisePropertyChanged("AccDeuID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string AccDeuName
        {
            get { return _accdeuname; }
            set { _accdeuname = value; RaisePropertyChanged("AccDeuName"); }
        }
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string AccAcrName
        {
            get { return _accacrname; }
            set { _accacrname = value; RaisePropertyChanged("AccAcrName"); }
        }
        #endregion
        #endregion

        #region Validation Unique
        public int FacTypeID
        {
            get { return _factypeid; }
            set
            {
                _factypeid = value;
                RaisePropertyChanged("FacTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return FacTypeID.ToString() + "*" +
                    PayTypeID.ToString() + "*" + PayMethID.ToString() + "*" +
                    DaysDue.ToString() + "*" + DiscDue.ToString() + "*" + DaysVal.ToString() + "*" +
                    DaysFin.ToString() + "*" + DiscFin.ToString() + "*" + FDiscount.ToString() + "*" +
                    Discount1.ToString() + "*" + Discount2.ToString() + "*" + DiscountG.ToString() + "*" +
                    GciaTypeID.ToString() + "*" + AccDeuID.ToString() + "*" + AccAcrID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "FacTypeID":
                    if (FacTypeID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE FACTURACION";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
