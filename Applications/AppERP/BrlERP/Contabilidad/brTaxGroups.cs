using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brTaxGroups
    {
        #region GetList
        public List<EdlERP.enTaxGroup> GetList(string UserLog)
        {
            List<EdlERP.enTaxGroup> oEntities = new List<EdlERP.enTaxGroup>();
            try
            {
                DalERP.daTaxGroups oDal = new DalERP.daTaxGroups();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enTaxGroup oEntity = new EdlERP.enTaxGroup();
                    oEntity.TaxGroupID = Bdl256.fnHelper.ConvertToInt32(dr["TaxGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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

    public class brCrudTaxGroups : Brl256.brINPC
    {
        public brCrudTaxGroups()
        {
            _oDal = new DalERP.daTaxGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmTaxGroup oEntity = new EdlERP.cmTaxGroup();
                    oEntity.TaxGroupID = Bdl256.fnHelper.ConvertToInt32(dr["TaxGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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
