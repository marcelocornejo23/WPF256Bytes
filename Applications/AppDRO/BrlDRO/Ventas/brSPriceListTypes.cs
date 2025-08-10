using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Ventas
{
    public class brPriceListTypes
    {
        #region GetList
        public List<EdlDRO.Ventas.enPriceListType> GetList(string UserLog)
        {
            List<EdlDRO.Ventas.enPriceListType> oEntities = new List<EdlDRO.Ventas.enPriceListType>();
            try
            {
                DalDRO.Ventas.daPriceListTypes oDal = new DalDRO.Ventas.daPriceListTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.enPriceListType oEntity = new EdlDRO.Ventas.enPriceListType();
                    oEntity.PListTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PListTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.GroupID = Bdl256.fnHelper.ConvertToInt32(dr["GroupID"]);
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

    public class brCrudPriceListTypes : Brl256.brINPC
    {
        public brCrudPriceListTypes()
        {
            _oDal = new DalDRO.Ventas.daPriceListTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmPriceListType oEntity = new EdlDRO.Ventas.cmPriceListType();
                    oEntity.PListTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PListTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.GroupID = Bdl256.fnHelper.ConvertToInt32(dr["GroupID"]);
                    oEntity.GroupName = dr["GroupName"].ToString().Trim();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.ApplyPTope = Bdl256.fnHelper.ConvertToBoolean(dr["ApplyPTope"]);
                    oEntity.DateIni = Bdl256.fnHelper.ConvertToDateTime(dr["DateIni"]);
                    oEntity.DateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["DateEnd"]);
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
