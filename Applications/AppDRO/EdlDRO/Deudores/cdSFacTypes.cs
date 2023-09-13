using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Deudores
{
    public class cmFacTypesEnt : EdlERP.Deudores.cmFacTypesEnt
    {
        #region Properties
        public int StockID { get; set; }
        public int CustInvID { get; set; }
        public int CustPayID { get; set; }
        public int TemplateID { get; set; }
        public int DecPrice { get; set; }
        public bool PriceUnit { get; set; }
        public int FixPrice { get; set; }
        public int PurTypeID { get; set; }
        #endregion

        #region FacCommercials
        public decimal Discount3 { get; set; }
        public decimal Discount4 { get; set; }
        public int PListID { get; set; }
        public decimal PerUtiMin { get; set; }
        public decimal PerUtiSug { get; set; }
        #endregion

        #region FacDocuments
        public int RemCopies { get; set; }
        public int RemCopDif { get; set; }
        public bool FinPrice { get; set; }
        public int DocFormID { get; set; }
        #endregion
    }

    public class cdFacType : EdlERP.Deudores.cmFacType
    {
        #region Properties
        private int _stockid;
        private int _custinvid;
        private int _custpayid;
        private int _templateid;
        private int _decprice;
        private bool? _priceunit;
        private int _fixprice;
        private int _purtypeid;
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int CustInvID
        {
            get { return _custinvid; }
            set { _custinvid = value; RaisePropertyChanged("CustInvID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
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
        public int FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public int PurTypeID
        {
            get { return _purtypeid; }
            set { _purtypeid = value; RaisePropertyChanged("PurTypeID"); }
        }
        #endregion

        #region FacCommercials
        private decimal _discount3;
        private decimal _discount4;
        private int _plistid;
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
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        #endregion

        #region FacDocuments
        private int _remcopies;
        private int _remcopdif;
        private bool? _finprice;
        private int _docformid;
        public int RemCopies
        {
            get { return _remcopies; }
            set { _remcopies = value; RaisePropertyChanged("RemCopies"); }
        }
        public int RemCopDif
        {
            get { return _remcopdif; }
            set { _remcopdif = value; RaisePropertyChanged("RemCopDif"); }
        }
        public bool? FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }
        public int DocFormID
        {
            get { return _docformid; }
            set { _docformid = value; RaisePropertyChanged("DocFormID"); }
        }
        #endregion
    }

    #region cdFacTypeMod
    public class enFacTypeMod : EdlERP.Deudores.enFacTypeMod
    {
        public int StockID;
        public int TemplateID;
        public int DecPrice;
        public bool PriceUnit;
        public int CustInvID;
        public int CustPayID;
        public int FixPrice;
        public int PurTypeID;

        #region FacCommercials
        public int PListID;
        public decimal Discount3;
        public decimal Discount4;
        #endregion

        #region FacDocuments
        public int RemCopies;
        public int RemCopDif;
        public bool FinPrice;
        public int DocFormID;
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
            set { _discdue = value; RaisePropertyChanged("DiscDue"); }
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
        private int _conceptoid;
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
        public int ConceptoID
        {
            get { return _conceptoid; }
            set { _conceptoid = value; RaisePropertyChanged("ConceptoID");
                RaisePropertyChanged("UniqueID");
            }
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

        #region FacDocuments
        #region Fields
        private int _facdocid;
        private int _doctypeid;
        private int _invcopies;
        private int _invcopdif;
        private string _notedoc;
        #endregion

        #region Properties
        public int FacDocID
        {
            get { return _facdocid; }
            set { _facdocid = value; RaisePropertyChanged("FacDocID"); }
        }
        public bool FacDocRO { get; set; }
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int InvCopDif
        {
            get { return _invcopdif; }
            set { _invcopdif = value; RaisePropertyChanged("InvCopDif");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        #endregion
        #endregion

        #region FacCommission
        #region Fields
        private int _facsalid;
        private int _spersonid;
        private decimal _persale;
        private decimal _perpaid;
        #endregion

        #region Properties
        public int FacSalID
        {
            get { return _facsalid; }
            set { _facsalid = value; RaisePropertyChanged("FacSalID"); }
        }
        public bool FacSalRO { get; set; }
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal PerSale
        {
            get { return _persale; }
            set { _persale = value; RaisePropertyChanged("PerSale");
                RaisePropertyChanged("UniqueID");
            }
        }
        public decimal PerPaid
        {
            get { return _perpaid; }
            set { _perpaid = value; RaisePropertyChanged("PerPaid");
                RaisePropertyChanged("UniqueID");
            }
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
                    ConceptoID.ToString() + "*" + AccDeuID.ToString() + "*" + AccAcrID.ToString() + "*" +
                    DocTypeID.ToString() + "*" + InvCopies.ToString() + "*" + InvCopDif.ToString() + "*" +
                    SPersonID.ToString() + "*" + PerSale.ToString() + "*" + PerPaid.ToString() + "*" +
                    Discount3.ToString() + "*" + Discount4.ToString() + "*" + PListID.ToString() + "*" +
                    RemCopies.ToString() + "*" + RemCopDif.ToString() + "*" + FinPrice.ToString() + "*";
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
        private int _custinvid;
        private int _custpayid;
        private int _templateid;
        private int _decprice;
        private bool _priceunit;
        private int _fixprice;
        private int _purtypeid;
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int CustInvID
        {
            get { return _custinvid; }
            set { _custinvid = value; RaisePropertyChanged("CustInvID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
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
        public int FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public int PurTypeID
        {
            get { return _purtypeid; }
            set { _purtypeid = value; RaisePropertyChanged("PurTypeID"); }
        }
        #endregion

        #region DROFacCommercials
        private decimal _discount3;
        private decimal _discount4;
        private int _plistid;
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
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        #endregion

        #region DROFacDocuments
        private int _remcopies;
        private int _remcopdif;
        private bool _finprice;
        private int _docformid;
        public int RemCopies
        {
            get { return _remcopies; }
            set { _remcopies = value; RaisePropertyChanged("RemCopies"); }
        }
        public int RemCopDif
        {
            get { return _remcopdif; }
            set { _remcopdif = value; RaisePropertyChanged("RemCopDif"); }
        }
        public bool FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }
        public int DocFormID
        {
            get { return _docformid; }
            set { _docformid = value; RaisePropertyChanged("DocFormID"); }
        }
        #endregion
    }

    #region enFacTypesEntCommercials
    public class enFacTypesEntCommercials : EdlERP.enFacTypesEntCommercials
    {
        public int PListID { get; set; }
    }
    #endregion
}
