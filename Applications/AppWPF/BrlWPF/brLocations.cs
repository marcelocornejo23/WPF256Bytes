using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlWPF
{
    public class brLocations
    {
        #region GetList
        public List<EdlWPF.enLocation> GetList(string UserLog)
        {
            List<EdlWPF.enLocation> oEntities = new List<EdlWPF.enLocation>();
            try
            {
                DalWPF.daLocations oDal = new DalWPF.daLocations();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enLocation oEntity = new EdlWPF.enLocation();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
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

    public class brCrudLocations : Brl256.brINPC
    {
        public brCrudLocations()
        {
            _oDal = new DalWPF.daLocations();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmLocation oEntity = new EdlWPF.cmLocation();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.PrintServerID = Bdl256.fnHelper.ConvertToInt32(dr["PrintServerID"]);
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
            DalWPF.daLocations oDal = new DalWPF.daLocations();
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgPrinterForms> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgPrinterForms>();
                DataTable dt = oDal.GetPrinterForms(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPrinterForms oEntity = new EdlWPF.dgPrinterForms();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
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
            DalWPF.daLocations oDal = new DalWPF.daLocations();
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
            DalWPF.daLocations oDal = new DalWPF.daLocations();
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