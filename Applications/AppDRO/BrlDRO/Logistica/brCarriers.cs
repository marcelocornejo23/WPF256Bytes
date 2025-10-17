using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brCarriers
    {
        #region GetList
        public List<EdlDRO.enCarrier> GetList(string UserLog)
        {
            List<EdlDRO.enCarrier> oEntities = new List<EdlDRO.enCarrier>();
            try
            {
                DalDRO.daCarriers oDal = new DalDRO.daCarriers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                    oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                    oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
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

        #region GetCarriersDispatch
        public List<EdlDRO.enCarrier> GetCarriersDispatch(string cboParameter, string UserLog)
        {
            List<EdlDRO.enCarrier> oEntities = new List<EdlDRO.enCarrier>();
            try
            {
                DalDRO.daCarriers oDal = new DalDRO.daCarriers();
                DataTable dt = oDal.GetCarriersDispatch(String.IsNullOrEmpty(cboParameter) ? true : false, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                    oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                    oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
                    oEntity.DCarrierName = dr["DCarrierName"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.PickupRequest = Bdl256.fnHelper.ConvertToBool(dr["PickupRequest"]);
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

        #region GetCarrierZones
        public List<EdlDRO.enCarrierZone> GetCarrierZones(int EntityID, string UserLog)
        {
            List<EdlDRO.enCarrierZone> oEntities = new List<EdlDRO.enCarrierZone>();
            try
            {
                DalDRO.daCarriers oDal = new DalDRO.daCarriers();
                DataTable dt = oDal.GetCrudCarrierZones(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrierZone oEntity = new EdlDRO.enCarrierZone();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.DeliveryHour = Bdl256.fnHelper.ConvertToInt32(dr["DeliveryHour"]);
                    oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DTue = Bdl256.fnHelper.ConvertToBool(dr["DTue"]);
                    oEntity.DWed = Bdl256.fnHelper.ConvertToBool(dr["DWed"]);
                    oEntity.DThu = Bdl256.fnHelper.ConvertToBool(dr["DThu"]);
                    oEntity.DFri = Bdl256.fnHelper.ConvertToBool(dr["DFri"]);
                    oEntity.DSat = Bdl256.fnHelper.ConvertToBool(dr["DSat"]);
                    oEntity.CDay = Bdl256.fnHelper.ConvertToBool(dr["CDay"]);
                    oEntity.CFri = Bdl256.fnHelper.ConvertToBool(dr["CFri"]);
                    oEntity.CSat = Bdl256.fnHelper.ConvertToBool(dr["CSat"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    oEntity.HighValue = Bdl256.fnHelper.ConvertToBool(dr["HighValue"]);
                    oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                    oEntity.DevOrders = Bdl256.fnHelper.ConvertToBool(dr["DevOrders"]);
                    oEntity.Documents = Bdl256.fnHelper.ConvertToBool(dr["Documents"]);
                    oEntity.ZonDefault = Bdl256.fnHelper.ConvertToBool(dr["ZonDefault"]);
                    oEntity.Consolidado = Bdl256.fnHelper.ConvertToBool(dr["Consolidado"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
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

        #region GetCarriersDes
        public List<EdlDRO.enCarrier> GetCarriersDes(string UserLog)
        {
            List<EdlDRO.enCarrier> oEntities = new List<EdlDRO.enCarrier>();
            try
            {
                DalDRO.daCarriers oDal = new DalDRO.daCarriers();
                DataTable dt = oDal.GetCarriersDes(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                    oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                    oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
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

        #region GetCarriersIng
        public List<EdlDRO.enCarrier> GetCarriersIng(string UserLog)
        {
            List<EdlDRO.enCarrier> oEntities = new List<EdlDRO.enCarrier>();
            try
            {
                DalDRO.daCarriers oDal = new DalDRO.daCarriers();
                DataTable dt = oDal.GetCarriersIng(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                    oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                    oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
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

    public class brCrudCarriers : Brl256.brINPC
    {
        public brCrudCarriers()
        {
            _oDal = new DalDRO.daCarriers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmCarrier oEntity = new EdlDRO.cmCarrier();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                    oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Phone = dr["Phone"].ToString().Trim();
                    oEntity.Fax = dr["Fax"].ToString().Trim();
                    oEntity.Contact = dr["Contact"].ToString().Trim();
                    oEntity.Schedule = dr["Schedule"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
                    oEntity.PickupRequest = Bdl256.fnHelper.ConvertToBool(dr["PickupRequest"]);
                    oEntity.PickupTimeStop = Bdl256.fnHelper.ConvertToBool(dr["PickupTimeStop"]);
                    oEntity.OwnCarrier = Bdl256.fnHelper.ConvertToBool(dr["OwnCarrier"]);
                    oEntity.DirDispatch = Bdl256.fnHelper.ConvertToBool(dr["DirDispatch"]);
                    oEntity.Incomes = Bdl256.fnHelper.ConvertToInt32(dr["Incomes"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.ShipFileEmail = dr["ShipFileEmail"].ToString().Trim();
                    oEntity.ShipFileEsp = Bdl256.fnHelper.ConvertToBool(dr["ShipFileEsp"]);
                    oEntity.ShipFileTxt = Bdl256.fnHelper.ConvertToBool(dr["ShipFileTxt"]);
                    oEntity.ShipFileXls = Bdl256.fnHelper.ConvertToBool(dr["ShipFileXls"]);
                    oEntity.ShipFilePdf = Bdl256.fnHelper.ConvertToBool(dr["ShipFilePdf"]);
                    oEntity.ShipFileZip = Bdl256.fnHelper.ConvertToBool(dr["ShipFileZip"]);
                    oEntity.ShipTxtHeader = Bdl256.fnHelper.ConvertToBool(dr["ShipTxtHeader"]);
                    oEntity.ShipTxtSchema = Bdl256.fnHelper.ConvertToBool(dr["ShipTxtSchema"]);
                    oEntity.ShipTxtFixed = Bdl256.fnHelper.ConvertToBool(dr["ShipTxtFixed"]);
                    oEntity.ShipTxtSeparator = dr["ShipTxtSeparator"].ToString().Trim();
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

        #region GetCrudCarrierZones
        public void GetCrudCarrierZones(Edl256.FullObservableCollection<EdlDRO.dgCarrierZone> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCarriers oDal = new DalDRO.daCarriers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgCarrierZone> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgCarrierZone>();
                DataTable dt = oDal.GetCrudCarrierZones(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgCarrierZone oEntity = new EdlDRO.dgCarrierZone();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.DeliveryHour = Bdl256.fnHelper.ConvertToInt32(dr["DeliveryHour"]);
                    oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DTue = Bdl256.fnHelper.ConvertToBool(dr["DTue"]);
                    oEntity.DWed = Bdl256.fnHelper.ConvertToBool(dr["DWed"]);
                    oEntity.DThu = Bdl256.fnHelper.ConvertToBool(dr["DThu"]);
                    oEntity.DFri = Bdl256.fnHelper.ConvertToBool(dr["DFri"]);
                    oEntity.DSat = Bdl256.fnHelper.ConvertToBool(dr["DSat"]);
                    oEntity.CDay = Bdl256.fnHelper.ConvertToBool(dr["CDay"]);
                    oEntity.CFri = Bdl256.fnHelper.ConvertToBool(dr["CFri"]);
                    oEntity.CSat = Bdl256.fnHelper.ConvertToBool(dr["CSat"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    oEntity.HighValue = Bdl256.fnHelper.ConvertToBool(dr["HighValue"]);
                    oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                    oEntity.DevOrders = Bdl256.fnHelper.ConvertToBool(dr["DevOrders"]);
                    oEntity.Documents = Bdl256.fnHelper.ConvertToBool(dr["Documents"]);
                    oEntity.ZonDefault = Bdl256.fnHelper.ConvertToBool(dr["ZonDefault"]);
                    oEntity.Consolidado = Bdl256.fnHelper.ConvertToBool(dr["Consolidado"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);

                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x=>x.OrdNum).ThenBy(x => x.Name));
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
            DalDRO.daCarriers oDal = new DalDRO.daCarriers();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCarrierZones = XmlPath + "/CarrierZones/dgCarrierZone";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathCarrierZones, UserLog);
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
            DalDRO.daCarriers oDal = new DalDRO.daCarriers();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCarrierZones = XmlPath + "/CarrierZones/dgCarrierZone";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathCarrierZones, UserLog);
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
