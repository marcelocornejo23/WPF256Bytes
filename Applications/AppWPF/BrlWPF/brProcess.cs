using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brProcess
    {
        #region GetList
        public List<EdlWPF.enProces> GetList(string UserLog)
        {
            List<EdlWPF.enProces> oEntities = new List<EdlWPF.enProces>();
            try
            {
                DalWPF.daProcess oDal = new DalWPF.daProcess();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enProces oEntity = new EdlWPF.enProces();
                    oEntity.ProcID = Bdl256.fnHelper.ConvertToInt32(dr["ProcID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Folder = dr["Folder"].ToString().Trim();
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

    public class brCrudProcess : Brl256.brINPC
    {
        public brCrudProcess()
        {
            _oDal = new DalWPF.daProcess();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmProces oEntity = new EdlWPF.cmProces();
                    oEntity.ProcID = Bdl256.fnHelper.ConvertToInt32(dr["ProcID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Folder = dr["Folder"].ToString().Trim();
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
