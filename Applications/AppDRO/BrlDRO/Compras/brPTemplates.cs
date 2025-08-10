using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Compras
{
    public class brTemplates
    {
        #region GetList
        public List<EdlDRO.enTemplate> GetList(string UserLog)
        {
            List<EdlDRO.enTemplate> oEntities = new List<EdlDRO.enTemplate>();
            try
            {
                DalDRO.Compras.daTemplates oDal = new DalDRO.Compras.daTemplates();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enTemplate oEntity = new EdlDRO.enTemplate();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.BarTitle = dr["BarTitle"].ToString().Trim();
                    oEntity.CntMain = dr["CntMain"].ToString().Trim();
                    oEntity.CntChild = dr["CntChild"].ToString().Trim();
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

    public class brCrudTemplates : Brl256.brINPC
    {
        public brCrudTemplates()
        {
            _oDal = new DalDRO.Compras.daTemplates();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmTemplate oEntity = new EdlDRO.cmTemplate();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.BarTitle = dr["BarTitle"].ToString().Trim();
                    oEntity.CntMain = dr["CntMain"].ToString().Trim();
                    oEntity.CntChild = dr["CntChild"].ToString().Trim();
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
