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
    public class dgProductPricesCust : Edl256.dgRow
    {
        #region Fields Producto
        public bool ValidList;
        public int Decimals = 2;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _laboratoryname;
        private string _drugname;
        private string _ptypename;
        #endregion

        #region Fields Similar
        private int _htypeid;
        private int _drugid;
        private int _dosageid;
        private int _munitid;
        private string _power;
        private bool _priceunq;
        private int _units;
        #endregion

        #region Fields Precio
        private int _invtypeid;
        private string _invtypename;
        private int _customerid;
        private string _customername;
        private decimal _cost;
        private decimal _utiprice;
        private decimal _uprice;
        private DateTime _upricedate;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _price;
        private decimal _priceuni;
        private decimal _ptope;
        #endregion

        #region Properties Productos
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value; RaisePropertyChanged("ProductID");
                RaisePropertyChanged("UniqueID");
                RaisePropertyChanged("Similar");
            }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string ProdDesc
        {
            get
            {
                return (!String.IsNullOrEmpty(_productname) ? _productname.Trim() : "") +
                    (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
            }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        #endregion

        #region Properties Similar
        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("SaleType");
                RaisePropertyChanged("Similar");
            }
        }
        public int DrugID
        {
            get { return _drugid; }
            set
            {
                _drugid = value; RaisePropertyChanged("DrugID");
                RaisePropertyChanged("Similar");
            }
        }
        public int DosageID
        {
            get { return _dosageid; }
            set
            {
                _dosageid = value; RaisePropertyChanged("DosageID");
                RaisePropertyChanged("Similar");
            }
        }
        public int MUnitID
        {
            get { return _munitid; }
            set
            {
                _munitid = value; RaisePropertyChanged("MUnitID");
                RaisePropertyChanged("Similar");
            }
        }
        public string Power
        {
            get { return _power; }
            set
            {
                _power = value; RaisePropertyChanged("Power");
                RaisePropertyChanged("Similar");
            }
        }
        public bool PriceUnq
        {
            get { return _priceunq; }
            set
            {
                _priceunq = value; RaisePropertyChanged("PriceUnq");
                RaisePropertyChanged("Similar");
            }
        }

        //este campo tiene el mismo valor en todos los productos
        //hospitalarios o institucionales que contienen la misma
        //droga, forma farmaceutica, potencia y medida
        //sus costos y precios deben ser iguales salvo que la 
        //excepcion priceunq indique lo contrario
        public string Similar
        {
            get
            {
                if (HTypeID == 1 || PriceUnq)
                    return ProductID.ToString();
                else
                    return DrugID.ToString() + "*" +
                        DosageID.ToString() + "*" +
                        MUnitID.ToString() + "*" +
                        Power;
            }
        }
        public string SaleType
        {
            get
            {
                string RetVal = "";
                switch (_htypeid)
                {
                    case 1:
                        RetVal = "E";
                        break;
                    case 2:
                        RetVal = "H";
                        break;
                    case 3:
                        RetVal = "I";
                        break;
                }
                return RetVal;
            }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        #endregion

        #region Properties Precio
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
        public decimal Cost
        {
            get { return _cost; }
            set { _cost = value; RaisePropertyChanged("Cost"); }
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
        public decimal PTope
        {
            get { return _ptope; }
            set { _ptope = value; RaisePropertyChanged("PTope"); }
        }
        public decimal UtiPrice
        {
            get { return _utiprice; }
            set { _utiprice = value; RaisePropertyChanged("UtiPrice"); }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set { _disc1 = value; RaisePropertyChanged("Disc1"); }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set { _disc2 = value; RaisePropertyChanged("Disc2"); }
        }
        public decimal Price
        {
            get { return _price; }
            set { _price = value; RaisePropertyChanged("Price"); }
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

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgProductPricesCust item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgProductPricesCust itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    itep.Disc1 = item.Disc1;
                    itep.Disc2 = item.Disc2;
                    itep.Price = itep.UPrice - Math.Round(itep.UPrice * itep.Disc1 / 100, itep.Decimals) -
                        Math.Round((itep.UPrice - Math.Round(itep.UPrice * itep.Disc1 / 100, 2)) * itep.Disc2 / 100, itep.Decimals);
                    itep.PriceUni = Math.Round(itep.Price / itep.Units, itep.Decimals);
                    itep.UtiPrice = itep.Cost > 0 ? 100 + (itep.Price * 100 / itep.Cost) : 0;
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
