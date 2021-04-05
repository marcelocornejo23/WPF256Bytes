using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brPackages
    {
        #region GetCarrierZone
        public EdlDRO.enCarrierZone GetCarrierZone(int AgentID, int CityID,
            int CarrierID, string UserLog)
        {
            EdlDRO.enCarrierZone oEntity = new EdlDRO.enCarrierZone();
            try
            {
                DalDRO.daPackages oDal = new DalDRO.daPackages();
                DataTable dt = oDal.GetCarrierZone(AgentID, CityID, CarrierID, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.Name = dr["CarrierZoneName"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetServiceCode
        public EdlDRO.cmServiceType GetServiceCode(int CarrierID, int ShipTypeID,
           int ColdType, bool Urgent, string UserLog)
        {
            EdlDRO.cmServiceType oEntity = new EdlDRO.cmServiceType();
            try
            {
                DalDRO.daPackages oDal = new DalDRO.daPackages();
                DataTable dt = oDal.GetServiceCode(CarrierID, ShipTypeID,
                    ColdType, Urgent, UserLog);
                if (dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.ServiceTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceTypeID"]);
                    oEntity.Name = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region UpdPackages
        public int UpdPackages(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daPackages oDal = new DalDRO.daPackages();
            int RetVal = 0;
            try
            {
                EdlDRO.rgPackage obj = (EdlDRO.rgPackage)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/enPackageDetail";
                RetVal = oDal.UpdPackages(XmlPath, XmlEntity, 
                    XmlPathDetail, UserLog);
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

    public class brCrudPackages : Brl256.brINPC
    {
        public brCrudPackages()
        {
            _oDal = new DalDRO.daCrudPackages();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmPackage oEntity = new EdlDRO.cmPackage();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.ServiceTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceTypeID"]);
                    oEntity.ServiceTypeName = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.BoxGeneric = Bdl256.fnHelper.ConvertToBool(dr["BoxGeneric"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBoolean(dr["DeliveryPayment"]);
                    oEntity.NotDispatch = Bdl256.fnHelper.ConvertToBoolean(dr["NoteDispatch"]);
                    oEntity.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.CreUser = dr["UpdUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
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
