using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using EdlDRO;

namespace BrlDRO
{
    public class brRegProdPacks
    {
        #region GetProdPackSeries
        public Edl256.FullObservableCollection<dgSerProdSerial> GetProdPackSeries(int StockID, int ProductID,
            int BatchID, int IngID, string UserLog)
        {
            Edl256.FullObservableCollection<dgSerProdSerial> oEntities = new Edl256.FullObservableCollection<dgSerProdSerial>();
            try
            {
                DalDRO.daRegProdPacks oDal = new DalDRO.daRegProdPacks();
                DataTable dt = oDal.GetProdPackSeries(StockID, ProductID, BatchID, IngID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgSerProdSerial oEntity = new EdlDRO.dgSerProdSerial();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.Quantity = oEntity.UnitItem;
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

        #region UpdProdPacks
        public int UpdProdPacks(EdlDRO.cmRegProdPack objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegProdPacks oDal = new DalDRO.daRegProdPacks();
            try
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
                    StockName = objReg.StockName,
                    WarehName = objReg.WarehName,
                };
                bool DatPack = false;
                int Series = objReg.Products.Where(x => x.SerialPackID == 0).ToList().Count;
                EdlDRO.xmRegProdPack obj = new EdlDRO.xmRegProdPack();
                obj.StockID = objReg.StockID;
                obj.WarehID = objReg.WarehID;
                obj.ProductID = objReg.ProductID;
                obj.BatchID = objReg.BatchID;
                obj.UnitPack = objReg.UnitPack;
                obj.Products.AddRange(objReg.Products.Where(x => x.SerialPackID == 0).Select(y => new EdlDRO.enProdPacks
                {
                    SerialID = y.SerialID
                }).ToList());
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = "xmRegProdPack";
                string XmlPathSeries = XmlPath + "/Products/enProdPacks";
                DataTable dt = oDal.UpdProdPacks(XmlPath, XmlEntity, XmlPathSeries, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    int SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    int PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    string LabelPack = dr["LabelPack"].ToString().Trim();
                    if (!DatPack)
                    {
                        DatPack = true;
                        objReg.ProdPack.PackID = PackID;
                        objReg.ProdPack.LabelCode = LabelPack;
                    }
                    foreach (EdlDRO.dgSerProdSerial item in objReg.Products.Where(x => x.PackID == 0 & x.SerialID == SerialID))
                    {
                        item.SerialPackID = PackID;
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
