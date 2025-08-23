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
    public class brRepPProducts
    {
        #region RepSttSum
        public async Task<List<EdlDRO.Estadisticas.rpPProductsSum>> RepSttSum(int Report, int STypes,
            int SupplierID, int InvTypeID, 
            int GroupSuppID, int SuppTypeID, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpPProductsSum> oCollection = new List<EdlDRO.Estadisticas.rpPProductsSum>();
            try
            {
                DalDRO.Estadisticas.daPProducts oDal = new DalDRO.Estadisticas.daPProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    SupplierID, InvTypeID, 
                    GroupSuppID, SuppTypeID, 
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpPProductsSum oEntity = new EdlDRO.Estadisticas.rpPProductsSum();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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
        public async Task<List<EdlDRO.Estadisticas.rpPProductsMen>> RepSttMen(int Report, int STypes,
            int SupplierID, int InvTypeID, 
            int GroupSuppID, int SuppTypeID, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpPProductsMen> oCollection = new List<EdlDRO.Estadisticas.rpPProductsMen>();
            try
            {
                DalDRO.Estadisticas.daPProducts oDal = new DalDRO.Estadisticas.daPProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    SupplierID, InvTypeID, 
                    GroupSuppID, SuppTypeID, 
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpPProductsMen oEntity = new EdlDRO.Estadisticas.rpPProductsMen();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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
        public async Task<List<EdlDRO.Estadisticas.rpPProductsWek>> RepSttWek(int Report, int STypes,
            int SupplierID, int InvTypeID, 
            int GroupSuppID, int SuppTypeID, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpPProductsWek> oCollection = new List<EdlDRO.Estadisticas.rpPProductsWek>();
            try
            {
                DalDRO.Estadisticas.daPProducts oDal = new DalDRO.Estadisticas.daPProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    SupplierID, InvTypeID, 
                    GroupSuppID, SuppTypeID, 
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpPProductsWek oEntity = new EdlDRO.Estadisticas.rpPProductsWek();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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
        public async Task<List<EdlDRO.Estadisticas.rpPProductsWed>> RepSttWed(int Report, int STypes,
            int SupplierID, int InvTypeID, 
            int GroupSuppID, int SuppTypeID, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpPProductsWed> oCollection = new List<EdlDRO.Estadisticas.rpPProductsWed>();
            try
            {
                DalDRO.Estadisticas.daPProducts oDal = new DalDRO.Estadisticas.daPProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    SupplierID, InvTypeID, 
                    GroupSuppID, SuppTypeID, 
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpPProductsWed oEntity = new EdlDRO.Estadisticas.rpPProductsWed();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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
        public async Task<List<EdlDRO.Estadisticas.rpPProductsDay>> RepSttDay(int Report, int STypes,
            int SupplierID, int InvTypeID, 
            int GroupSuppID, int SuppTypeID, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlDRO.Estadisticas.rpPProductsDay> oCollection = new List<EdlDRO.Estadisticas.rpPProductsDay>();
            try
            {
                DalDRO.Estadisticas.daPProducts oDal = new DalDRO.Estadisticas.daPProducts();
                DataTable dt = await oDal.RepData(Report, STypes,
                    SupplierID, InvTypeID, 
                    GroupSuppID, SuppTypeID, 
                    ProductID, LaboratoryID, DrugID,
                    PTypeID, HTypeID, GroupProdID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Estadisticas.rpPProductsDay oEntity = new EdlDRO.Estadisticas.rpPProductsDay();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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
