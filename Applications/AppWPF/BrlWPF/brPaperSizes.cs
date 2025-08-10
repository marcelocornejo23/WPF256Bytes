using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brPaperSizes
    {
        #region GetList
        public List<EdlWPF.enPaperSize> GetList(string UserLog)
        {
            List<EdlWPF.enPaperSize> oEntities = new List<EdlWPF.enPaperSize>();
            try
            {
                DalWPF.daPaperSizes oDal = new DalWPF.daPaperSizes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPaperSize oEntity = new EdlWPF.enPaperSize();
                    oEntity.PaperSizeID = Bdl256.fnHelper.ConvertToInt32(dr["PaperSizeID"]);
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

    public class brCrudPaperSizes : Brl256.brINPC
    {
        public brCrudPaperSizes()
        {
            _oDal = new DalWPF.daPaperSizes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmPaperSize oEntity = new EdlWPF.cmPaperSize();
                    oEntity.PaperSizeID = Bdl256.fnHelper.ConvertToInt32(dr["PaperSizeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Length = Bdl256.fnHelper.ConvertToInt32(dr["Length"]);
                    oEntity.Width = Bdl256.fnHelper.ConvertToInt32(dr["Width"]);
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