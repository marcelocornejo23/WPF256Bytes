using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlDRO.Estadisticas
{
    public class brRepSProducts
    {
        #region GetProdClips
        public List<EdlDRO.enProduct> GetProdClips(int LaboratoryID, string SearchText, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.Estadisticas.daSProducts oDal = new DalDRO.Estadisticas.daSProducts();
                DataTable dt = oDal.GetProdClips(LaboratoryID, SearchText, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Active = true;
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region RepSttSum
        public async Task<List<EdlDRO.Estadisticas.rpSProductsSum>> RepSttSum(int Report, int STypes,
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpSProductsSum> oCollection = new List<EdlDRO.Estadisticas.rpSProductsSum>();
            try
            {
                DalDRO.Estadisticas.daSProducts oDal = new DalDRO.Estadisticas.daSProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    CustomerID, InvTypeID, SPersonID,
                    GroupCustID, CustTypeID, ProvinceID, 
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpSProductsSum oEntity = new EdlDRO.Estadisticas.rpSProductsSum();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.TOT = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.TCOST = Bdl256.fnHelper.ConvertToDecimal(dr["TCOST"]);
                    oEntity.TVTAS = Bdl256.fnHelper.ConvertToDecimal(dr["TVTAS"]);
                    oEntity.TRENT = Bdl256.fnHelper.ConvertToDecimal(dr["TRENT"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepSttMen
        public async Task<List<EdlDRO.Estadisticas.rpSProductsMen>> RepSttMen(int Report, int STypes,
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpSProductsMen> oCollection = new List<EdlDRO.Estadisticas.rpSProductsMen>();
            try
            {
                DalDRO.Estadisticas.daSProducts oDal = new DalDRO.Estadisticas.daSProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    CustomerID, InvTypeID, SPersonID,
                    GroupCustID, CustTypeID, ProvinceID,
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpSProductsMen oEntity = new EdlDRO.Estadisticas.rpSProductsMen();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.YeaNum = Bdl256.fnHelper.ConvertToInt32(dr["YeaNum"]);
                    oEntity.ENE = Bdl256.fnHelper.ConvertToDecimal(dr["ENE"]);
                    oEntity.FEB = Bdl256.fnHelper.ConvertToDecimal(dr["FEB"]);
                    oEntity.MAR = Bdl256.fnHelper.ConvertToDecimal(dr["MAR"]);
                    oEntity.ABR = Bdl256.fnHelper.ConvertToDecimal(dr["ABR"]);
                    oEntity.MAY = Bdl256.fnHelper.ConvertToDecimal(dr["MAY"]);
                    oEntity.JUN = Bdl256.fnHelper.ConvertToDecimal(dr["JUN"]);
                    oEntity.JUL = Bdl256.fnHelper.ConvertToDecimal(dr["JUL"]);
                    oEntity.AGO = Bdl256.fnHelper.ConvertToDecimal(dr["AGO"]);
                    oEntity.SEP = Bdl256.fnHelper.ConvertToDecimal(dr["SEP"]);
                    oEntity.OCT = Bdl256.fnHelper.ConvertToDecimal(dr["OCT"]);
                    oEntity.NOV = Bdl256.fnHelper.ConvertToDecimal(dr["NOV"]);
                    oEntity.DIC = Bdl256.fnHelper.ConvertToDecimal(dr["DIC"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepSttWek
        public async Task<List<EdlDRO.Estadisticas.rpSProductsWek>> RepSttWek(int Report, int STypes,
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpSProductsWek> oCollection = new List<EdlDRO.Estadisticas.rpSProductsWek>();
            try
            {
                DalDRO.Estadisticas.daSProducts oDal = new DalDRO.Estadisticas.daSProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    CustomerID, InvTypeID, SPersonID,
                    GroupCustID, CustTypeID, ProvinceID,
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpSProductsWek oEntity = new EdlDRO.Estadisticas.rpSProductsWek();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.YeaNum = Bdl256.fnHelper.ConvertToInt32(dr["YeaNum"]);
                    oEntity.MesNum = Bdl256.fnHelper.ConvertToInt32(dr["MesNum"]);
                    oEntity.S01 = Bdl256.fnHelper.ConvertToDecimal(dr["S01"]);
                    oEntity.S02 = Bdl256.fnHelper.ConvertToDecimal(dr["S02"]);
                    oEntity.S03 = Bdl256.fnHelper.ConvertToDecimal(dr["S03"]);
                    oEntity.S04 = Bdl256.fnHelper.ConvertToDecimal(dr["S04"]);
                    oEntity.S05 = Bdl256.fnHelper.ConvertToDecimal(dr["S05"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepSttWed
        public async Task<List<EdlDRO.Estadisticas.rpSProductsWed>> RepSttWed(int Report, int STypes,
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpSProductsWed> oCollection = new List<EdlDRO.Estadisticas.rpSProductsWed>();
            try
            {
                DalDRO.Estadisticas.daSProducts oDal = new DalDRO.Estadisticas.daSProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    CustomerID, InvTypeID, SPersonID,
                    GroupCustID, CustTypeID, ProvinceID,
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpSProductsWed oEntity = new EdlDRO.Estadisticas.rpSProductsWed();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.YeaNum= Bdl256.fnHelper.ConvertToInt32(dr["YeaNum"]);
                    oEntity.MesNum = Bdl256.fnHelper.ConvertToInt32(dr["MesNum"]);
                    oEntity.SemNum = Bdl256.fnHelper.ConvertToInt32(dr["SemNum"]);
                    oEntity.LUN = Bdl256.fnHelper.ConvertToDecimal(dr["LUN"]);
                    oEntity.MAR = Bdl256.fnHelper.ConvertToDecimal(dr["MAR"]);
                    oEntity.MIE = Bdl256.fnHelper.ConvertToDecimal(dr["MIE"]);
                    oEntity.JUE = Bdl256.fnHelper.ConvertToDecimal(dr["JUE"]);
                    oEntity.VIE = Bdl256.fnHelper.ConvertToDecimal(dr["VIE"]);
                    oEntity.SAB = Bdl256.fnHelper.ConvertToDecimal(dr["SAB"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepSttDay
        public async Task<List<EdlDRO.Estadisticas.rpSProductsDay>> RepSttDay(int Report, int STypes,
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpSProductsDay> oCollection = new List<EdlDRO.Estadisticas.rpSProductsDay>();
            try
            {
                DalDRO.Estadisticas.daSProducts oDal = new DalDRO.Estadisticas.daSProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    CustomerID, InvTypeID, SPersonID,
                    GroupCustID, CustTypeID, ProvinceID,
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpSProductsDay oEntity = new EdlDRO.Estadisticas.rpSProductsDay();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.YeaNum = Bdl256.fnHelper.ConvertToInt32(dr["YeaNum"]);
                    oEntity.MesNum = Bdl256.fnHelper.ConvertToInt32(dr["MesNum"]);
                    oEntity.D01 = Bdl256.fnHelper.ConvertToDecimal(dr["D01"]);
                    oEntity.D02 = Bdl256.fnHelper.ConvertToDecimal(dr["D02"]);
                    oEntity.D03 = Bdl256.fnHelper.ConvertToDecimal(dr["D03"]);
                    oEntity.D04 = Bdl256.fnHelper.ConvertToDecimal(dr["D04"]);
                    oEntity.D05 = Bdl256.fnHelper.ConvertToDecimal(dr["D05"]);
                    oEntity.D06 = Bdl256.fnHelper.ConvertToDecimal(dr["D06"]);
                    oEntity.D07 = Bdl256.fnHelper.ConvertToDecimal(dr["D07"]);
                    oEntity.D08 = Bdl256.fnHelper.ConvertToDecimal(dr["D08"]);
                    oEntity.D09 = Bdl256.fnHelper.ConvertToDecimal(dr["D09"]);
                    oEntity.D10 = Bdl256.fnHelper.ConvertToDecimal(dr["D10"]);
                    oEntity.D11 = Bdl256.fnHelper.ConvertToDecimal(dr["D11"]);
                    oEntity.D12 = Bdl256.fnHelper.ConvertToDecimal(dr["D12"]);
                    oEntity.D13 = Bdl256.fnHelper.ConvertToDecimal(dr["D13"]);
                    oEntity.D14 = Bdl256.fnHelper.ConvertToDecimal(dr["D14"]);
                    oEntity.D15 = Bdl256.fnHelper.ConvertToDecimal(dr["D15"]);
                    oEntity.D16 = Bdl256.fnHelper.ConvertToDecimal(dr["D16"]);
                    oEntity.D17 = Bdl256.fnHelper.ConvertToDecimal(dr["D17"]);
                    oEntity.D18 = Bdl256.fnHelper.ConvertToDecimal(dr["D18"]);
                    oEntity.D19 = Bdl256.fnHelper.ConvertToDecimal(dr["D19"]);
                    oEntity.D20 = Bdl256.fnHelper.ConvertToDecimal(dr["D20"]);
                    oEntity.D21 = Bdl256.fnHelper.ConvertToDecimal(dr["D21"]);
                    oEntity.D22 = Bdl256.fnHelper.ConvertToDecimal(dr["D22"]);
                    oEntity.D23 = Bdl256.fnHelper.ConvertToDecimal(dr["D23"]);
                    oEntity.D24 = Bdl256.fnHelper.ConvertToDecimal(dr["D24"]);
                    oEntity.D25 = Bdl256.fnHelper.ConvertToDecimal(dr["D25"]);
                    oEntity.D26 = Bdl256.fnHelper.ConvertToDecimal(dr["D26"]);
                    oEntity.D27 = Bdl256.fnHelper.ConvertToDecimal(dr["D27"]);
                    oEntity.D28 = Bdl256.fnHelper.ConvertToDecimal(dr["D28"]);
                    oEntity.D29 = Bdl256.fnHelper.ConvertToDecimal(dr["D29"]);
                    oEntity.D30 = Bdl256.fnHelper.ConvertToDecimal(dr["D30"]);
                    oEntity.D31 = Bdl256.fnHelper.ConvertToDecimal(dr["D31"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
