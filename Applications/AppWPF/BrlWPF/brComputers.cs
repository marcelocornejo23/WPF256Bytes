using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;


namespace BrlWPF
{
    public class brComputers
    {
        #region GetList
        public List<EdlWPF.enComputer> GetList(string UserLog)
        {
            List<EdlWPF.enComputer> oEntities = new List<EdlWPF.enComputer>();
            try
            {
                DalWPF.daComputers oDal = new DalWPF.daComputers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enComputer oEntity = new EdlWPF.enComputer();
                    oEntity.ComputerID = Bdl256.fnHelper.ConvertToInt32(dr["ComputerID"]);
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

        #region RepData
        public async Task<List<EdlWPF.enComputer>> RepData(int Filter, string UserLog, CancellationToken token)
        {
            List<EdlWPF.enComputer> oEntities = new List<EdlWPF.enComputer>();
            try
            {
                DalWPF.daComputers oDal = new DalWPF.daComputers();
                DataTable dt = await oDal.RepData(Filter, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enComputer oEntity = new EdlWPF.enComputer();
                    oEntity.ComputerID = Bdl256.fnHelper.ConvertToInt32(dr["ComputerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Users = dr["Users"].ToString().Trim();
                    oEntity.LocationName = dr["LocationName"].ToString().Trim();
                    oEntity.IPAddress = dr["IPAddress"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Maintenance = Bdl256.fnHelper.ConvertToBool(dr["Maintenance"]);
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

    public class brCrudComputers : Brl256.brINPC
    {
        public brCrudComputers()
        {
            _oDal = new DalWPF.daComputers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmComputer oEntity = new EdlWPF.cmComputer();
                    oEntity.ComputerID = Bdl256.fnHelper.ConvertToInt32(dr["ComputerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Users = dr["Users"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Maintenance = Bdl256.fnHelper.ConvertToBoolean(dr["Maintenance"]);
                    oEntity.PrintServerID = Bdl256.fnHelper.ConvertToInt32(dr["PrintServerID"]);
                    oEntity.IPAddress = dr["IPAddress"].ToString().Trim();
                    oEntity.MacAddress = dr["MacAddress"].ToString().Trim();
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
            DalWPF.daComputers oDal = new DalWPF.daComputers();
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgPrinterForms> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgPrinterForms>();
                DataTable dt = oDal.GetPrinterForms(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPrinterForms oEntity = new EdlWPF.dgPrinterForms();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ComputerID"]);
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
            DalWPF.daComputers oDal = new DalWPF.daComputers();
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
            DalWPF.daComputers oDal = new DalWPF.daComputers();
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

    public class brRegsComputers
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgComputer> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgComputer> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgComputer>();
                DalWPF.daRegsComputers oDal = new DalWPF.daRegsComputers();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgComputer oEntity = new EdlWPF.dgComputer();
                    oEntity.ComputerID = Bdl256.fnHelper.ConvertToInt32(dr["ComputerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Users = dr["Users"].ToString().Trim();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.LocationName = dr["LocationName"].ToString().Trim();
                    oEntity.IPAddress = dr["IPAddress"].ToString().Trim();
                    oEntity.MacAddress = dr["MacAddress"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Maintenance = Bdl256.fnHelper.ConvertToBool(dr["Maintenance"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.LocationName).ThenBy(x => x.Users).ThenBy(x => x.Name));
                string location="";
                int alternationindex = 1;
                for (int i = 0; i < oCollection.Count; i++)
                {
                    if (oCollection[i].LocationName != location)
                    {
                        location = oCollection[i].LocationName;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oCollection[i].AlternationIndex = alternationindex;
                }
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgComputer> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daRegsComputers oDal = new DalWPF.daRegsComputers();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgComputer/dgComputer";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}