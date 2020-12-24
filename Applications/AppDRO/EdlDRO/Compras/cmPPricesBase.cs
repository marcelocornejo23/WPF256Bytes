using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region cmPricesBase
    public class cmPricesBase : Edl256.cmBaseINPC
    {
        private int _laboratoryid;
        private string _laboratoryname;
        private int _ptypeid;
        private string _ptypename;
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
    }
    #endregion

    #region dgPricesBaseProduct
    public class dgPricesBaseProduct : EdlDRO.dgProductDetail
    {
        private int _units;
        private DateTime _upricedate;
        private decimal _uprice;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discount3;
        private decimal _pricepur;
        private decimal _peradjust;
        private decimal _costbas;
        private decimal _costuni;
        private string _labnote;
        private bool _discontinued;
        private bool _templack;

        #region Properties
        public override void UpdateProductID()
        {
            RaisePropertyChanged("UniqueID");
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public decimal UPrice
        {
            get { return _uprice; }
            set { _uprice = value; RaisePropertyChanged("UPrice"); }
        }
        public DateTime UPriceDate
        {
            get { return _upricedate; }
            set { _upricedate = value; RaisePropertyChanged("UPriceDate"); }
        }
        public decimal PricePur
        {
            get { return _pricepur; }
            set { _pricepur = value; RaisePropertyChanged("PricePur"); }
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
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3"); }
        }
        public decimal CostBas
        {
            get { return _costbas; }
            set { _costbas = value; RaisePropertyChanged("CostBas"); }
        }
        public decimal CostUni
        {
            get { return _costuni; }
            set { _costuni = value; RaisePropertyChanged("CostUni"); }
        }
        public decimal PerAdjust
        {
            get { return _peradjust; }
            set { _peradjust = value; RaisePropertyChanged("PerAdjust"); }
        }
        public string LabNote
        {
            get { return _labnote; }
            set { _labnote = value; RaisePropertyChanged("LabNote"); }
        }
        public bool Discountinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued"); }
        }
        public bool TempLack
        {
            get { return _templack; }
            set { _templack = value; RaisePropertyChanged("TempLack"); }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                //if (Item != 0)
                //{
                //    if (ProductID == 0)
                //        retval = "red";
                //    else
                //    {
                //        if (LabProdID == 0)
                //        {
                //            retval = "green";
                //        }
                //    }
                //}
                return retval;
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmRegsPricesBase
    public class cmRegsPricesBase : cmPricesBase
    {
        public Edl256.FullObservableCollection<dgPricesBaseProduct> Products = new Edl256.FullObservableCollection<dgPricesBaseProduct>();

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
