using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brDocsSerOrders : Brl256.brINPC
    {
        public brDocsSerOrders()
        {
            _oDal = new DalDRO.daSerOrders();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmSerOrders oEntity = new EdlDRO.cmSerOrders();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.Ing = dr["Ing"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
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
                    oEntity.Producto = oEntity.ProdDesc;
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

    public class brSerOrders
    {
        #region GetSerReceivings
        public void GetSerReceivings(EdlDRO.cmRegSerOrder objReg, string UserLog)
        {
            List<EdlDRO.dgSerReceiving> oCollection = new List<EdlDRO.dgSerReceiving>();
            try
            {
                DalDRO.daSerOrders oDal = new DalDRO.daSerOrders();
                DataTable dt = oDal.GetReceivings(objReg.StockID, objReg.ProductID,
                    objReg.Batch, objReg.ExpDate, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgSerReceiving oEntity = new EdlDRO.dgSerReceiving();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.QtyRec = Bdl256.fnHelper.ConvertToInt32(dr["QtyRec"]);
                    oEntity.QtySer = Bdl256.fnHelper.ConvertToInt32(dr["QtySer"]);
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            objReg.Receivings.AddRange(oCollection.OrderBy(x => x.CreDate).ThenBy(x => x.DocID));
        }
        #endregion

        #region GetSerActSerials
        public List<EdlDRO.enTraceCode> GetSerActSerials(int ProductID, string UserLog)
        {
            List<EdlDRO.enTraceCode> oCollection = new List<EdlDRO.enTraceCode>();
            try
            {
                DalDRO.daSerOrders oDal = new DalDRO.daSerOrders();
                DataTable dt = oDal.GetActSerials(ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enTraceCode oEntity = new EdlDRO.enTraceCode();
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region UpdSeries
        public int UpdSeries(EdlDRO.cmRegSerOrder objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daSerOrders oDal = new DalDRO.daSerOrders();
            try
            {
                if (objReg.SetPack)
                {
                    objReg.ProdPack = new EdlDRO.enProdPack()
                    {
                        StockID = objReg.StockID,
                        WarehID = objReg.WarehID,
                        ProductID = objReg.ProductID,
                        ProductName = objReg.ProductName,
                        Detail = objReg.Detail,
                        BatchID = objReg.BatchID,
                        BatchName = objReg.Batch,
                        VtoDate = objReg.VtoDate,
                        UnitPack = objReg.UnitPack,
                        LaboratoryName = objReg.LaboratoryName,
                    };
                }
                bool DatPack = false;
                int Series = objReg.Products.Where(x => x.SerialID == 0 & !String.IsNullOrEmpty(x.LabelCode)).ToList().Count;
                EdlDRO.xmRegSerOrder obj = new EdlDRO.xmRegSerOrder();
                obj.StockID = objReg.StockID;
                obj.WarehID = objReg.WarehID;
                obj.ProductID = objReg.ProductID;
                obj.BatchID = objReg.BatchID;
                obj.Serie = objReg.Serie;
                obj.UnitItem = objReg.UnitItem;
                obj.UnitPack = objReg.UnitPack;
                obj.SntInf = objReg.SntInf;
                obj.Labelled = objReg.Labelled;
                obj.SetPack = objReg.SetPack;
                obj.Products.AddRange(objReg.Products.Where(x => x.SerialID == 0 & !String.IsNullOrEmpty(x.LabelCode)).Select(y => new EdlDRO.enProdSeries
                {
                    LabelCode = y.LabelCode.ToString(),
                    TraceCode = y.TraceCode.ToString(),
                    DocTyp = y.DocTyp.ToString(),
                    DocID = y.DocID
                }).ToList());
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = "xmRegSerOrder";
                string XmlPathSeries = XmlPath + "/Products/enProdSeries";
                DataTable dt = oDal.UpdSeries(XmlPath, XmlEntity, XmlPathSeries, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    int SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    int PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    string TraceCode = dr["TraceCode"].ToString().Trim();
                    string LabelPack = dr["LabelPack"].ToString().Trim();
                    string StockName = dr["StockName"].ToString().Trim();
                    string WarehName = dr["WarehName"].ToString().Trim();
                    if (objReg.SetPack & !DatPack)
                    {
                        DatPack = true;
                        objReg.ProdPack.LabelCode = LabelPack;
                        objReg.ProdPack.StockName = StockName;
                        objReg.ProdPack.WarehName = WarehName;
                    }
                    foreach (EdlDRO.dgSerProduct item in objReg.Products.Where(x => x.SerialID == 0 & x.TraceCode == TraceCode))
                    {
                        item.SerialID = SerialID;
                        item.PackID = PackID;
                        break;
                    }
                }
                if (Series == dt.Rows.Count)
                    RetVal = Series;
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
