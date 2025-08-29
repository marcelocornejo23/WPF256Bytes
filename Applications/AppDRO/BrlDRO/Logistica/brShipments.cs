using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlDRO
{
    public class brShipments
    {
        #region GetPenDispatchsSync
        public void GetPenDispatchs(Edl256.FullObservableCollection<EdlDRO.dgPackage> oCollection,
            int CarrierID, int CarrierZoneID, string UserLog)
        {
            DalDRO.daShipments oDal = new DalDRO.daShipments();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgPackage> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPackage>();
                DataTable dt = oDal.GetPenDispatchs(CarrierID, CarrierZoneID, false, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgPackage oEntity = new EdlDRO.dgPackage();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.BoxDes = Bdl256.fnHelper.ConvertToInt32(dr["BoxDes"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
                //oCollection.AddRange(oEntities.OrderBy(x => x.RouteOrd).ThenBy(x => x.ProvinceID).ThenBy(x => x.CityName).ThenBy(x => x.AgentName));
                //usar el orden anterior para imprimir la planilla
                oCollection.AddRange(oEntities.OrderByDescending(x => x.ReEntry).ThenBy(x => x.AgentName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetPenDispatchsAsync
        public async Task GetPenDispatchs(Edl256.FullObservableCollection<EdlDRO.dgPackage> oCollection,
            int CarrierID, int CarrierZoneID, string UserLog, CancellationToken token)
        {
            DalDRO.daShipments oDal = new DalDRO.daShipments();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgPackage> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPackage>();
                DataTable dt = await oDal.GetPenDispatchs(CarrierID, CarrierZoneID, false, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgPackage oEntity = new EdlDRO.dgPackage();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.BoxDes = Bdl256.fnHelper.ConvertToInt32(dr["BoxDes"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
                //oCollection.AddRange(oEntities.OrderBy(x => x.RouteOrd).ThenBy(x => x.ProvinceID).ThenBy(x => x.CityName).ThenBy(x => x.AgentName));
                //usar el orden anterior para imprimir la planilla
                oCollection.AddRange(oEntities.OrderByDescending(x=>x.ReEntry).ThenBy(x => x.AgentName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdShipments
        public string UpdShipments(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daShipments oDal = new DalDRO.daShipments();
            string RetVal = "";
            try
            {
                EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPackage = XmlPath + "/Package";
                string XmlPathPackagesBoxCod = XmlPath + "/PackagesBoxCod/dgPackCod";
                string XmlPathPackagesReEnt = XmlPath + "/PackagesReEnt/dgPackRen";
                RetVal = oDal.UpdShipments(XmlPath, XmlEntity, XmlPathPackage,
                    XmlPathPackagesBoxCod, XmlPathPackagesReEnt, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region GetPackageBox
        public void GetPackageBox(EdlDRO.dgPackage oEntity, string PackCode)
        {
            DalDRO.daShipments oDal = new DalDRO.daShipments();
            try
            {
                int PackID=Bdl256.fnHelper.ConvertToInt32(PackCode.Substring(1,9));
                int BoxNum = Bdl256.fnHelper.ConvertToInt32(PackCode.Substring(10, 3));
                DataTable dt = oDal.GetPackageBox(PackID,BoxNum);
                if(dt.Rows.Count>0)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.BoxDes = Bdl256.fnHelper.ConvertToInt32(dr["BoxDes"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdReEntries
        public string UpdReEntries(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daShipments oDal = new DalDRO.daShipments();
            string RetVal = "";
            try
            {
                EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPackagesBoxCod = XmlPath + "/PackagesBoxCod/dgPackCod";
                string XmlPathPackagesReEnt = XmlPath + "/PackagesReEnt/dgPackRen";
                RetVal = oDal.UpdReEntries(XmlPath, XmlEntity, XmlPathPackagesBoxCod,
                    XmlPathPackagesReEnt, UserLog);
            }
            catch (Exception ex)
            {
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

    public class brRepShipments
    {
        #region RepPenDispatchs
        public async Task<List<EdlDRO.rpPackage>> RepPenDispatchs(int CarrierID, int CarrierZoneID, bool ReEntries, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpPackage> oEntities = new List<EdlDRO.rpPackage>();
            try
            {
                DalDRO.daShipments oDal = new DalDRO.daShipments();
                DataTable dt = await oDal.GetPenDispatchs(CarrierID, CarrierZoneID, ReEntries, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpPackage oEntity = new EdlDRO.rpPackage();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.BoxDes = Bdl256.fnHelper.ConvertToInt32(dr["BoxDes"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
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

        #region RepShipments
        public List<EdlDRO.rpPackage> RepShipments(int ShipID, int CarrierID, int CarrierZoneID, DateTime DateIni, DateTime DateEnd,
            string UserLog)
        {
            List<EdlDRO.rpPackage> oEntities = new List<EdlDRO.rpPackage>();
            try
            {
                DalDRO.daShipments oDal = new DalDRO.daShipments();
                DataTable dt = oDal.RepShipments(ShipID, CarrierID, CarrierZoneID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd),
                    UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpPackage oEntity = new EdlDRO.rpPackage();
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                    oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShipDate"]);
                    oEntity.DPersonID = Bdl256.fnHelper.ConvertToInt32(dr["DPersonID"]);
                    oEntity.DPersonName = dr["DPersonName"].ToString().Trim();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.Urgent = Bdl256.fnHelper.ConvertToBool(dr["Urgent"]);
                    oEntity.ServiceTypeName = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                    oEntity.Docs = dr["Docs"].ToString().Trim();
                    oEntity.DocsCount = Bdl256.fnHelper.CharCount(dr["Docs"].ToString().Trim(), "-") / 2;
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

        #region RepShipmentsAsync
        public async Task<List<EdlDRO.rpPackage>> RepShipments(int ShipID, int CarrierID, int CarrierZoneID, DateTime DateIni, DateTime DateEnd,
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpPackage> oEntities = new List<EdlDRO.rpPackage>();
            try
            {
                DalDRO.daShipments oDal = new DalDRO.daShipments();
                DataTable dt = await oDal.RepShipments(ShipID, CarrierID, CarrierZoneID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd),
                    UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpPackage oEntity = new EdlDRO.rpPackage();
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                    oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShipDate"]);
                    oEntity.DPersonID = Bdl256.fnHelper.ConvertToInt32(dr["DPersonID"]);
                    oEntity.DPersonName = dr["DPersonName"].ToString().Trim();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.Urgent = Bdl256.fnHelper.ConvertToBool(dr["Urgent"]);
                    oEntity.ServiceTypeName = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                    oEntity.Docs = dr["Docs"].ToString().Trim();
                    oEntity.DocsCount = Bdl256.fnHelper.CharCount(dr["Docs"].ToString().Trim(), "-")/2;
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

        #region RepReEntries
        public async Task<List<EdlDRO.rpPackage>> RepReEntries(int PackID, int CarrierID, int CarrierZoneID, DateTime DateIni, DateTime DateEnd,
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpPackage> oEntities = new List<EdlDRO.rpPackage>();
            try
            {
                DalDRO.daShipments oDal = new DalDRO.daShipments();
                DataTable dt = await oDal.RepReEntries(PackID, CarrierID, CarrierZoneID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd),
                    UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpPackage oEntity = new EdlDRO.rpPackage();
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ReEntID"]);
                    oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["RenDate"]);
                    oEntity.DPersonID = Bdl256.fnHelper.ConvertToInt32(dr["DPersonID"]);
                    oEntity.DPersonName = dr["DPersonName"].ToString().Trim();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.Urgent = Bdl256.fnHelper.ConvertToBool(dr["Urgent"]);
                    oEntity.ServiceTypeName = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                    oEntity.Docs = dr["Docs"].ToString().Trim();
                    oEntity.DocsCount = Bdl256.fnHelper.CharCount(dr["Docs"].ToString().Trim(), "-") / 2;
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
