using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brProducts
    {
        #region GetProductsInf
        public List<EdlDRO.enProductInf> GetProductsInf(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, int LaboratoryID, int DrugID,
            string SearchText, string UserLog)
        {
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
                DataTable dt = oDal.GetProductsInf(DocTyp, DocID, 
                    EntityID, FacTypeID, FacItemID,
                    DesTyp, DesID, PBase, PerUtiSug,
                    StockID, LaboratoryID, DrugID, SearchText, UserLog);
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
        public List<EdlDRO.enProductInf> GetProductsDrg(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, int DrugID,
            string Power, int MUnitID, int DosageID, string UserLog)
        {
            Power = String.IsNullOrEmpty(Power) ? " " : Power;
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
                DataTable dt = oDal.GetProductsDrg(DocTyp, DocID,
                    EntityID, FacTypeID, FacItemID, 
                    DesTyp, DesID, PBase, PerUtiSug,
                    StockID, DrugID, Power, MUnitID, DosageID, UserLog);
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
        public List<EdlDRO.enProductInf> GetProductsPdr(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, int LaboratoryID, int PDrugID, string UserLog)
        {
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
                DataTable dt = oDal.GetProductsPdr(DocTyp, DocID,
                    EntityID, FacTypeID, FacItemID, 
                    DesTyp, DesID, PBase, PerUtiSug,
                    StockID, LaboratoryID, PDrugID, UserLog);
                AddItems(dt, oEntities);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region GetProductsAlt
        public void GetProductsAlt(Edl256.FullObservableCollection<EdlDRO.dgProductAlt> oCollection,
            string DocTyp, int DocID, int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, bool PBase, decimal PerUtiSug, 
            int ProductID, int StockID, string UserLog)
        {
            Edl256.FullObservableCollection<EdlDRO.dgProductAlt> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductAlt>();
            try
            {
                DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
                DataTable dt = oDal.GetProductsAlt(DocTyp, DocID, 
                    EntityID, FacTypeID, FacItemID,
                    DesTyp, DesID, PBase,PerUtiSug,
                    ProductID, StockID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductAlt oEntity = new EdlDRO.dgProductAlt();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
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
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);

                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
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

                    oEntity.CostType = dr["CostType"].ToString().Trim();
                    oEntity.PriceType = dr["PriceType"].ToString().Trim();
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ProductName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddItems
        private void AddItems(DataTable dt, List<EdlDRO.enProductInf> oEntities)
        {
            foreach (DataRow dr in dt.Rows)
            {
                EdlDRO.enProductInf oEntity = new EdlDRO.enProductInf();
                oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                oEntity.Name = dr["ProductName"].ToString().Trim();
                oEntity.Detail = dr["Detail"].ToString().Trim();
                oEntity.UnitName = dr["UnitName"].ToString().Trim();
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
                oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);

                oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                oEntity.Power = dr["Power"].ToString().Trim();
                oEntity.Certificate = dr["Certificate"].ToString().Trim();
                oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                oEntity.DosageName = dr["DosageName"].ToString().Trim();
                oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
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

                oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                oEntity.CostType = dr["CostType"].ToString().Trim();
                oEntity.PriceType = dr["PriceType"].ToString().Trim();
                oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                oEntity.UnitPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                oEntity.UnitPCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["UnitPCostDate"]);
                oEntities.Add(oEntity);
            }
        }
        #endregion

        #region GetProductsStt
        public void GetProductsStt(Edl256.FullObservableCollection<EdlDRO.dgProductStt> oCollection,
            int ProductID, int CustSttID, int Registros, int EntityID, string UserLog)
        {
            DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductStt> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductStt>();
                DataTable dt = oDal.GetProductsStt(ProductID, CustSttID, Registros, EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductStt oEntity = new EdlDRO.dgProductStt();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.DocDate).ThenByDescending(x => x.DocDesc));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsPro
        public void GetProductsPro(List<EdlDRO.enProductInf> oCollection,
            string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, string UserLog)
        {
            List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnProductInf/enProductInf";
                DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
                DataTable dt = oDal.GetProductsPro(XmlPath, XmlCollection,
                    DocTyp, DocID, EntityID, FacTypeID, FacItemID,
                    DesTyp, DesID, PBase, PerUtiSug,
                    StockID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    int ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    foreach (EdlDRO.enProductInf item in oCollection.Where(x => x.ProductID == ProductID))
                    {
                        item.QtySRes = Bdl256.fnHelper.ConvertToInt32(dr["QtySRes"]);
                        item.QtySSeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySSeg"]);
                        item.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                        item.PriceType = dr["PriceType"].ToString().Trim();
                        item.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                        item.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                        item.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                        item.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsPre
        public List<EdlDRO.Ventas.dgProductPricesCust> GetProductsPre(int CustomerID, string SearchText, string UserLog)
        {
            List<EdlDRO.Ventas.dgProductPricesCust> oEntities = new List<EdlDRO.Ventas.dgProductPricesCust>();
            try
            {
                DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
                DataTable dt = oDal.GetProductsPre(CustomerID, SearchText, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgProductPricesCust oEntity = new EdlDRO.Ventas.dgProductPricesCust();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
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
