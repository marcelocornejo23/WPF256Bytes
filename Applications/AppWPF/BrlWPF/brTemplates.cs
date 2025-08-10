using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlWPF
{
    public class brTemplates
    {
        #region GetList
        public List<EdlWPF.enTemplate> GetList(int MenuID, string UserLog)
        {
            List<EdlWPF.enTemplate> oEntities = new List<EdlWPF.enTemplate>();
            try
            {
                DalWPF.daTemplates oDal = new DalWPF.daTemplates();
                DataTable dt = oDal.GetList(MenuID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enTemplate oEntity = new EdlWPF.enTemplate();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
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

    public class brCrudTemplates : Brl256.brINPC
    {
        public brCrudTemplates()
        {
            _oDal = new DalWPF.daTemplates();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmTemplate oEntity = new EdlWPF.cmTemplate();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.UserControl = dr["UserControl"].ToString().Trim();
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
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

        #region GetDetails
        public void GetDetails(Edl256.FullObservableCollection<EdlWPF.dgTemplateDetails> oCollection, int EntityID, string UserLog)
        {
            DalWPF.daTemplates oDal = new DalWPF.daTemplates();
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgTemplateDetails> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgTemplateDetails>();
                DataTable dt = oDal.GetDetails(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgTemplateDetails oEntity = new EdlWPF.dgTemplateDetails();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.PageNo = Bdl256.fnHelper.ConvertToInt32(dr["PageNo"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.Field = dr["Field"].ToString().Trim();
                    oEntity.Label = dr["Label"].ToString().Trim();
                    oEntity.AssemblyName = dr["AssemblyName"].ToString().Trim();
                    oEntity.ClassName = dr["ClassName"].ToString().Trim();
                    oEntity.StyleName = dr["StyleName"].ToString().Trim();
                    oEntity.CntAddRow = Bdl256.fnHelper.ConvertToBool(dr["CntAddRow"]);
                    oEntity.CntIsRequired = Bdl256.fnHelper.ConvertToBool(dr["CntIsRequired"]);
                    oEntity.CntIsGridQuery = Bdl256.fnHelper.ConvertToBool(dr["CntIsGridQuery"]);
                    oEntity.CntTipNote = dr["CntTipNote"].ToString().Trim();
                    oEntity.CntVerticalOrientation = Bdl256.fnHelper.ConvertToBool(dr["CntVerticalOrientation"]);
                    oEntity.CntIsReadOnly = Bdl256.fnHelper.ConvertToBool(dr["CntIsReadOnly"]);
                    oEntity.LblWidth = Bdl256.fnHelper.ConvertToInt32(dr["LblWidth"]);
                    oEntity.LblFontSize = Bdl256.fnHelper.ConvertToInt32(dr["LblFontSize"]);
                    oEntity.LblAlignment = dr["LblAlignment"].ToString().Trim();
                    oEntity.LblFontStyle = dr["LblFontStyle"].ToString().Trim();
                    oEntity.LblForeGround = dr["LblForeGround"].ToString().Trim();
                    oEntity.LblBackGround = dr["LblBackGround"].ToString().Trim();
                    oEntity.ValWidth = Bdl256.fnHelper.ConvertToInt32(dr["ValWidth"]);
                    oEntity.ValFontSize = Bdl256.fnHelper.ConvertToInt32(dr["ValFontSize"]);
                    oEntity.ValBinding = Bdl256.fnHelper.ConvertToBool(dr["ValBinding"]);
                    oEntity.TxtMaxLength = Bdl256.fnHelper.ConvertToInt32(dr["TxtMaxLength"]);
                    oEntity.TxtAlignment = dr["TxtAlignment"].ToString().Trim();
                    oEntity.TxtCharacterCasing = dr["TxtCharacterCasing"].ToString().Trim();
                    oEntity.TxtDataType = dr["TxtDataType"].ToString().Trim();
                    oEntity.TxtMask = dr["TxtMask"].ToString().Trim();
                    oEntity.TxtStringFormatEnabled = dr["TxtStringFormatEnabled"].ToString().Trim();
                    oEntity.TxtStringFormatDisabled = dr["TxtStringFormatDisabled"].ToString().Trim();
                    oEntity.TxtValidationRule = dr["TxtValidationRule"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PageNo).ThenBy(x => x.OrdNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public string newAddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalWPF.daTemplates oDal = new DalWPF.daTemplates();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetails = XmlPath + "/Detail/dgTemplateDetails";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetails, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public int newUpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalWPF.daTemplates oDal = new DalWPF.daTemplates();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetails = XmlPath+"/Detail/dgTemplateDetails"; 
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetails, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}
