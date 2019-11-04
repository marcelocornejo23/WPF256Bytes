using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Estadisticas
{
    #region rfAcreedores
    public class rfAcreedores : Edl256.cmReps
    {
        #region Fields
        private int _suplierid;
        private int _invtypeid;
        private int _supptypeid;
        private int _provinceid;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _suplierid; }
            set
            {
                _suplierid = value;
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
        #endregion

        public List<EdlERP.Estadisticas.rpAcreedoresSum> SttSum = new List<rpAcreedoresSum>();
        public List<EdlERP.Estadisticas.rpAcreedoresMen> SttMen = new List<rpAcreedoresMen>();
        public List<EdlERP.Estadisticas.rpAcreedoresWek> SttWek = new List<rpAcreedoresWek>();
        public List<EdlERP.Estadisticas.rpAcreedoresWed> SttWed = new List<rpAcreedoresWed>();
        public List<EdlERP.Estadisticas.rpAcreedoresDay> SttDay = new List<rpAcreedoresDay>();
    }
    #endregion

    #region rpAcreedoresSum
    public class rpAcreedoresSum : rpSttSum
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpAcreedoresMen
    public class rpAcreedoresMen : rpSttMen
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpAcreedoresWek
    public class rpAcreedoresWek : rpSttWek
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpAcreedoresWed
    public class rpAcreedoresWed : rpSttWed
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpAcreedoresDay
    public class rpAcreedoresDay : rpSttDay
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion
}
