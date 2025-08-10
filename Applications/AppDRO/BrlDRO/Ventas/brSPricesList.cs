using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brSPricesList
    {
        #region GetList
        public List<EdlDRO.enSPriceList> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.enSPriceList> oEntities = new List<EdlDRO.enSPriceList>();
            try
            {
                DalDRO.daSPriceList oDal = new DalDRO.daSPriceList();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enSPriceList oEntity = new EdlDRO.enSPriceList();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.PListTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PListTypeID"]);
                    oEntity.PListTypeName = dr["PListTypeName"].ToString().Trim();
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PerUtiAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiAdj"]);
                    oEntity.PerUtiMis = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMis"]);
                    oEntity.PerUtiMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMin"]);
                    oEntity.PerUtiSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiSug"]);
                    oEntity.DesctoTro = Bdl256.fnHelper.ConvertToDecimal(dr["DesctoTro"]);
                    oEntity.LOferID = Bdl256.fnHelper.ConvertToInt32(dr["LOferID"]);
                    oEntity.Codigo = Bdl256.fnHelper.ConvertToInt32(dr["Codigo"]);
                    oEntity.PerHosAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosAdj"]);
                    oEntity.PerHosMis = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosMis"]);
                    oEntity.PerHosMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosMin"]);
                    oEntity.PerHosSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosSug"]);
                    oEntity.DesctoHos = Bdl256.fnHelper.ConvertToDecimal(dr["DesctoHos"]);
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
    }

    public class brSPricesOfers
    {
        #region GetList
        public List<EdlDRO.enSPriceList> GetList(string UserLog)
        {
            List<EdlDRO.enSPriceList> oEntities = new List<EdlDRO.enSPriceList>();
            try
            {
                DalDRO.daSPriceOfers oDal = new DalDRO.daSPriceOfers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enSPriceList oEntity = new EdlDRO.enSPriceList();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.PListTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PListTypeID"]);
                    oEntity.PListTypeName = dr["PListTypeName"].ToString().Trim();
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PerUtiAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiAdj"]);
                    oEntity.PerUtiMis = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMis"]);
                    oEntity.PerUtiMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMin"]);
                    oEntity.PerUtiSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiSug"]);
                    oEntity.DesctoTro = Bdl256.fnHelper.ConvertToDecimal(dr["DesctoTro"]);
                    oEntity.Codigo = Bdl256.fnHelper.ConvertToInt32(dr["Codigo"]);
                    oEntity.PerHosAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosAdj"]);
                    oEntity.PerHosMis = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosMis"]);
                    oEntity.PerHosMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosMin"]);
                    oEntity.PerHosSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosSug"]);
                    oEntity.DesctoHos = Bdl256.fnHelper.ConvertToDecimal(dr["DesctoHos"]);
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
    }

    public class brPricesListCust
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string Filter, string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalDRO.daPricesListCust oDal = new DalDRO.daPricesListCust();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["PListID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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
    }
    public class brCrudSPricesList : Brl256.brINPC
    {
        public brCrudSPricesList()
        {
            _oDal = new DalDRO.daSPricesList();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmSPriceList oEntity = new EdlDRO.cmSPriceList();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.PListTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PListTypeID"]);
                    oEntity.PListTypeName = dr["PListTypeName"].ToString().Trim();
                    oEntity.BasListID = Bdl256.fnHelper.ConvertToInt32(dr["BasListID"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PerUtiMis = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMis"]);
                    oEntity.PerUtiMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMin"]);
                    oEntity.PerUtiSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiSug"]);
                    oEntity.PerUtiAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiAdj"]);
                    oEntity.DesctoTro = Bdl256.fnHelper.ConvertToDecimal(dr["DesctoTro"]);
                    oEntity.LOferID = Bdl256.fnHelper.ConvertToInt32(dr["LOferID"]);
                    oEntity.Codigo = Bdl256.fnHelper.ConvertToInt32(dr["Codigo"]);
                    oEntity.PerHosAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosAdj"]);
                    oEntity.PerHosMis = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosMis"]);
                    oEntity.PerHosMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosMin"]);
                    oEntity.PerHosSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerHosSug"]);
                    oEntity.DesctoHos = Bdl256.fnHelper.ConvertToDecimal(dr["DesctoHos"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion
    }
}
