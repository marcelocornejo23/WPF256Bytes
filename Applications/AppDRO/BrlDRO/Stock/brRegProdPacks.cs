using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brRegProdPacks
    {
        #region UpdProdPacks
        public int UpdProdPacks(EdlDRO.cmRegProdPack objReg, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegProdPacks oDal = new DalDRO.daRegProdPacks();
            try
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
                bool DatPack = false;
                int Series = objReg.Products.Where(x => x.PackID == 0).ToList().Count;
                EdlDRO.xmRegProdPack obj = new EdlDRO.xmRegProdPack();
                obj.StockID = objReg.StockID;
                obj.WarehID = objReg.WarehID;
                obj.ProductID = objReg.ProductID;
                obj.BatchID = objReg.BatchID;
                obj.UnitPack = objReg.UnitPack;
                obj.Products.AddRange(objReg.Products.Where(x => x.PackID == 0).Select(y => new EdlDRO.enProdPacks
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
                    string StockName = dr["StockName"].ToString().Trim();
                    string WarehName = dr["WarehName"].ToString().Trim();
                    if (!DatPack)
                    {
                        DatPack = true;
                        objReg.ProdPack.PackID = PackID;
                        objReg.ProdPack.LabelCode = LabelPack;
                        objReg.ProdPack.StockName = StockName;
                        objReg.ProdPack.WarehName = WarehName;
                    }
                    foreach (EdlDRO.dgSerProdSerial item in objReg.Products.Where(x => x.PackID == 0 & x.SerialID == SerialID))
                    {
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
