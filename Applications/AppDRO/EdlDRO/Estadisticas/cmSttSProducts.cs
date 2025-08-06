using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Estadisticas
{
    #region rfSProducts
    public class rfSProducts : Edl256.cmReps
    {
        #region Fields
        private int _customerid;
        private int _invtypeid;
        private int _spersonid;
        private int _custtypeid;
        private int _provinceid;
        private int _groupcustid;
        private int _productid;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupprodid;
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set
            {
                _customerid = value;
                RaisePropertyChanged("CustomerID");
                IsParamsChanged = true;
            }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set
            {
                _invtypeid = value;
                RaisePropertyChanged("InvTypeID");
                IsParamsChanged = true;
            }
        }
        public int SPersonID
        {
            get { return _spersonid; }
            set
            {
                _spersonid = value;
                RaisePropertyChanged("SPersonID");
                IsParamsChanged = true;
            }
        }
        public int CustTypeID
        {
            get { return _custtypeid; }
            set
            {
                _custtypeid = value;
                RaisePropertyChanged("CustTypeID");
                IsParamsChanged = true;
            }
        }
        public int ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                IsParamsChanged = true;
            }
        }
        public int GroupCustID
        {
            get { return _groupcustid; }
            set
            {
                _groupcustid = value;
                RaisePropertyChanged("GroupCustID");
                IsParamsChanged = true;
            }
        }
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value;
                RaisePropertyChanged("ProductID");
                IsParamsChanged = true;
            }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set
            {
                _laboratoryid = value;
                RaisePropertyChanged("LaboratoryID");
                IsParamsChanged = true;
            }
        }
        public int DrugID
        {
            get { return _drugid; }
            set
            {
                _drugid = value;
                RaisePropertyChanged("DrugID");
                IsParamsChanged = true;
            }
        }
        public int PTypeID
        {
            get { return _ptypeid; }
            set
            {
                _ptypeid = value;
                RaisePropertyChanged("PTypeID");
                IsParamsChanged = true;
            }
        }
        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                IsParamsChanged = true;
            }
        }
        public int GroupProdID
        {
            get { return _groupprodid; }
            set
            {
                _groupprodid = value;
                RaisePropertyChanged("GroupProdID");
                IsParamsChanged = true;
            }
        }
        #endregion

        public List<rpSProductsSum> SttSum = new List<rpSProductsSum>();
        public List<rpSProductsMen> SttMen = new List<rpSProductsMen>();
        public List<rpSProductsWek> SttWek = new List<rpSProductsWek>();
        public List<rpSProductsWed> SttWed = new List<rpSProductsWed>();
        public List<rpSProductsDay> SttDay = new List<rpSProductsDay>();
    }
    #endregion

    #region rpSProductsSum
    public class rpSProductsSum : EdlERP.Estadisticas.rpSttSum
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string PTypeName { get; set; }
        public string HTypeName { get; set; }
    }
    #endregion

    #region rpSProductsMen
    public class rpSProductsMen : EdlERP.Estadisticas.rpSttMen
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string PTypeName { get; set; }
        public string HTypeName { get; set; }
    }
    #endregion

    #region rpSProductsWek
    public class rpSProductsWek : EdlERP.Estadisticas.rpSttWek
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string PTypeName { get; set; }
        public string HTypeName { get; set; }
    }
    #endregion

    #region rpSProductsWed
    public class rpSProductsWed : EdlERP.Estadisticas.rpSttWed
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string PTypeName { get; set; }
        public string HTypeName { get; set; }
    }
    #endregion

    #region rpSProductsDay
    public class rpSProductsDay : EdlERP.Estadisticas.rpSttDay
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string PTypeName { get; set; }
        public string HTypeName { get; set; }
    }
    #endregion
}
