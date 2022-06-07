using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Brl256
{
    public class brMenu
    {
        #region GetMenuTop
        public List<Edl256.edMenu> GetMenuTop(string UserName)
        {
            List<Edl256.edMenu> oEntities = new List<Edl256.edMenu>();
            try
            {
                Dal256.daMenu oDal = new Dal256.daMenu();
                DataTable dt = oDal.GetMenuTop(UserName);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edMenu oEntity = new Edl256.edMenu();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.Parameter = dr["Parameter"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.AssemblyName = dr["AssemblyName"].ToString().Trim();
                    oEntity.ParentControl = dr["ParentControl"].ToString().Trim();
                    oEntity.UserControl = dr["UserControl"].ToString().Trim();
                    oEntity.Icon = dr["Icon"].ToString().Trim();
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBool(dr["IsEnabled"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.TemplateUserControl = dr["TemplateUserControl"].ToString().Trim();
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledR"]);
                    oEntity.IsEnabledI = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledI"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledS"]);
                    oEntity.Attachments = Bdl256.fnHelper.ConvertToBool(dr["Attachments"]);
                    oEntity.IsOpen = Bdl256.fnHelper.ConvertToBool(dr["IsOpen"]);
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

        #region GetMenuFly
        public List<Edl256.edMenu> GetMenuFly(string UserName)
        {
            List<Edl256.edMenu> oEntities = new List<Edl256.edMenu>();
            try
            {
                Dal256.daMenu oDal = new Dal256.daMenu();
                DataTable dt = oDal.GetMenuFly(UserName);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edMenu oEntity = new Edl256.edMenu();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.Parameter = dr["Parameter"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.AssemblyName = dr["AssemblyName"].ToString().Trim();
                    oEntity.ParentControl = dr["ParentControl"].ToString().Trim();
                    oEntity.UserControl = dr["UserControl"].ToString().Trim();
                    oEntity.Icon = dr["Icon"].ToString().Trim();
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBool(dr["IsEnabled"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.TemplateUserControl = dr["TemplateUserControl"].ToString().Trim();
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledR"]);
                    oEntity.IsEnabledI = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledI"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledS"]);
                    oEntity.Attachments = Bdl256.fnHelper.ConvertToBool(dr["Attachments"]);
                    oEntity.OpenMenu = Bdl256.fnHelper.ConvertToBool(dr["OpenMenu"]);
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

        #region GetKeyBindings
        public List<Edl256.enKeyBinding> GetKeyBindings(string UserName)
        {
            List<Edl256.enKeyBinding> oEntities = new List<Edl256.enKeyBinding>();
            try
            {
                Dal256.daMenu oDal = new Dal256.daMenu();
                DataTable dt = oDal.GetKeyBindings(UserName);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enKeyBinding oEntity = new Edl256.enKeyBinding();
                    oEntity.KeyGesture = dr["KeyGesture"].ToString().Trim();
                    oEntity.WriteText = dr["WriteText"].ToString().Trim();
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

        #region GetFileTypesMenu
        public List<Edl256.edFileTypeMe> GetFileTypesMenu(string UserName)
        {
            List<Edl256.edFileTypeMe> oEntities = new List<Edl256.edFileTypeMe>();
            try
            {
                Dal256.daMenu oDal = new Dal256.daMenu();
                DataTable dt = oDal.GetFileTypesMenu(UserName);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edFileTypeMe oEntity = new Edl256.edFileTypeMe();
                    oEntity.FileTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FileTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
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
