using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Estadisticas
{
    #region rfPProducts
    public class rfPProducts : Edl256.cmReps
    {
        #region Fields
        private int _supplierid;
        private int _invtypeid;
        private int _supptypeid;
        private int _groupsuppid;
        private int _productid;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupprodid;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set
            {
                _supplierid = value;
                RaisePropertyChanged("SupplierID");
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
        public int SuppTypeID
        {
            get { return _supptypeid; }
            set
            {
                _supptypeid = value;
                RaisePropertyChanged("SuppTypeID");
                IsParamsChanged = true;
            }
        }
        public int GroupSuppID
        {
            get { return _groupsuppid; }
            set
            {
                _groupsuppid = value;
                RaisePropertyChanged("GroupSuppID");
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

        public List<rpPProductsSum> SttSum = new List<rpPProductsSum>();
        public List<rpPProductsMen> SttMen = new List<rpPProductsMen>();
        public List<rpPProductsWek> SttWek = new List<rpPProductsWek>();
        public List<rpPProductsWed> SttWed = new List<rpPProductsWed>();
        public List<rpPProductsDay> SttDay = new List<rpPProductsDay>();
    }
    #endregion

    #region rpPProductsSum
    public class rpPProductsSum : EdlERP.Estadisticas.rpSttSum
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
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

    #region rpPProductsMen
    public class rpPProductsMen : EdlERP.Estadisticas.rpSttMen
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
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

    #region rpPProductsWek
    public class rpPProductsWek : EdlERP.Estadisticas.rpSttWek
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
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

    #region rpPProductsWed
    public class rpPProductsWed : EdlERP.Estadisticas.rpSttWed
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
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

    #region rpPProductsDay
    public class rpPProductsDay : EdlERP.Estadisticas.rpSttDay
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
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
