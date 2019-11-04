using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Estadisticas
{
    #region rfDeudores
    public class rfDeudores : Edl256.cmReps
    {
        #region Fields
        private int _customerid;
        private int _invtypeid;
        private int _spersonid;
        private int _custtypeid;
        private int _provinceid;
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
        #endregion

        public List<EdlERP.Estadisticas.rpDeudoresSum> SttSum = new List<rpDeudoresSum>();
        public List<EdlERP.Estadisticas.rpDeudoresMen> SttMen = new List<rpDeudoresMen>();
        public List<EdlERP.Estadisticas.rpDeudoresWek> SttWek = new List<rpDeudoresWek>();
        public List<EdlERP.Estadisticas.rpDeudoresWed> SttWed = new List<rpDeudoresWed>();
        public List<EdlERP.Estadisticas.rpDeudoresDay> SttDay = new List<rpDeudoresDay>();
    }
    #endregion

    #region rpDeudoresSum
    public class rpDeudoresSum : rpSttSum
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpDeudoresMen
    public class rpDeudoresMen : rpSttMen
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpDeudoresWek
    public class rpDeudoresWek : rpSttWek
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpDeudoresWed
    public class rpDeudoresWed : rpSttWed
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region rpDeudoresDay
    public class rpDeudoresDay : rpSttDay
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string InvTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion
}
