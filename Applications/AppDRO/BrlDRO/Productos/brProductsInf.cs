using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brProductsInf
    {
        #region GetProductsSto
        public void GetProductsSto(Edl256.FullObservableCollection<EdlDRO.dgProductSto> oCollection,
            int StockID, int ProductID, string UserLog)
        {
            oCollection.Clear();
            try
            {
                DalDRO.daProductsInf oDal = new DalDRO.daProductsInf();
                DataTable dt = oDal.GetProductsSto(StockID, ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductSto oEntity = new EdlDRO.dgProductSto();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Unids = Bdl256.fnHelper.ConvertToInt32(dr["Unids"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.WStoCon = Bdl256.fnHelper.ConvertToInt32(dr["WStoCon"]);
                    oEntity.WStoEti = Bdl256.fnHelper.ConvertToInt32(dr["WStoEti"]);
                    oEntity.WStoSer = Bdl256.fnHelper.ConvertToInt32(dr["WStoSer"]);
                    oEntity.WStoSnt = Bdl256.fnHelper.ConvertToInt32(dr["WStoSnt"]);
                    oEntity.WStoRep = Bdl256.fnHelper.ConvertToInt32(dr["WStoRep"]);
                    oEntity.WStoRev = Bdl256.fnHelper.ConvertToInt32(dr["WStoRev"]);
                    oEntity.WStoAut = Bdl256.fnHelper.ConvertToInt32(dr["WStoAut"]);
                    oEntity.WRetDev = Bdl256.fnHelper.ConvertToInt32(dr["WRetDev"]);
                    oEntity.WRetSnv = Bdl256.fnHelper.ConvertToInt32(dr["WRetSnv"]);
                    oEntity.WRetDec = Bdl256.fnHelper.ConvertToInt32(dr["WRetDec"]);
                    oEntity.WRetDes = Bdl256.fnHelper.ConvertToInt32(dr["WRetDes"]);
                    oEntity.WRetFal = Bdl256.fnHelper.ConvertToInt32(dr["WRetFal"]);
                    oEntity.WRetIng = Bdl256.fnHelper.ConvertToInt32(dr["WRetIng"]);
                    oEntity.WRetRdv = Bdl256.fnHelper.ConvertToInt32(dr["WRetRdv"]);
                    oEntity.WRetSnt = Bdl256.fnHelper.ConvertToInt32(dr["WRetSnt"]);
                    oEntity.WStoMan = Bdl256.fnHelper.ConvertToInt32(dr["WStoMan"]);
                    oEntity.QtySRes = Bdl256.fnHelper.ConvertToInt32(dr["QtySRes"]);
                    oEntity.QtySSeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySSeg"]);
                    oEntity.QtySAdj = Bdl256.fnHelper.ConvertToInt32(dr["QtySAdj"]);
                    oEntity.QtyPMan = Bdl256.fnHelper.ConvertToInt32(dr["QtyPMan"]);
                    oEntity.QtyPAut = Bdl256.fnHelper.ConvertToInt32(dr["QtyPAut"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                    oEntity.QtyPOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyPOrd"]);
                    oEntity.QtySOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtySOrd"]);
                    oEntity.QtySMin = Bdl256.fnHelper.ConvertToInt32(dr["QtySMin"]);
                    oEntity.QtySFal = Bdl256.fnHelper.ConvertToInt32(dr["QtySFal"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsExp
        public void GetProductsExp(Edl256.FullObservableCollection<EdlDRO.dgProductSto> oCollection,
            int StockID, int ProductID, string UserLog)
        {
            oCollection.Clear();
            List<EdlDRO.dgProductSto> oEntities = new List<EdlDRO.dgProductSto>();
            try
            {
                DalDRO.daProductsInf oDal = new DalDRO.daProductsInf();
                DataTable dt = oDal.GetProductsExp(StockID, ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductSto oEntity = new EdlDRO.dgProductSto();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Unids = Bdl256.fnHelper.ConvertToInt32(dr["Unids"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.WStoCon = Bdl256.fnHelper.ConvertToInt32(dr["WStoCon"]);
                    oEntity.WStoEti = Bdl256.fnHelper.ConvertToInt32(dr["WStoEti"]);
                    oEntity.WStoSer = Bdl256.fnHelper.ConvertToInt32(dr["WStoSer"]);
                    oEntity.WStoSnt = Bdl256.fnHelper.ConvertToInt32(dr["WStoSnt"]);
                    oEntity.WStoRep = Bdl256.fnHelper.ConvertToInt32(dr["WStoRep"]);
                    oEntity.WStoRev = Bdl256.fnHelper.ConvertToInt32(dr["WStoRev"]);
                    oEntity.WStoAut = Bdl256.fnHelper.ConvertToInt32(dr["WStoAut"]);
                    oEntity.WRetDev = Bdl256.fnHelper.ConvertToInt32(dr["WRetDev"]);
                    oEntity.WRetSnv = Bdl256.fnHelper.ConvertToInt32(dr["WRetSnv"]);
                    oEntity.WRetDec = Bdl256.fnHelper.ConvertToInt32(dr["WRetDec"]);
                    oEntity.WRetDes = Bdl256.fnHelper.ConvertToInt32(dr["WRetDes"]);
                    oEntity.WRetFal = Bdl256.fnHelper.ConvertToInt32(dr["WRetFal"]);
                    oEntity.WRetIng = Bdl256.fnHelper.ConvertToInt32(dr["WRetIng"]);
                    oEntity.WRetRdv = Bdl256.fnHelper.ConvertToInt32(dr["WRetRdv"]);
                    oEntity.WRetSnt = Bdl256.fnHelper.ConvertToInt32(dr["WRetSnt"]);
                    oEntity.WStoMan = Bdl256.fnHelper.ConvertToInt32(dr["WStoMan"]);
                    oEntity.QtySRes = Bdl256.fnHelper.ConvertToInt32(dr["QtySRes"]);
                    oEntity.QtySSeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySSeg"]);
                    oEntity.QtySAdj = Bdl256.fnHelper.ConvertToInt32(dr["QtySAdj"]);
                    oEntity.QtyPMan = Bdl256.fnHelper.ConvertToInt32(dr["QtyPMan"]);
                    oEntity.QtyPAut = Bdl256.fnHelper.ConvertToInt32(dr["QtyPAut"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            oCollection.AddRange(oEntities.OrderByDescending(x => x.ExpDate));
        }
        #endregion
    }
}
