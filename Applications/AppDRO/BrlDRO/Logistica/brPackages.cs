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
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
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
                    //if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                    //oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    //oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    //oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    //oEntity.Detour = dr["Detour"].ToString().Trim();
                    //oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    //oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    //oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    //oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    //oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    //oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    //oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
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

        #region GetDetail
        public void GetDetail(EdlDRO.Ventas.cmDocDevOrder objDoc, string UserLog)
        {
            DalDRO.Ventas.daDevOrders oDal = new DalDRO.Ventas.daDevOrders();
            try
            {
                List<EdlDRO.Ventas.dgDevOrderDetail> oCollection = new List<EdlDRO.Ventas.dgDevOrderDetail>();
                Edl256.FullObservableCollection<EdlDRO.Ventas.dgDevOrderDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgDevOrderDetail>();
                DataTable dt = oDal.GetDetail(objDoc.DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgDevOrderDetail oEntity = new EdlDRO.Ventas.dgDevOrderDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.QtyDoc = Bdl256.fnHelper.ConvertToInt32(dr["QtyDoc"]);
                    oEntity.QtyDev = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);
                    oEntity.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    int QtpDev = Bdl256.fnHelper.ConvertToInt32(dr["QtpDev"]);
                    int QtpOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtpOrd"]);
                    int QtpIng = Bdl256.fnHelper.ConvertToInt32(dr["QtpIng"]);
                    bool IsFound = false;
                    foreach (EdlDRO.Ventas.dgDevOrderDetail item in oCollection.Where(x => x.ProductID == oEntity.ProductID & x.BatchID == oEntity.BatchID))
                    {
                        IsFound = true;
                    }
                    if (!IsFound)
                    {
                        oCollection.Add(new EdlDRO.Ventas.dgDevOrderDetail()
                        {
                            ProductID = oEntity.ProductID,
                            BatchID = oEntity.BatchID,
                            QtyOrd = QtpOrd,
                            QtyIng = QtpIng,
                            QtyDev = QtpDev
                        });
                    }
                    oEntity.NotExpand = oEntity.SerialID == 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                objDoc.Detail.AddRange(oEntities.OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1));
                objDoc.SetPGroup();
                foreach (EdlDRO.Ventas.dgDevOrderDetail item in objDoc.PGroup)
                {
                    foreach (EdlDRO.Ventas.dgDevOrderDetail itep in oCollection.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID))
                    {
                        item.QtyDev += itep.QtyDev;
                        item.QtyOrd += itep.QtyOrd;
                        item.QtyIng += itep.QtyIng;
                    }
                }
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
        public new string UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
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
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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
}
