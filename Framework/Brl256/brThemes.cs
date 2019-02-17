using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Brl256
{
    public class brThemes
    {
        #region GetList
        public List<Edl256.edTheme> GetList()
        {
            List<Edl256.edTheme> oEntities = new List<Edl256.edTheme>();
            try
            {
                Dal256.daThemes oDal = new Dal256.daThemes();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edTheme oEntity = new Edl256.edTheme();
                    oEntity.ThemeID = Bdl256.fnHelper.ConvertToInt32(dr["ThemeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Skin = dr["Skin"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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

        #region GetListById
        public List<Edl256.edTheme> GetListById(int Id)
        {
            List<Edl256.edTheme> oEntities = new List<Edl256.edTheme>();
            try
            {
                Dal256.daThemes oDal = new Dal256.daThemes();
                DataTable dt = oDal.GetListById(Id);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edTheme oEntity = new Edl256.edTheme();
                    oEntity.ThemeID = Bdl256.fnHelper.ConvertToInt32(dr["ThemeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Skin = dr["Skin"].ToString().Trim();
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

        #region GetThemeByUser
        public string GetThemeByUser(string UserName)
        {
            string RetVal = "";
            try
            {
                Dal256.daThemes oDal = new Dal256.daThemes();
                RetVal = oDal.GetThemeByUser(UserName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
