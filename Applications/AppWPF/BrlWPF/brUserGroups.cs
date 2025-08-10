using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlWPF
{
    public class brUserGroups
    {
        #region GetList
        public List<EdlWPF.enUserGroup> GetList(string UserLog)
        {
            List<EdlWPF.enUserGroup> oEntities = new List<EdlWPF.enUserGroup>();
            try
            {
                DalWPF.daUserGroups oDal = new DalWPF.daUserGroups();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enUserGroup oEntity = new EdlWPF.enUserGroup();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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
    }

    public class brCrudUserGroups : Brl256.brINPC
    {
        public brCrudUserGroups()
        {
            _oDal = new DalWPF.daUserGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmUserGroup oEntity = new EdlWPF.cmUserGroup();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.PrintServerID = Bdl256.fnHelper.ConvertToInt32(dr["PrintServerID"]);
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.LocationName = dr["LocationName"].ToString().Trim();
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

        #region GetPrinterForms
        public void GetPrinterForms(Edl256.FullObservableCollection<EdlWPF.dgPrinterForms> oCollection, int EntityID, string UserLog)
        {
            DalWPF.daUserGroups oDal = new DalWPF.daUserGroups();
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgPrinterForms> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgPrinterForms>();
                DataTable dt = oDal.GetPrinterForms(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPrinterForms oEntity = new EdlWPF.dgPrinterForms();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.PrintFormID = Bdl256.fnHelper.ConvertToInt32(dr["PrintFormID"]);
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.PaperSize = dr["PaperSize"].ToString().Trim();
                    oEntity.PaperType = dr["PaperType"].ToString().Trim();
                    oEntity.Orientation = dr["Orientation"].ToString().Trim();
                    oEntity.BothSides = dr["BothSides"].ToString().Trim();
                    oEntity.PagesPerSheet = Bdl256.fnHelper.ConvertToInt32(dr["PagesPerSheet"]);
                    oEntity.PrintTrayID = Bdl256.fnHelper.ConvertToInt32(dr["PrintTrayID"]);
                    oEntity.PrinterName = dr["PrinterName"].ToString().Trim();
                    oEntity.Location = dr["Location"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PrintFormID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalWPF.daUserGroups oDal = new DalWPF.daUserGroups();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPrinterForms = XmlPath + "/PrinterForms/dgPrinterForms";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathPrinterForms, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public new int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalWPF.daUserGroups oDal = new DalWPF.daUserGroups();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPrinterForms = XmlPath + "/PrinterForms/dgPrinterForms";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathPrinterForms, UserLog);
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
