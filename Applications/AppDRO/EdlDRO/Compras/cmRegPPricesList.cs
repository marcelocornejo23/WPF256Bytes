using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region rgPricesList
    public class rgPricesList : Edl256.cmBaseINPC
    {
        #region Fields
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        #endregion

        #region Properties
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }
        public int HTypeID
        {
            get { return _htypeid; }
            set { _htypeid = value; RaisePropertyChanged("HTypeID"); }
        }
        public int GroupID
        {
            get { return _groupid; }
            set { _groupid = value; RaisePropertyChanged("GroupID"); }
        }
        #endregion
    }
    #endregion

    #region dgPricesListProduct
    public class dgPricesListProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private string _ptypename;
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
        #endregion

        #region Properties
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public override void UpdateProductID()
        {
            RaisePropertyChanged("UniqueID");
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

    #region cmRegPricesList
    public class cmRegPricesList : rgPricesList
    {
        public Edl256.FullObservableCollection<dgPricesListProduct> Products = new Edl256.FullObservableCollection<dgPricesListProduct>();

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
