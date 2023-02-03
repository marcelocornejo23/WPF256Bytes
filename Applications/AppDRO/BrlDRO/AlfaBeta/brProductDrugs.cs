using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brProductDrugs
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.cmProductDrug> GetList(int DrugID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.cmProductDrug> oEntities = new List<EdlDRO.AlfaBeta.cmProductDrug>();
            try
            {
                DalDRO.AlfaBeta.daProductDrugs oDal = new DalDRO.AlfaBeta.daProductDrugs();
                DataTable dt = oDal.GetList(DrugID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmProductDrug oEntity = new EdlDRO.AlfaBeta.cmProductDrug();
                    oEntity.PDrugID = Bdl256.fnHelper.ConvertToInt32(dr["PDrugID"]);
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                    oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
                    oEntity.AMethName = dr["AMethName"].ToString().Trim();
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
