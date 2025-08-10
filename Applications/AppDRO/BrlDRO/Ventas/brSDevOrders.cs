using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brDocsDevOrders : Brl256.brDocs
    {
        public brDocsDevOrders()
        {
            _oDal = new DalDRO.Ventas.daDevOrders();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmDevOrder oEntity = new EdlDRO.Ventas.cmDevOrder();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DevID = Bdl256.fnHelper.ConvertToInt32(dr["DevID"]);
                    oEntity.DevLet = dr["DevLet"].ToString().Trim();
                    oEntity.DevFCE = Bdl256.fnHelper.ConvertToBoolean(dr["DevFCE"]);
                    oEntity.DevPto = Bdl256.fnHelper.ConvertToInt32(dr["DevPto"]);
                    oEntity.DevNum = Bdl256.fnHelper.ConvertToInt32(dr["DevNum"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.DOrdTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DOrdTypeID"]);
                    oEntity.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.Recall = Bdl256.fnHelper.ConvertToBool(dr["Recall"]);
                    oEntity.SNTCancel = Bdl256.fnHelper.ConvertToBool(dr["SNTCancel"]);
                    oEntity.InTransit = Bdl256.fnHelper.ConvertToBool(dr["InTransit"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.FileName = dr["FileName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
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
                    foreach (EdlDRO.Ventas.dgDevOrderDetail item in oCollection.Where(x=>x.ProductID==oEntity.ProductID & x.BatchID==oEntity.BatchID))
                    {
                        IsFound = true;
                    }
                    if(!IsFound)
                    {
                        oCollection.Add(new EdlDRO.Ventas.dgDevOrderDetail() { 
                            ProductID=oEntity.ProductID,
                            BatchID=oEntity.BatchID,
                            QtyOrd=QtpOrd,
                            QtyIng=QtpIng,
                            QtyDev=QtpDev
                        });
                    }
                    oEntity.NotExpand = oEntity.SerialID == 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                objDoc.Detail.AddRange(oEntities.OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x=>x.TraceGS1));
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
                if (objDoc.Detail.Sum(x => x.QtyOrd) == 0)
                {
                    foreach (EdlDRO.Ventas.dgDevOrderDetail item in objDoc.PGroup)
                    {
                        foreach (EdlDRO.Ventas.dgDevOrderDetail itep in objDoc.Detail.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID))
                        {
                            itep.QtyOrd = itep.UnitItem;
                        }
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
            DalDRO.Ventas.daDevOrders oDal = new DalDRO.Ventas.daDevOrders();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/DetSav/dgDevOrderDetail";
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
            DalDRO.Ventas.daDevOrders oDal = new DalDRO.Ventas.daDevOrders();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/DetSav/dgDevOrderDetail";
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

        #region GetDevOrdersDoc
        public void GetDevOrdersDoc(EdlDRO.Ventas.cmDocDevOrder objDoc, int SerialID, string UserLog)
        {
            try
            {
                bool DevFCE = false;
                if (objDoc.DevFCE != null)
                    DevFCE = (bool)objDoc.DevFCE;
                List<EdlDRO.Ventas.dgDevOrderDetail> oCollection = new List<EdlDRO.Ventas.dgDevOrderDetail>();
                DalDRO.Ventas.daDevOrders oDal = new DalDRO.Ventas.daDevOrders();
                DataTable dt = oDal.GetDevOrdersDoc(objDoc.DevLet, objDoc.DevPto,
                    objDoc.DevNum, DevFCE, SerialID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (objDoc.DevID == 0)
                    {
                        objDoc.ResetList();
                        objDoc.DevID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        objDoc.DevLet = dr["DocLet"].ToString().Trim();
                        objDoc.DevFCE = Bdl256.fnHelper.ConvertToBoolean(dr["DocFCE"]);
                        objDoc.DevPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                        objDoc.DevNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                        objDoc.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        objDoc.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        objDoc.CustomerName = dr["CustomerName"].ToString().Trim();
                        objDoc.Cuit = dr["Cuit"].ToString().Trim();
                        objDoc.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        objDoc.AgentName = dr["AgentName"].ToString().Trim();
                        objDoc.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        objDoc.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                        objDoc.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        objDoc.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        objDoc.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        objDoc.AgentGln = dr["AgentGln"].ToString().Trim();
                        objDoc.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        objDoc.CarrierName = dr["CarrierName"].ToString().Trim();
                    }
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
                    int QtpDev = Bdl256.fnHelper.ConvertToInt32(dr["QtpDev"]);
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
                            QtyDev = QtpDev
                        });
                    }
                    oEntity.NotExpand = oEntity.SerialID == 0 ? true : false;
                    objDoc.Detail.Add(oEntity);
                }
                objDoc.SetPGroup();
                foreach (EdlDRO.Ventas.dgDevOrderDetail item in objDoc.PGroup)
                {
                    foreach (EdlDRO.Ventas.dgDevOrderDetail itep in oCollection.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID))
                    {
                        item.QtyDev += itep.QtyDev;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
