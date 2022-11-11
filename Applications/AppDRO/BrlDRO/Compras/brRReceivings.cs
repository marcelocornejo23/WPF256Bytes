using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brDocrReceivings : Brl256.brDocs
    {
        public brDocrReceivings()
        {
            _oDal = new DalDRO.Compras.drReceivings();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmReceiving oEntity = new EdlDRO.Compras.cmReceiving();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.RemLet = dr["RemLet"].ToString().Trim();
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvLet = dr["InvLet"].ToString().Trim();
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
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
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oEntity.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                    oEntity.AgentTypeName = dr["AgentTypeName"].ToString().Trim();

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
        public void GetDetail(EdlDRO.Compras.cmDorReceiving objDoc, string UserLog)
        {
            DalDRO.Compras.drReceivings oDal = new DalDRO.Compras.drReceivings();
            try
            {
                List<EdlDRO.Compras.drReceivingDetail> oCollection = new List<EdlDRO.Compras.drReceivingDetail>();
                Edl256.FullObservableCollection<EdlDRO.Compras.drReceivingDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.drReceivingDetail>();
                DataTable dt = oDal.GetDetail(objDoc.DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.drReceivingDetail oEntity = new EdlDRO.Compras.drReceivingDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();

                    oEntity.QtyRem = Bdl256.fnHelper.ConvertToInt32(dr["QtyRem"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyRet = Bdl256.fnHelper.ConvertToInt32(dr["QtyRet"]);
                    oEntity.SntApp = Bdl256.fnHelper.ConvertToInt32(dr["SntApp"]);
                    oEntity.SntPen = Bdl256.fnHelper.ConvertToInt32(dr["SntPen"]);
                    oEntity.SntErr = Bdl256.fnHelper.ConvertToInt32(dr["SntErr"]);
                    oEntity.Controlled = Bdl256.fnHelper.ConvertToBool(dr["Controlled"]);
                    oEntity.ConUser = dr["ConUser"].ToString().Trim();
                    oEntity.ConDate = Bdl256.fnHelper.ConvertToDateTime(dr["ConDate"]);
                    oEntity.Incidence = Bdl256.fnHelper.ConvertToBool(dr["Incidence"]);

                    oEntity.QtyDev = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);

                    oEntity.IsLocked = oEntity.QtyRet > 0 || oEntity.QtyRem > oEntity.QtyIng + oEntity.QtyRet + oEntity.SntPen + oEntity.SntErr ? false : true;

                    bool IsFound = false;
                    foreach (EdlDRO.Compras.drReceivingDetail item in oCollection.Where(x => x.ProductID == oEntity.ProductID & x.BatchID == oEntity.BatchID))
                    {
                        IsFound = true;
                    }
                    if (!IsFound)
                    {
                        oCollection.Add(new EdlDRO.Compras.drReceivingDetail()
                        {
                            ProductID = oEntity.ProductID,
                            BatchID = oEntity.BatchID                        });
                    }
                    oEntity.NotExpand = oEntity.SerialID == 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                objDoc.Detail.AddRange(oEntities.OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1));
                objDoc.SetPGroup();
                foreach (EdlDRO.Compras.drReceivingDetail item in objDoc.PGroup)
                {
                    foreach (EdlDRO.Compras.drReceivingDetail itep in oCollection.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID))
                    {
                        item.QtyRem += itep.QtyRem;
                        item.QtyIng += itep.QtyIng;
                        item.QtyRet += itep.QtyRet;
                        item.SntPen += itep.SntPen;
                        item.SntApp += itep.SntApp;
                        item.SntErr += itep.SntErr;
                        item.QtyAnn += itep.QtyAnn;
                        item.QtyDev += itep.QtyDev;
                        item.QtyDes += itep.QtyDes;
                        item.QtySto += itep.QtySto;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.drReceivings oDal = new DalDRO.Compras.drReceivings();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/drReceivingDetail";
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
    }
}
