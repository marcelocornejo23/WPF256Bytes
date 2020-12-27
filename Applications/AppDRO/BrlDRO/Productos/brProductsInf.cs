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
        #region GetProductsInf
        public List<EdlDRO.enProductInf> GetProductsInf(int StockID, int LaboratoryID, int DrugID, string SearchText, string UserLog)
        {
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                DalDRO.daProductsInf oDal = new DalDRO.daProductsInf();
                DataTable dt = oDal.GetProductsInf(StockID, LaboratoryID, DrugID, SearchText, UserLog);
                AddItems(dt, oEntities);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region GetProductsPdr
        public List<EdlDRO.enProductInf> GetProductsPdr(int StockID, int LaboratoryID, int PDrugID, string UserLog)
        {
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                DalDRO.daProductsInf oDal = new DalDRO.daProductsInf();
                DataTable dt = oDal.GetProductsPdr(StockID, LaboratoryID, PDrugID, UserLog);
                AddItems(dt, oEntities);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region GetProductsDrg
        public List<EdlDRO.enProductInf> GetProductsDrg(int StockID, int DrugID,
            string Power, int MUnitID, int DosageID, string UserLog)
        {
            Power = String.IsNullOrEmpty(Power) ? " " : Power;
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                DalDRO.daProductsInf oDal = new DalDRO.daProductsInf();
                DataTable dt = oDal.GetProductsDrg(StockID, DrugID, Power, MUnitID, DosageID, UserLog);
                AddItems(dt, oEntities);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region AddItems
        private void AddItems(DataTable dt, List<EdlDRO.enProductInf> oEntities)
        {
            foreach (DataRow dr in dt.Rows)
            {
                EdlDRO.enProductInf oEntity = new EdlDRO.enProductInf();
                oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                oEntity.Name = dr["Name"].ToString().Trim();
                oEntity.Detail = dr["Detail"].ToString().Trim();
                oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                oEntity.DrugName = dr["DrugName"].ToString().Trim();
                oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                oEntity.BarCode = dr["BarCode"].ToString().Trim();
                oEntity.Troquel = dr["Troquel"].ToString().Trim();
                oEntity.Gtin = dr["Gtin"].ToString().Trim();
                oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                oEntity.CTempName = dr["CTempName"].ToString().Trim();
                oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);

                oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                oEntity.Power = dr["Power"].ToString().Trim();
                oEntity.Certificate = dr["Certificate"].ToString().Trim();
                oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                oEntity.DosageName = dr["DosageName"].ToString().Trim();
                oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                oEntity.CTypeName = dr["CTypeName"].ToString().Trim();
                oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                oEntity.STypeName = dr["STypeName"].ToString().Trim();
                oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                oEntity.UTypeName = dr["UTypeName"].ToString().Trim();
                oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                oEntity.PDrugID = Bdl256.fnHelper.ConvertToInt32(dr["PDrugID"]);

                oEntity.QtySRes = Bdl256.fnHelper.ConvertToInt32(dr["QtySRes"]);
                oEntity.QtySSeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySSeg"]);
                oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                oEntities.Add(oEntity);
            }
        }
        #endregion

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
