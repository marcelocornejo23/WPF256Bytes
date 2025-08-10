using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brOrdScheduling
    {
        #region GetList
        public List<EdlDRO.enOrdScheduling> GetList(string UserLog)
        {
            List<EdlDRO.enOrdScheduling> oEntities = new List<EdlDRO.enOrdScheduling>();
            try
            {
                DalDRO.daOrdScheduling oDal = new DalDRO.daOrdScheduling();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enOrdScheduling oEntity = new EdlDRO.enOrdScheduling();
                    oEntity.ScheduleID = Bdl256.fnHelper.ConvertToInt32(dr["ScheduleID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DTue = Bdl256.fnHelper.ConvertToBool(dr["DTue"]);
                    oEntity.DWed = Bdl256.fnHelper.ConvertToBool(dr["DWed"]);
                    oEntity.DThu = Bdl256.fnHelper.ConvertToBool(dr["DThu"]);
                    oEntity.DFri = Bdl256.fnHelper.ConvertToBool(dr["DFri"]);
                    oEntity.DSat = Bdl256.fnHelper.ConvertToBool(dr["DSat"]);
                    oEntity.HourIni = dr["HourIni"].ToString().Trim();
                    oEntity.HourEnd = dr["HourEnd"].ToString().Trim();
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

    public class brCrudOrdScheduling : Brl256.brINPC
    {
        public brCrudOrdScheduling()
        {
            _oDal = new DalDRO.daOrdScheduling();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmOrdScheduling oEntity = new EdlDRO.cmOrdScheduling();
                    oEntity.ScheduleID = Bdl256.fnHelper.ConvertToInt32(dr["ScheduleID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DTue = Bdl256.fnHelper.ConvertToBool(dr["DTue"]);
                    oEntity.DWed = Bdl256.fnHelper.ConvertToBool(dr["DWed"]);
                    oEntity.DThu = Bdl256.fnHelper.ConvertToBool(dr["DThu"]);
                    oEntity.DFri = Bdl256.fnHelper.ConvertToBool(dr["DFri"]);
                    oEntity.DSat = Bdl256.fnHelper.ConvertToBool(dr["DSat"]);
                    oEntity.HourIni = dr["HourIni"].ToString().Trim();
                    oEntity.HourEnd = dr["HourEnd"].ToString().Trim();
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

    public class brOrdSchedulingDetail
    {
        public event ErrorEventHandler ErrorEvent;
        public delegate void ErrorEventHandler(object sender, Brl256.ErrorEventArgs e);

        #region GetData
        public void GetData(Edl256.FullObservableCollection<EdlDRO.dgOrdSchedulingDetail> oCollection,
            int OrdSchedulingID, string UserLog)
        {
            if (OrdSchedulingID == 0)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA"));
            }
            else
            {
                DalDRO.daOrdSchedulingDetail oDal = new DalDRO.daOrdSchedulingDetail();
                try
                {
                    Edl256.FullObservableCollection<EdlDRO.dgOrdSchedulingDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgOrdSchedulingDetail>();
                    DataTable dt = oDal.GetData(OrdSchedulingID, UserLog);
                    if (dt.Rows.Count == 0)
                    {
                        if (ErrorEvent != null)
                            ErrorEvent(this, new Brl256.ErrorEventArgs("NO SE OBTUVIERON DATOS"));
                    }
                    else
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            EdlDRO.dgOrdSchedulingDetail oEntity = new EdlDRO.dgOrdSchedulingDetail();
                            oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                            oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                            oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                            oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                            oEntity.DCarrierID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierID"]);
                            oEntity.DCarrierName = dr["DCarrierName"].ToString().Trim();
                            oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
                            oEntity.DCarrierZoneName = dr["DCarrierZoneName"].ToString().Trim();
                            oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
                            oEntity.OrdPrioID = Bdl256.fnHelper.ConvertToInt32(dr["OrdPrioID"]);
                            oEntity.OrdPrioName = dr["OrdPrioName"].ToString().Trim();
                            oEntity.Cold = Bdl256.fnHelper.ConvertToBool(dr["Cold"]);
                            oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                            oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                            oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                            oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                            oEntity.PickupTimeStop = Bdl256.fnHelper.ConvertToBool(dr["PickupTimeStop"]);
                            oEntity.PriorityIni = Bdl256.fnHelper.ConvertToInt32(dr["PriorityIni"]);
                            oEntities.Add(oEntity);
                        }
                        if (oEntities.Count == oEntities.Where(x => x.Active == false).ToList().Count)
                            oEntities.Update(x => x.Active = true);
                        oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.OrdNum).
                            ThenBy(x => x.CarrierName).ThenBy(x=>x.CarrierID).
                            ThenBy(x => x.PriorityIni).ThenBy(x => x.Cold));
                    }
                }
                catch (Exception ex)
                {
                    if (ErrorEvent != null)
                        ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                    else
                        throw ex;
                }
            }
        }
        #endregion

        #region UpdData
        public string UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daOrdSchedulingDetail oDal = new DalDRO.daOrdSchedulingDetail();
            string RetVal = "";
            try
            {
                EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgOrdSchedulingDetail";
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion
    }
}
