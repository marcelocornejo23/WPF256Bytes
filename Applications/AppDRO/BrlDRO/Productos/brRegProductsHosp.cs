using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brRegProductsHosp
    {
        #region GetProductsCli
        public void GetProductsCli(EdlDRO.cmRegProductsHosp objReg, string UserLog)
        {
            DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductHosp> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductHosp>();
                DataTable dt = oDal.GetProductsCli(objReg.LaboratoryID, objReg.DrugID, objReg.Pendientes,
                    objReg.Relacionados, objReg.Nuevos, objReg.AlfaBeta, objReg.Revision, objReg.Discontinued, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductHosp oEntity = new EdlDRO.dgProductHosp();
                    oEntity.ProdCliID = Bdl256.fnHelper.ConvertToInt32(dr["ProdCliID"]);
                    oEntity.ProdCliDesc = dr["ProdCliDesc"].ToString().Trim();
                    oEntity.LabCliID = Bdl256.fnHelper.ConvertToInt32(dr["LabCliID"]);
                    oEntity.LabCliName = dr["LabCliName"].ToString().Trim();
                    oEntity.DrugCliID = Bdl256.fnHelper.ConvertToInt32(dr["DrugCliID"]);
                    oEntity.DrugCliName = dr["DrugCliName"].ToString().Trim();
                    oEntity.UnitsCli = Bdl256.fnHelper.ConvertToInt32(dr["UnitsCli"]);
                    oEntity.FacClip = dr["FacClip"].ToString().Trim();
                    oEntity.ProdFoxID = Bdl256.fnHelper.ConvertToInt32(dr["ProdFoxID"]);
                    oEntity.ProdFoxDesc = dr["ProdFoxDesc"].ToString().Trim();
                    oEntity.UnitsFox = Bdl256.fnHelper.ConvertToInt32(dr["UnitsFox"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.QtyClip = Bdl256.fnHelper.ConvertToInt32(dr["QtyClip"]);
                    oEntity.Lista = dr["Lista"].ToString().Trim();
                    oEntity.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["InfDate"]);
                    oEntity.Proveedor = Bdl256.fnHelper.ConvertToInt32(dr["Proveedor"]);
                    oEntity.Cantidad = Bdl256.fnHelper.ConvertToInt32(dr["Cantidad"]);
                    oEntity.Lote = dr["Lote"].ToString().Trim();
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                    oEntity.IngDate = Bdl256.fnHelper.ConvertToDateTime(dr["IngDate"]);
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.Remito = dr["Remito"].ToString().Trim();
                    oEntity.Factura = dr["Factura"].ToString().Trim();
                    oEntity.CodBarras = dr["CodBarras"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    if (objReg.Pendientes)
                    {
                        if (oEntity.InfDate >= objReg.InfDate || oEntity.ProductID > 0)
                        {
                            oEntities.Add(oEntity);
                        }
                    }
                    else
                    {
                        oEntities.Add(oEntity);
                    }
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.ProdCliDesc));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsFox
        public List<EdlDRO.enProduct> GetProductsFox(int LaboratoryID, int DrugID,
            string SearchText, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
                DataTable dt = oDal.GetProductsFox(LaboratoryID, DrugID, SearchText, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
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

        #region GetProductsHos
        public List<EdlDRO.enProduct> GetProductsHos(int LaboratoryID, int DrugID,
            string SearchText, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
                DataTable dt = oDal.GetProductsHos(LaboratoryID, DrugID, SearchText, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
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
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                    oEntity.IngDate = Bdl256.fnHelper.ConvertToDateTime(dr["IngDate"]);
                    oEntity.AlfDate = Bdl256.fnHelper.ConvertToDateTime(dr["AlfDate"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.Remito = dr["Remito"].ToString().Trim();
                    oEntity.Factura = dr["Factura"].ToString().Trim();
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

        #region UpdProductsHos
        public string UpdProductsHos(Edl256.FullObservableCollection<EdlDRO.dgProductHosp> oCollection, string UserLog)
        {
            DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
            string RetVal = "";
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgProductHosp/dgProductHosp";
                RetVal = oDal.UpdProductsHos(XmlPath, XmlCollection, UserLog);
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


        #region GetProdCod90000
        public void GetProdCod90000(EdlDRO.cmRegProductsHosp objReg, string UserLog)
        {
            DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductHosp> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductHosp>();
                DataTable dt = oDal.GetProdCod90000(objReg.LaboratoryID, objReg.DrugID, objReg.Pendientes,
                    objReg.Relacionados, objReg.Nuevos, objReg.AlfaBeta, objReg.Revision, objReg.Discontinued, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductHosp oEntity = new EdlDRO.dgProductHosp();
                    oEntity.ProdCliID = Bdl256.fnHelper.ConvertToInt32(dr["ProdCliID"]);
                    oEntity.ProdCliDesc = dr["ProdCliDesc"].ToString().Trim();
                    oEntity.LabCliID = Bdl256.fnHelper.ConvertToInt32(dr["LabCliID"]);
                    oEntity.LabCliName = dr["LabCliName"].ToString().Trim();
                    oEntity.DrugCliID = Bdl256.fnHelper.ConvertToInt32(dr["DrugCliID"]);
                    oEntity.DrugCliName = dr["DrugCliName"].ToString().Trim();
                    oEntity.UnitsCli = Bdl256.fnHelper.ConvertToInt32(dr["UnitsCli"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.CodBarras = dr["CodBarras"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.ProdCliDesc));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsNue
        public List<EdlDRO.enProduct> GetProductsNue(int LaboratoryID, int DrugID,
            string SearchText, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
                DataTable dt = oDal.GetProductsNue(LaboratoryID, DrugID, SearchText, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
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
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.AlfDate = Bdl256.fnHelper.ConvertToDateTime(dr["AlfDate"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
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

        #region UpdProdCod90000
        public string UpdProdCod90000(Edl256.FullObservableCollection<EdlDRO.dgProductHosp> oCollection, string UserLog)
        {
            DalDRO.daRegProductsHosp oDal = new DalDRO.daRegProductsHosp();
            string RetVal = "";
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgProductHosp/dgProductHosp";
                RetVal = oDal.UpdProdCod90000(XmlPath, XmlCollection, UserLog);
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
