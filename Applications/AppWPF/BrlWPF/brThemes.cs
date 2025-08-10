using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brThemes
    {
        #region GetList
        public List<EdlWPF.enTheme> GetList(string UserLog)
        {
            List<EdlWPF.enTheme> oEntities = new List<EdlWPF.enTheme>();
            try
            {
                DalWPF.daThemes oDal = new DalWPF.daThemes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enTheme oEntity = new EdlWPF.enTheme();
                    oEntity.ThemeID = Bdl256.fnHelper.ConvertToInt32(dr["ThemeID"]);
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

    public class brCrudThemes : Brl256.brINPC
    {
        public brCrudThemes()
        {
            _oDal = new DalWPF.daThemes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmTheme oEntity = new EdlWPF.cmTheme();
                    oEntity.ThemeID = Bdl256.fnHelper.ConvertToInt32(dr["ThemeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Skin = dr["Skin"].ToString().Trim();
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
