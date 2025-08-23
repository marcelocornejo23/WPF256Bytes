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
    public class brDocsStockControl : Brl256.brINPC
    {
        public brDocsStockControl()
        {
            _oDal = new DalDRO.daStockControl();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmStockControl oEntity = new EdlDRO.cmStockControl();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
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

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daStockControl oDal = new DalDRO.daStockControl();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCont = XmlPath + "/StockCont/dgStockControlProd";
                string XmlPathFalt = XmlPath + "/StockFalt/dgStockControlProd";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathCont, XmlPathFalt, UserLog);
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
            DalDRO.daStockControl oDal = new DalDRO.daStockControl();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCont = XmlPath + "/StockCont/dgStockControlProd";
                string XmlPathFalt = XmlPath + "/StockFalt/dgStockControlProd";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathCont, XmlPathFalt, UserLog);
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

        #region GetDetail
        public void GetDetail(EdlDRO.cmDocStockControl objDoc, string UserLog)
        {
            DalDRO.daStockControl oDal = new DalDRO.daStockControl();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgStockControlProd> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgStockControlProd>();
                DataTable dt = oDal.GetDetail(objDoc.DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgStockControlProd oEntity = new EdlDRO.dgStockControlProd();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.LabelPack = dr["LabelPack"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Incidence = Bdl256.fnHelper.ConvertToBool(dr["Incidence"]);
                    oEntity.Loss = Bdl256.fnHelper.ConvertToBool(dr["Loss"]);
                    oEntity.Serialized = oEntity.SerialID > 0 ? true : false;
                    oEntity.IsLocked = true;
                    oEntities.Add(oEntity);
                }
                objDoc.StockCont.AddRange(oEntities.Where(x => x.Loss == false).OrderBy(x => x.ProdDesc).ThenBy(x => x.ProductID).
                    ThenBy(x => x.ExpDate).ThenBy(x => x.Batch).ThenBy(x => x.LabelCode));
                objDoc.StockInci.AddRange(oEntities.Where(x => x.Incidence == true).OrderBy(x => x.ProdDesc).ThenBy(x => x.ProductID).
                    ThenBy(x => x.ExpDate).ThenBy(x => x.Batch).ThenBy(x => x.LabelCode));
                objDoc.StockFalt.AddRange(oEntities.Where(x => x.Loss == true).OrderBy(x => x.ProdDesc).ThenBy(x => x.ProductID).
                    ThenBy(x => x.ExpDate).ThenBy(x => x.Batch).ThenBy(x => x.LabelCode));
                objDoc.StockVtos.AddRange(oEntities.GroupBy(x => new { x.ProductID, x.ProdDesc, x.ExpDate })
                    .Select(y => new EdlDRO.dgStockControlVtos
                    {
                        ProductID = y.First().ProductID,
                        ProdDesc = y.First().ProdDesc,
                        ExpDate = y.First().ExpDate,
                        QtySto = oEntities.Where(x => x.ProductID == y.First().ProductID & x.ExpDate == y.First().ExpDate).Sum(x => x.Quantity)
                    }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.ExpDate));
                foreach (EdlDRO.dgStockControlProd item in objDoc.StockCont)
                {
                    foreach (EdlDRO.dgStockControlVtos itev in objDoc.StockVtos.Where(x => x.ProductID == item.ProductID & x.ExpDate == item.ExpDate))
                    {
                        itev.QtyCon += item.Quantity;
                    }
                }
                objDoc.StockResu.Where(x => x.EntityID == 1).First().QtyRes += objDoc.StockCont.Where(x=>!x.Incidence).Sum(x=>x.Quantity);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetStockControl
        public void GetStockControl(EdlDRO.cmDocStockControl objDoc, string UserLog)
        {
            DalDRO.daStockControl oDal = new DalDRO.daStockControl();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgStockControlProd> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgStockControlProd>();
                DataTable dt = oDal.GetStockControl(objDoc.StockID, objDoc.WarehID, objDoc.ProductID, objDoc.CTempID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgStockControlProd oEntity = new EdlDRO.dgStockControlProd();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Batch = dr["BatchName"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntities.Add(oEntity);
                }
                objDoc.StockFalt.AddRange(oEntities.OrderBy(x => x.ProdDesc).ThenBy(x => x.ProductID).
                    ThenBy(x => x.ExpDate).ThenBy(x => x.Batch).ThenBy(x => x.LabelCode));
                objDoc.StockVtos.AddRange(oEntities.GroupBy(x => new { x.ProductID, x.ProdDesc, x.ExpDate })
                    .Select(y => new EdlDRO.dgStockControlVtos
                    {
                        ProductID = y.First().ProductID,
                        ProdDesc = y.First().ProdDesc,
                        ExpDate = y.First().ExpDate,
                        QtySto = oEntities.Where(x => x.ProductID == y.First().ProductID & x.ExpDate == y.First().ExpDate).Sum(x => x.Quantity)
                    }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.ExpDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Report
        public async Task<List<EdlDRO.enStockControl>> Report(int Report, int StockID, int WarehID, int CTempID,
                int ProductID, int LaboratoryID, DateTime DateIni, DateTime DateEnd, 
                string UserLog, CancellationToken token)
        {
            List<EdlDRO.enStockControl> oEntities = new List<EdlDRO.enStockControl>();
            try
            {
                DalDRO.daStockControl oDal = new DalDRO.daStockControl();
                DataTable dt = await oDal.Report(Report, StockID, WarehID, CTempID, ProductID, LaboratoryID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enStockControl oEntity = new EdlDRO.enStockControl();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.QtySer = Bdl256.fnHelper.ConvertToInt32(dr["QtySer"]);
                    oEntity.QtyInc = Bdl256.fnHelper.ConvertToInt32(dr["QtyInc"]);
                    oEntity.QtyLos = Bdl256.fnHelper.ConvertToInt32(dr["QtyLos"]);
                    oEntity.QtyCon = Bdl256.fnHelper.ConvertToInt32(dr["QtyCon"]);
                    oEntity.QtyTot = Bdl256.fnHelper.ConvertToInt32(dr["QtyTot"]);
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
