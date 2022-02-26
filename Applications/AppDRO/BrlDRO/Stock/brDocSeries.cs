using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brDocSeries
    {
        #region GetSeries
        public void GetSeries(Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oCollection, string Doc, int DocID, string UserLog)
        {
            DalDRO.daDocSeries oDal = new DalDRO.daDocSeries();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
                DataTable dt = oDal.GetSeries(Doc, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgDocSerie oEntity = new EdlDRO.dgDocSerie();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.PackCode = dr["PackCode"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SntInf"]);
                    oEntity.TransNum = Bdl256.fnHelper.ConvertToInt64(dr["TransNum"]);
                    if(Doc=="OS")
                    {
                        oEntity.Transactions = Bdl256.fnHelper.ConvertToInt32(dr["Transactions"]);
                        oEntity.IsLocked = oEntity.Transactions > 0 ? true : false;
                    }
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.VtoDate).ThenBy(x => x.Batch).ThenBy(x => x.PackID).ThenBy(x => x.TraceCode));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
