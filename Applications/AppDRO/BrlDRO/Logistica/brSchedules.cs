using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brSchedules
    {
        #region GetList
        public List<EdlDRO.enSchedule> GetList(string UserLog)
        {
            List<EdlDRO.enSchedule> oEntities = new List<EdlDRO.enSchedule>();
            try
            {
                DalDRO.daSchedules oDal = new DalDRO.daSchedules();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enSchedule oEntity = new EdlDRO.enSchedule();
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

    public class brCrudSchedules : Brl256.brINPC
    {
        public brCrudSchedules()
        {
            _oDal = new DalDRO.daSchedules();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmSchedule oEntity = new EdlDRO.cmSchedule();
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

    public class brSchedulesDetail
    {
        public event ErrorEventHandler ErrorEvent;
        public delegate void ErrorEventHandler(object sender, Brl256.ErrorEventArgs e);

        #region GetData
        public void GetData(Edl256.FullObservableCollection<EdlDRO.dgScheduleDetail> oCollection,
            int ScheduleID, string UserLog)
        {
            if (ScheduleID == 0)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA"));
            }
            else
            {
                DalDRO.daSchedulesDetail oDal = new DalDRO.daSchedulesDetail();
                try
                {
                    Edl256.FullObservableCollection<EdlDRO.dgScheduleDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgScheduleDetail>();
                    DataTable dt = oDal.GetData(ScheduleID, UserLog);
                    if (dt.Rows.Count == 0)
                    {
                        if (ErrorEvent != null)
                            ErrorEvent(this, new Brl256.ErrorEventArgs("NO SE OBTUVIERON DATOS"));
                    }
                    else
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            EdlDRO.dgScheduleDetail oEntity = new EdlDRO.dgScheduleDetail();
                            oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                            oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                            oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                            oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                            oEntity.DCarrierID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierID"]);
                            oEntity.DCarrierName = dr["DCarrierName"].ToString().Trim();
                            oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
                            oEntity.DCarrierZoneName = dr["DCarrierZoneName"].ToString().Trim();
                            oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
                            oEntity.Cold = Bdl256.fnHelper.ConvertToBool(dr["Cold"]);
                            oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                            oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                            oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                            oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                            oEntities.Add(oEntity);
                        }
                        oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.OrdNum).ThenBy(x => x.CarrierName));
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
            DalDRO.daSchedulesDetail oDal = new DalDRO.daSchedulesDetail();
            string RetVal = "";
            try
            {
                EdlDRO.cmScheduleQueue obj = (EdlDRO.cmScheduleQueue)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgScheduleDetail";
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
