using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region rgPricesCust
    public class rgPricesCust : Edl256.cmRegs
    {
        #region Fields
        private int _invtypeid;
        private int _customerid;
        private int _productid;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTpeID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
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

    #region dgProductPricesCust
    public class dgProductPricesCust : EdlDRO.dgProdPreDetail
    {
        public int Decimals = 2;

        #region Fields 
        private int _invtypeid;
        private string _invtypename;
        private int _customerid;
        private string _customername;
        private string _ptypename;
        private DateTime _upricedate;
        private decimal _utipricefin;
        private decimal _pricefin;
        private decimal _priceuni;
        private decimal _ptope;
        #endregion

        #region Properties 
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public string InvTypeName
        {
            get { return _invtypename; }
            set { _invtypename = value; RaisePropertyChanged("InvTypeName"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public DateTime UPriceDate
        {
            get { return _upricedate; }
            set { _upricedate = value; RaisePropertyChanged("UPriceDate"); }
        }
        public decimal UtiPriceFin
        {
            get { return _utipricefin; }
            set { _utipricefin = value; RaisePropertyChanged("UtiPriceFin"); }
        }
        public decimal PTope
        {
            get { return _ptope; }
            set { _ptope = value; RaisePropertyChanged("PTope"); }
        }
        public decimal PriceFin
        {
            get { return _pricefin; }
            set { _pricefin = value; RaisePropertyChanged("PriceFin"); }
        }
        public decimal PriceUni
        {
            get { return _priceuni; }
            set { _priceuni = value; RaisePropertyChanged("PriceUni"); }
        }
        #endregion

        public string Flag
        {
            get
            {
                string retval = "";
                return retval;
            }
        }

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return InvTypeID.ToString() + "*" + CustomerID.ToString() + "*" + ProductID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProductID":
                    if (ProductID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmRegPricesCust
    public class cmRegPricesCust : rgPricesCust
    {
        public Edl256.FullObservableCollection<dgProductPricesCust> Products = new Edl256.FullObservableCollection<dgProductPricesCust>();
        public Edl256.FullObservableCollection<dgProductPricesCust> ProdDels = new Edl256.FullObservableCollection<dgProductPricesCust>();

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgProductPricesCust item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgProductPricesCust itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    itep.Disc1 = item.Disc1;
                    itep.Disc2 = item.Disc2;
                    itep.PriceFin = itep.UnitPrice - Math.Round(itep.UnitPrice * itep.Disc1 / 100, itep.Decimals) -
                        Math.Round((itep.UnitPrice - Math.Round(itep.UnitPrice * itep.Disc1 / 100, 2)) * itep.Disc2 / 100, itep.Decimals);
                    itep.PriceUni = Math.Round(itep.PriceFin / itep.Units, itep.Decimals);
                    itep.UtiPriceFin = itep.UnitPCost > 0 ? 100 + (itep.Price * 100 / itep.UnitPCost) : 0;
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
            if (ProdDels != null) ProdDels.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            ProdDels.Add(Products[currIndex]);
            Products.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
