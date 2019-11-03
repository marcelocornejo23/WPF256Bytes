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
        public int CustomerID { get; set; }
        public int InvTypeID { get; set; }
        public int GroupID { get; set; }
        public int CustTypeID { get; set; }
        public int SPersonID { get; set; }
        public int ProvinceID { get; set; }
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
