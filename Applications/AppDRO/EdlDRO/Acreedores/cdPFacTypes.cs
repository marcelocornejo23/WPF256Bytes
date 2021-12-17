using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Acreedores
{
    public class cmFacTypesEnt : EdlERP.Acreedores.cmFacTypesEnt
    {
        #region Properties
        public int StockID { get; set; }
        public int TemplateID { get; set; }
        public int DecPrice { get; set; }
        public bool PriceUnit { get; set; }
        #endregion

        #region FacCommercials
        public decimal Discount3 { get; set; }
        public decimal Discount4 { get; set; }
        #endregion
    }

    public class cdFacType : EdlERP.Acreedores.cmFacType
    {
        #region Properties
        private int _stockid;
        private int _templateid;
        private int _decprice;
        private bool? _priceunit;

        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool? PriceUnit
        {
            get { return _priceunit; }
            set { _priceunit = value; RaisePropertyChanged("PriceUnit"); }
        }
        #endregion

        #region FacCommercials
        private decimal _discount3;
        private decimal _discount4;
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3"); }
        }
        public decimal Discount4
        {
            get { return _discount4; }
            set { _discount4 = value; RaisePropertyChanged("Discount4"); }
        }
        #endregion
    }

    #region enFacTypeMod
    public class enFacTypeMod : EdlERP.Acreedores.enFacTypeMod
    {
        public int StockID;
        public int TemplateID;
        public int DecPrice;
        public bool PriceUnit;

        #region FacCommercials
        public decimal Discount3;
        public decimal Discount4;
        #endregion
    }
    #endregion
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
            set { _description = value;  RaisePropertyChanged("Description"); }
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
                    GciaTypeID.ToString() + "*" + AccDeuID.ToString() + "*" + AccAcrID.ToString() + "*" +
                    Discount3.ToString() + "*" + Discount4.ToString() + "*";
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

        #region DROProperties
        private int _stockid;
        private int _templateid;
        private int _decprice;
        private bool _priceunit;

        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool PriceUnit
        {
            get { return _priceunit; }
            set { _priceunit = value; RaisePropertyChanged("PriceUnit"); }
        }
        #endregion

        #region DROFacCommercials
        private decimal _discount3;
        private decimal _discount4;
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal Discount4
        {
            get { return _discount4; }
            set { _discount4 = value; RaisePropertyChanged("Discount4");
                RaisePropertyChanged("UniqueID");
            }
        }
        #endregion
    }
}
