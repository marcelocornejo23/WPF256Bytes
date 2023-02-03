using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brDrugDosagePower
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.cmDrugDosagePower> GetList(int DrugID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.cmDrugDosagePower> oEntities = new List<EdlDRO.AlfaBeta.cmDrugDosagePower>();
            try
            {
                DalDRO.AlfaBeta.daDrugDosagePower oDal = new DalDRO.AlfaBeta.daDrugDosagePower();
                DataTable dt = oDal.GetList(DrugID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmDrugDosagePower oEntity = new EdlDRO.AlfaBeta.cmDrugDosagePower();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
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
}
