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
        public bool UniPrice { get; set; }
        public int FixPrice { get; set; }
        public int PurTypeID { get; set; }
        #endregion

        #region FacCommercials
        public decimal Discount3 { get; set; }
        public decimal Discount4 { get; set; }
        public int PListID { get; set; }
        #endregion

        #region FacDocuments
        public int RemCopies { get; set; }
        public int RemCopDif { get; set; }
        public bool FinPrice { get; set; }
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
        private bool _uniprice;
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
        public bool UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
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
        private bool _finprice;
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
        #endregion
    }

    public class dgFacTypesEnt : EdlERP.Deudores.dgFacTypesEnt
    {
        #region Properties
        private int _stockid;
        private int _custinvid;
        private int _custpayid;
        private int _templateid;
        private int _decprice;
        private bool _uniprice;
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
        public bool UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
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
        private bool _finprice;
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
        #endregion
    }

    #region enFacTypesEntCommercials
    public class enFacTypesEntCommercials : EdlERP.enFacTypesEntCommercials
    {
        public int PListID { get; set; }
    }
    #endregion
}
