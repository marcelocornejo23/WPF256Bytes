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

    public class brDocsPackages : Brl256.brDocs
    {
        public brDocsPackages()
        {
            _oDal = new DalDRO.daDocsPackages();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmDocPackage oEntity = new EdlDRO.cmDocPackage();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.ServiceTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceTypeID"]);
                    oEntity.ServiceTypeName = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.ShipTypeName = dr["ShipTypeName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.BoxGeneric = Bdl256.fnHelper.ConvertToBool(dr["BoxGeneric"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CreUser = oEntity.UpdUser;
                    oEntity.CreDate = oEntity.UpdDate;
                    if (oEntity.ShipTypeID == 1 || oEntity.ShipTypeID == 4)
                    {
                        oEntity.CustomerID = oEntity.EntityID;
                        oEntity.CustomerName = dr["EntityName"].ToString().Trim();
                    }
                    if (oEntity.ShipTypeID == 2 || oEntity.ShipTypeID == 3)
                    {
                        oEntity.SupplierID = oEntity.EntityID;
                        oEntity.SupplierName = dr["EntityName"].ToString().Trim();
                    }
                    oEntity.AgentCityName = oEntity.CityName;
                    oEntity.AgentProvCode = oEntity.ProvCode;
                    oEntity.AgentAddress = oEntity.Address;
                    oEntity.AgentPostalCode = oEntity.PostalCode;
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                    oEntity.AgentTypeName = dr["AgentTypeName"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentExcepVentas = Bdl256.fnHelper.ConvertToBool(dr["AgentExcepVentas"]);
                    oEntity.AgentExcepCompras = Bdl256.fnHelper.ConvertToBool(dr["AgentExcepCompras"]);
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

        #region GetDetail
        public void GetDetail(EdlDRO.cmDocPackage objDoc, string UserLog)
        {
            DalDRO.daDocsPackages oDal = new DalDRO.daDocsPackages();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgPackDet> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPackDet>();
                DataTable dt = oDal.GetDetail(objDoc.PackID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgPackDet oEntity = new EdlDRO.dgPackDet();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.SendID = Bdl256.fnHelper.ConvertToInt32(dr["SendID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.IsLocked = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]) > 90 ? true : false;
                    oEntities.Add(oEntity);
                }
                objDoc.Detail.AddRange(oEntities.OrderBy(x => x.DocTyp).ThenBy(x => x.DocLet).ThenBy(x => x.DocPto).ThenBy(x => x.DocNum).ThenBy(x => x.DocID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daDocsPackages oDal = new DalDRO.daDocsPackages();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgPackDet";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daDocsPackages oDal = new DalDRO.daDocsPackages();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgPackDet";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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

        #region GetPackagePack
        public int GetPackagePack(int ShipTypeID, int SendID, 
            string DocLet, int DocPto, int DocNum, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daDocsPackages oDal = new DalDRO.daDocsPackages();
            try
            {
                RetVal = oDal.GetPackagePack(ShipTypeID,SendID,DocLet,DocPto,DocNum, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetPackageDocs
        public EdlDRO.dgPackEnv GetPackageDocs(int PackID, string UserLog)
        {
            EdlDRO.dgPackEnv oPackage = new EdlDRO.dgPackEnv();
            DalDRO.daDocsPackages oDal = new DalDRO.daDocsPackages();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgPackDet> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPackDet>();
                DataTable dt = oDal.GetPackageDocs(PackID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (oPackage.PackID == 0)
                    {
                        oPackage.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                        oPackage.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oPackage.EntityName = dr["EntityName"].ToString().Trim();
                        oPackage.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oPackage.AgentName = dr["AgentName"].ToString().Trim();
                        oPackage.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                        oPackage.StdID = dr["StdID"].ToString().Trim();
                    }
                    EdlDRO.dgPackDet oEntity = new EdlDRO.dgPackDet();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.SendID = Bdl256.fnHelper.ConvertToInt32(dr["SendID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.IsLocked = true;
                    oEntities.Add(oEntity);
                }
                oPackage.Detail.AddRange(oEntities.OrderBy(x => x.DocTyp).ThenBy(x => x.DocLet).ThenBy(x => x.DocPto).ThenBy(x => x.DocNum).ThenBy(x => x.DocID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oPackage;
        }
        #endregion
    }
}
