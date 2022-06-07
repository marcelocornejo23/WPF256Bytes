using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Brl256
{
    public class brTemplates
    {
        #region GetTemplateDetails
        public List<Edl256.edTemplate> GetTemplateDetails(int TemplateID)
        {
            List<Edl256.edTemplate> oEntities = new List<Edl256.edTemplate>();
            try
            {
                Dal256.daTemplates oDal = new Dal256.daTemplates();
                DataTable dt = oDal.GetTemplateDetails(TemplateID);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edTemplate oEntity = new Edl256.edTemplate();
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
