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
    public class brPrinters
    {
        #region GetList
        public List<EdlWPF.enPrinter> GetList(string UserLog)
        {
            List<EdlWPF.enPrinter> oEntities = new List<EdlWPF.enPrinter>();
            try
            {
                DalWPF.daPrinters oDal = new DalWPF.daPrinters();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPrinter oEntity = new EdlWPF.enPrinter();
                    oEntity.PrinterID = Bdl256.fnHelper.ConvertToInt32(dr["PrinterID"]);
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
        public async Task<List<EdlWPF.enPrinter>> RepData(int Filter, string UserLog, CancellationToken token)
        {
            List<EdlWPF.enPrinter> oEntities = new List<EdlWPF.enPrinter>();
            try
            {
                DalWPF.daPrinters oDal = new DalWPF.daPrinters();
                DataTable dt = await oDal.RepData(Filter, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPrinter oEntity = new EdlWPF.enPrinter();
                    oEntity.PrinterID = Bdl256.fnHelper.ConvertToInt32(dr["PrinterID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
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

    public class brCrudPrinters : Brl256.brINPC
    {
        public brCrudPrinters()
        {
            _oDal = new DalWPF.daPrinters();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmPrinter oEntity = new EdlWPF.cmPrinter();
                    oEntity.PrinterID = Bdl256.fnHelper.ConvertToInt32(dr["PrinterID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Maintenance = Bdl256.fnHelper.ConvertToBoolean(dr["Maintenance"]);
                    oEntity.Trays = Bdl256.fnHelper.ConvertToInt32(dr["Trays"]);
                    oEntity.TraysPrn = Bdl256.fnHelper.ConvertToBoolean(dr["TraysPrn"]);
                    oEntity.IPAddress = dr["IPAddress"].ToString().Trim();
                    oEntity.MacAddress = dr["MacAddress"].ToString().Trim();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.LocationName = dr["LocationName"].ToString().Trim();
                    oEntity.Driver = dr["Driver"].ToString().Trim();
                    oEntity.ComputerID = Bdl256.fnHelper.ConvertToInt32(dr["ComputerID"]);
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

        #region GetPrinterTrays
        public void GetPrinterTrays(Edl256.FullObservableCollection<EdlWPF.dgPrinterTrays> oCollection, int EntityID, string UserLog)
        {
            DalWPF.daPrinters oDal = new DalWPF.daPrinters();
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgPrinterTrays> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgPrinterTrays>();
                DataTable dt = oDal.GetPrinterTrays(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPrinterTrays oEntity = new EdlWPF.dgPrinterTrays();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["PrinterID"]);
                    oEntity.PrintTrayID = Bdl256.fnHelper.ConvertToInt32(dr["PrintTrayID"]);
                    oEntity.Tray = Bdl256.fnHelper.ConvertToInt32(dr["Tray"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsPrivate = Bdl256.fnHelper.ConvertToBool(dr["IsPrivate"]);
                    oEntity.PrintFormID = Bdl256.fnHelper.ConvertToInt32(dr["PrintFormID"]);
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.PaperSize = dr["PaperSize"].ToString().Trim();
                    oEntity.PaperType = dr["PaperType"].ToString().Trim();
                    oEntity.Orientation = dr["Orientation"].ToString().Trim();
                    oEntity.BothSides = dr["BothSides"].ToString().Trim();
                    oEntity.PagesPerSheet = Bdl256.fnHelper.ConvertToInt32(dr["PagesPerSheet"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Tray));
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
            DalWPF.daPrinters oDal = new DalWPF.daPrinters();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPrinterTrays = XmlPath + "/PrinterTrays/dgPrinterTrays";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathPrinterTrays, UserLog);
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
            DalWPF.daPrinters oDal = new DalWPF.daPrinters();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPrinterTrays = XmlPath + "/PrinterTrays/dgPrinterTrays";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathPrinterTrays, UserLog);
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

    public class brRegsPrinters
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgPrinter> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgPrinter> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgPrinter>();
                DalWPF.daRegsPrinters oDal = new DalWPF.daRegsPrinters();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPrinter oEntity = new EdlWPF.dgPrinter();
                    oEntity.PrinterID = Bdl256.fnHelper.ConvertToInt32(dr["PrinterID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Trays = Bdl256.fnHelper.ConvertToInt32(dr["Trays"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.LocationName = dr["LocationName"].ToString().Trim();
                    oEntity.IPAddress = dr["IPAddress"].ToString().Trim();
                    oEntity.MacAddress = dr["MacAddress"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Maintenance = Bdl256.fnHelper.ConvertToBool(dr["Maintenance"]);
                    oEntity.TraysPrn = Bdl256.fnHelper.ConvertToBool(dr["TraysPrn"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.LocationName).ThenBy(x => x.Name));
                string location = "";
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
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgPrinter> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daRegsPrinters oDal = new DalWPF.daRegsPrinters();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgPrinter/dgPrinter";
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