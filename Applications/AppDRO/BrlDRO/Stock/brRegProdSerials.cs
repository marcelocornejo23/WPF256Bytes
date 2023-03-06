using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brRegProdSerials
    {
        #region GetSerReceivings
        public void GetSerReceivings(EdlDRO.cmRegProdSerial objReg, string UserLog)
        {
            List<EdlDRO.dgSerReceiving> oCollection = new List<EdlDRO.dgSerReceiving>();
            try
            {
                DalDRO.daRegProdSerials oDal = new DalDRO.daRegProdSerials();
                DataTable dt = oDal.GetReceivings(objReg.StockID, objReg.ProductID,
                    objReg.Batch, objReg.ExpDate, objReg.Ing, objReg.IngID, UserLog);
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
                    oEntity.QtyRem = Bdl256.fnHelper.ConvertToInt32(dr["QtyRem"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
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
                DalDRO.daRegProdSerials oDal = new DalDRO.daRegProdSerials();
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

        #region AddProdSerials
        public int AddProdSerials(EdlDRO.cmRegProdSerial objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegProdSerials oDal = new DalDRO.daRegProdSerials();
            try
            {
                EdlDRO.xmRegProdSerial obj = new EdlDRO.xmRegProdSerial();
                obj.Ing = objReg.Ing;
                obj.IngID = objReg.IngID;
                obj.StockID = objReg.StockID;
                obj.WarehID = objReg.WarehID;
                obj.ProductID = objReg.ProductID;
                obj.BatchID = objReg.BatchID;
                obj.Batch = objReg.Batch;
                obj.VtoDate = objReg.VtoDate;
                obj.ExpDate = objReg.ExpDate;
                obj.Serialized = objReg.Serialized;
                obj.SNTInf = objReg.SNTInf;
                obj.Labelled = objReg.Labelled;
                string XmlPath = "xmRegProdSerial";
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                DataTable dt = new DataTable();
                if (obj.Ing == "IC")
                    dt = oDal.AddProdReceivings(XmlPath, XmlEntity, UserLog);
                else
                    dt = oDal.AddProdInventories(XmlPath, XmlEntity, UserLog);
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
                    oEntity.QtyRem = Bdl256.fnHelper.ConvertToInt32(dr["QtyRem"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    objReg.Receivings.Add(oEntity);
                }
                RetVal = objReg.Receivings.Count;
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

        #region DelProdSerials
        public int DelProdSerials(EdlDRO.cmRegProdSerial objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegProdSerials oDal = new DalDRO.daRegProdSerials();
            try
            {
                if (objReg.Receivings[0].DocTyp == "IC")
                    RetVal = oDal.DelProdReceivings(objReg.Receivings[0].DocID,
                        objReg.Receivings[0].ProductID, objReg.Receivings[0].BatchID, UserLog);
                else
                    RetVal = oDal.DelProdInventories(objReg.Receivings[0].DocID,
                        objReg.Receivings[0].ProductID, objReg.Receivings[0].BatchID, UserLog);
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

        #region UpdProdSerials
        public int UpdProdSerials(EdlDRO.cmRegProdSerial objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegProdSerials oDal = new DalDRO.daRegProdSerials();
            try
            {
                string XmlPath = "xmRegProdSerial";
                EdlDRO.xmRegProdSerial obj = new EdlDRO.xmRegProdSerial();
                obj.StockID = objReg.StockID;
                obj.WarehID = objReg.WarehID;
                obj.ProductID = objReg.ProductID;
                obj.BatchID = objReg.BatchID;
                obj.VtoDate = objReg.VtoDate;
                obj.Serie = objReg.Serie;
                obj.UnitItem = objReg.UnitItem;
                obj.UnitPack = objReg.UnitPack;
                obj.SNTInf = objReg.SNTInf;
                obj.Labelled = objReg.Labelled;
                obj.SetPack = objReg.SetPack;
                obj.Incidence = objReg.Incidence;
                obj.Note = objReg.Note;
                obj.DocCauseID = objReg.DocCauseID;
                if (objReg.Serialized)
                {
                    if (objReg.SetPack)
                    {
                        objReg.ProdPack = new EdlDRO.cmProdPack()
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
                    obj.Products.AddRange(objReg.Products.Where(x => x.SerialID == 0 & !String.IsNullOrEmpty(x.LabelCode)).Select(y => new EdlDRO.enProdSeries
                    {
                        LabelCode = y.LabelCode.ToString(),
                        TraceCode = y.TraceCode.ToString(),
                        DocTyp = y.DocTyp.ToString(),
                        DocID = y.DocID,
                        Retained = y.Retained
                    }).ToList());
                    string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                    string XmlPathSeries = XmlPath + "/Products/enProdSeries";
                    DataTable dt = oDal.UpdProdSerials(XmlPath, XmlEntity, XmlPathSeries, UserLog);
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
                            objReg.ProdPack.PackID = PackID;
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
                else
                {
                    string XmlPathReceivings = XmlPath + "/Receivings/dgSerReceiving";
                    if (objReg.Receivings.Where(x => x.DocTyp == "IC" & !x.IsLocked).ToList().Sum(x => x.QtyApt + x.QtyRet) > 0)
                    {
                        obj.Receivings.AddRange(objReg.Receivings.Where(x => x.DocTyp == "IC" & !x.IsLocked & (x.QtyApt + x.QtyRet) > 0).ToList());
                        string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                        RetVal = oDal.UpdProdReceivings(XmlPath, XmlEntity, XmlPathReceivings, UserLog);
                    }
                    if (objReg.Receivings.Where(x => x.DocTyp == "IN" & !x.IsLocked).ToList().Sum(x => x.QtyApt + x.QtyRet) > 0)
                    {
                        obj.Receivings.AddRange(objReg.Receivings.Where(x => x.DocTyp == "IN" & !x.IsLocked & (x.QtyApt + x.QtyRet) > 0).ToList());
                        string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                        RetVal = oDal.UpdProdInventories(XmlPath, XmlEntity, XmlPathReceivings, UserLog);
                    }
                }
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
