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

        #region UpdProdSerials
        public int UpdProdSerials(EdlDRO.cmRegProdSerial objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegProdSerials oDal = new DalDRO.daRegProdSerials();
            try
            {
                if (objReg.Serialized)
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
                    EdlDRO.xmRegProdSerial obj = new EdlDRO.xmRegProdSerial();
                    obj.StockID = objReg.StockID;
                    obj.WarehID = objReg.WarehID;
                    obj.ProductID = objReg.ProductID;
                    obj.BatchID = objReg.BatchID;
                    obj.VtoDate = objReg.VtoDate;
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
                    string XmlPath = "xmRegProdSerial";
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
                    if (objReg.Receivings.Where(x => x.DocTyp == "IC").ToList().Count > 0)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(objReg.Receivings.Where(x => x.DocTyp == "IC").ToList());
                        string XmlPath = "ArrayOfDgSerReceiving/dgSerReceiving";
                        RetVal = oDal.UpdProdReceivings(XmlPath, XmlCollection, UserLog);
                    }
                    if (objReg.Receivings.Where(x => x.DocTyp == "IC").ToList().Count > 0)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(objReg.Receivings.Where(x => x.DocTyp == "IN").ToList());
                        string XmlPath = "ArrayOfDgSerReceiving/dgSerReceiving";
                        RetVal = oDal.UpdProdInventories(XmlPath, XmlCollection, UserLog);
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
