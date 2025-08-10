using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brPrintForms
    {
        #region GetList
        public List<EdlWPF.enPrintForm> GetList(string UserLog)
        {
            List<EdlWPF.enPrintForm> oEntities = new List<EdlWPF.enPrintForm>();
            try
            {
                DalWPF.daPrintForms oDal = new DalWPF.daPrintForms();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPrintForm oEntity = new EdlWPF.enPrintForm();
                    oEntity.PrintFormID = Bdl256.fnHelper.ConvertToInt32(dr["PrintFormID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.PaperSize = dr["PaperSize"].ToString().Trim();
                    oEntity.PaperType = dr["PaperType"].ToString().Trim();
                    oEntity.Orientation = dr["Orientation"].ToString().Trim();
                    oEntity.BothSides = dr["BothSides"].ToString().Trim();
                    oEntity.PagesPerSheet = Bdl256.fnHelper.ConvertToInt32(dr["PagesPerSheet"]);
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

    public class brCrudPrintForms : Brl256.brINPC
    {
        public brCrudPrintForms()
        {
            _oDal = new DalWPF.daPrintForms();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmPrintForm oEntity = new EdlWPF.cmPrintForm();
                    oEntity.PrintFormID = Bdl256.fnHelper.ConvertToInt32(dr["PrintFormID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.PaperSizeID = Bdl256.fnHelper.ConvertToInt32(dr["PaperSizeID"]);
                    oEntity.PaperTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PaperTypeID"]);
                    oEntity.Orientation = dr["Orientation"].ToString().Trim();
                    oEntity.BothSides = dr["BothSides"].ToString().Trim();
                    oEntity.PagesPerSheet = Bdl256.fnHelper.ConvertToInt32(dr["PagesPerSheet"]);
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