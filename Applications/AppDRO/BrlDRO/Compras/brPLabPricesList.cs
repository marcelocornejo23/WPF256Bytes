using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brPLabPricesList
    {
        #region GetList
        public List<EdlDRO.Compras.enPLabPricesList> GetList(string UserLog)
        {
            List<EdlDRO.Compras.enPLabPricesList> oEntities = new List<EdlDRO.Compras.enPLabPricesList>();
            try
            {
                DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enPLabPricesList oEntity = new EdlDRO.Compras.enPLabPricesList();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.ListNum = dr["ListNum"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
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

    public class brPLabPricesProd
    {
        #region GetList
        public List<EdlDRO.enProduct> GetList(int LaboratoryID, string SearchText, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daPLabPricesProd oDal = new DalDRO.daPLabPricesProd();
                DataTable dt = oDal.GetList(LaboratoryID, SearchText, UserLog);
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
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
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
    public class brDocsPLabPricesList : Brl256.brINPC
    {
        public brDocsPLabPricesList()
        {
            _oDal = new DalDRO.daPLabPricesList();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmPLabPricesList oEntity = new EdlDRO.Compras.cmPLabPricesList();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.ListNum = dr["ListNum"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.LListName = dr["LListName"].ToString().Trim();
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.PListName = dr["PListName"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Formula = dr["Formula"].ToString().Trim();
                    oEntity.LListNote = dr["LListNote"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.LastRecord = Bdl256.fnHelper.ConvertToBoolean(dr["LastRecord"]);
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

        #region GetDocLabPricesListProducts
        public void GetDocLabPricesListProducts(Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oCollection, int DocID, string UserLog)
        {
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts>();
                DataTable dt = oDal.GetDocLabPricesListProducts(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgLabPricesListProducts oEntity = new EdlDRO.Compras.dgLabPricesListProducts();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.LabProdID = Bdl256.fnHelper.ConvertToInt32(dr["LabProdID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfaBetaID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.LabCode = dr["LabCode"].ToString().Trim();
                    oEntity.DisCode = dr["DisCode"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.LabProduct = dr["LabProduct"].ToString().Trim();
                    oEntity.LabDetail = dr["LabDetail"].ToString().Trim();
                    oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr["UnitPack"]);
                    oEntity.PricePubSI = Bdl256.fnHelper.ConvertToDecimal(dr["PricePubSI"]);
                    oEntity.PricePubCI = Bdl256.fnHelper.ConvertToDecimal(dr["PricePubCI"]);
                    oEntity.PriceDroSI = Bdl256.fnHelper.ConvertToDecimal(dr["PriceDroSI"]);
                    oEntity.PriceDroCI = Bdl256.fnHelper.ConvertToDecimal(dr["PriceDroCI"]);
                    oEntity.PricePurSI = Bdl256.fnHelper.ConvertToDecimal(dr["PricePurSI"]);
                    oEntity.PricePurCI = Bdl256.fnHelper.ConvertToDecimal(dr["PricePurCI"]);
                    oEntity.PriceUniSI = Bdl256.fnHelper.ConvertToDecimal(dr["PriceUniSI"]);
                    oEntity.PriceUniCI = Bdl256.fnHelper.ConvertToDecimal(dr["PriceUniCI"]);
                    oEntity.PriceUnlSI = Bdl256.fnHelper.ConvertToDecimal(dr["PriceUnlSI"]);
                    oEntity.PriceUnlCI = Bdl256.fnHelper.ConvertToDecimal(dr["PriceUnlCI"]);
                    oEntity.ImpInt = Bdl256.fnHelper.ConvertToDecimal(dr["Iva"]);
                    oEntity.ImpInt = Bdl256.fnHelper.ConvertToDecimal(dr["ImpInt"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.DatAdic = dr["DatAdic"].ToString().Trim();
                    oEntity.DatVar1 = dr["DatVar1"].ToString().Trim();
                    oEntity.DatVar2 = dr["DatVar2"].ToString().Trim();
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.IvaExento = Bdl256.fnHelper.ConvertToBool(dr["IvaExento"]);
                    oEntity.PPriceLis = Bdl256.fnHelper.ConvertToDecimal(dr["PPriceLis"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.PDisc4 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc4"]);
                    oEntity.PQtyIng = Bdl256.fnHelper.ConvertToInt32(dr["PQtyIng"]);
                    oEntity.PQtyPay = Bdl256.fnHelper.ConvertToInt32(dr["PQtyPay"]);
                    oEntity.PPriceFix = Bdl256.fnHelper.ConvertToDecimal(dr["PPriceFix"]);
                    oEntity.LPriceLis = Bdl256.fnHelper.ConvertToDecimal(dr["LPriceLis"]);
                    oEntity.LDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc1"]);
                    oEntity.LDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc2"]);
                    oEntity.LDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc3"]);
                    oEntity.LDisc4 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc4"]);
                    oEntity.LQtyIng = Bdl256.fnHelper.ConvertToInt32(dr["LQtyIng"]);
                    oEntity.LQtyPay = Bdl256.fnHelper.ConvertToInt32(dr["LQtyPay"]);
                    oEntity.LPriceFix = Bdl256.fnHelper.ConvertToDecimal(dr["LPriceFix"]);
                    oEntity.UpdPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdPrice"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocLabPricesListColsDefs
        public void GetDocLabPricesListColsDefs(List<EdlDRO.enPLabPriceListCol> oCollection, int DocID, string UserLog)
        {
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                List<EdlDRO.enPLabPriceListCol> oEntities = new List<EdlDRO.enPLabPriceListCol>();
                DataTable dt = oDal.GetDocLabPricesListColsDefs(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enPLabPriceListCol oEntity = new EdlDRO.enPLabPriceListCol();
                    oEntity.ColID = Bdl256.fnHelper.ConvertToInt32(dr["ColID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Descrip = dr["Descrip"].ToString().Trim();
                    oEntity.LabName = dr["LabName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.ColWid = Bdl256.fnHelper.ConvertToInt32(dr["ColWid"]);
                    oEntity.ColOrd = Bdl256.fnHelper.ConvertToInt32(dr["ColOrd"]);
                    oEntity.ColNro = oEntity.ColOrd != 0 ? oEntity.ColOrd : 0;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ColID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Products/dgLabPricesListProducts";
                string XmlPathColDef = XmlPath + "/ColsDefs/enPLabPriceListCol";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, XmlPathColDef, UserLog);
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
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Products/dgLabPricesListProducts";
                string XmlPathColDef = XmlPath + "/ColsDefs/enPLabPriceListCol";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, XmlPathColDef, UserLog);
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

        #region GetLabPricesListExcel
        public void GetLabPricesListExcel(Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oCollection, string FileName,
            List<EdlDRO.enPLabPriceListCol> ListCols)
        {
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts>();
                DataTable dt = oDal.GetLabPricesListExcel(FileName);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgLabPricesListProducts oEntity = new EdlDRO.Compras.dgLabPricesListProducts();
                    for (int i = 0; i < ListCols.Count; i++)
                    {
                        int ColNro = ListCols[i].ColNro - 1;
                        switch (ListCols[i].ColID)
                        {
                            case 1:
                                oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr[ColNro]);
                                break;
                            case 2:
                                oEntity.LabCode = dr[ColNro].ToString().Trim();
                                break;
                            case 3:
                                oEntity.DisCode = dr[ColNro].ToString().Trim();
                                break;
                            case 4:
                                oEntity.BarCode = dr[ColNro].ToString().Trim();
                                break;
                            case 5:
                                oEntity.Troquel = dr[ColNro].ToString().Trim();
                                break;
                            case 6:
                                oEntity.Gtin = dr[ColNro].ToString().Trim();
                                break;
                            case 7:
                                oEntity.Certificate = dr[ColNro].ToString().Trim().Replace(",", "").Replace(".", "");
                                break;
                            case 8:
                                oEntity.LabProduct = dr[ColNro].ToString().Trim();
                                break;
                            case 9:
                                oEntity.LabDetail = dr[ColNro].ToString().Trim();
                                break;
                            case 10:
                                oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr[ColNro]);
                                break;
                            case 11:
                                oEntity.PriceDroSI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 12:
                                oEntity.PriceDroCI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 13:
                                oEntity.PricePubSI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 14:
                                oEntity.PricePubCI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 15:
                                oEntity.PricePurSI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 16:
                                oEntity.PricePurCI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 17:
                                oEntity.PriceUniSI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 18:
                                oEntity.PriceUniCI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 19:
                                oEntity.PriceUnlSI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 20:
                                oEntity.PriceUnlCI = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 21:
                                if (ListCols[i].Note == "31.03")
                                {
                                    oEntity.LDisc1 = (decimal)31.03;
                                }
                                else
                                {
                                    oEntity.LDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                    if (oEntity.LDisc1 > 0 & oEntity.LDisc1 < 1)
                                    {
                                        oEntity.LDisc1 = oEntity.LDisc1 * 100;
                                    }
                                    if (oEntity.LDisc1 < 0)
                                    {
                                        oEntity.LDisc1 = oEntity.LDisc1 * -1;
                                    }
                                }
                                break;
                            case 22:
                                oEntity.LDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                if (oEntity.LDisc2 > 0 & oEntity.LDisc2 < 1)
                                {
                                    oEntity.LDisc2 = oEntity.LDisc2 * 100;
                                }
                                if (oEntity.LDisc2 < 0)
                                {
                                    oEntity.LDisc2 = oEntity.LDisc2 * -1;
                                }
                                break;
                            case 23:
                                oEntity.LDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                if (oEntity.LDisc3 > 0 & oEntity.LDisc3 < 1)
                                {
                                    oEntity.LDisc3 = oEntity.LDisc3 * 100;
                                }
                                if (oEntity.LDisc3 < 0)
                                {
                                    oEntity.LDisc3 = oEntity.LDisc3 * -1;
                                }
                                break;
                            case 24:
                                oEntity.LDisc4 = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                if (oEntity.LDisc4 > 0 & oEntity.LDisc4 < 1)
                                {
                                    oEntity.LDisc4 = oEntity.LDisc4 * 100;
                                }
                                if (oEntity.LDisc4 < 0)
                                {
                                    oEntity.LDisc4 = oEntity.LDisc4 * -1;
                                }
                                break;
                            case 25:
                                oEntity.Iva = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 26:
                                oEntity.ImpInt = Bdl256.fnHelper.ConvertToDecimal(dr[ColNro]);
                                break;
                            case 27:
                                oEntity.DatAdic = dr[ColNro].ToString().Trim();
                                break;
                            case 28:
                                string QtyIng = "";
                                string QtyPay = "";
                                string QtyOfe = dr[ColNro].ToString().Trim().ToUpper();
                                if (QtyOfe.Contains("X"))
                                {
                                    QtyIng = QtyOfe.Substring(0, QtyOfe.IndexOf("X"));
                                    if (QtyOfe.IndexOf("X") < QtyOfe.Length)
                                    {
                                        QtyPay = QtyOfe.Substring(QtyOfe.IndexOf("X") + 1, QtyOfe.Length - QtyOfe.IndexOf("X") - 1);
                                    }
                                }
                                oEntity.LQtyIng = Bdl256.fnHelper.ConvertToInt32(QtyIng);
                                oEntity.LQtyPay = Bdl256.fnHelper.ConvertToInt32(QtyPay);
                                if (oEntity.LQtyPay == 0) oEntity.LQtyPay = oEntity.LQtyIng;
                                break;
                            case 30:
                                oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr[ColNro]);
                                break;
                            case 31:
                                oEntity.Note = dr[ColNro].ToString().Trim();
                                break;
                            case 32:
                                //discontinuado, no se lee la columna, se carga en la pantalla
                                break;
                            case 33:
                                //iva exento, no se lee la columna, se carga en la pantalla
                                break;
                            case 34:
                                oEntity.DatVar1 = dr[ColNro].ToString().Trim();
                                break;
                            case 35:
                                oEntity.DatVar2 = dr[ColNro].ToString().Trim();
                                break;
                            case 36:
                                //codigo de producto no se lee, se utiliza codigo laboratorio o de distribuidora
                                break;
                        }
                    }
                    bool Codigo = false;
                    bool Produc = false;
                    bool Precio = false;
                    if ((!String.IsNullOrEmpty(oEntity.BarCode) ? Edl256.Helper.IsNumeric(oEntity.BarCode) : false) ||
                        (!String.IsNullOrEmpty(oEntity.LabCode) ? true : false) ||
                        (!String.IsNullOrEmpty(oEntity.DisCode) ? true : false) ||
                        (!String.IsNullOrEmpty(oEntity.Gtin) ? Edl256.Helper.IsNumeric(oEntity.Gtin) : false) ||
                        (!String.IsNullOrEmpty(oEntity.Certificate) ? Edl256.Helper.IsNumeric(oEntity.Certificate) : false) ||
                        (!String.IsNullOrEmpty(oEntity.Troquel) ? Edl256.Helper.IsNumeric(oEntity.Troquel) : false) ||
                        oEntity.AlfaBetaID != 0)
                    {
                        Codigo = true;
                    }
                    //NOTA EXIGE NOMBRE Y PRESENTACION DEL PRODUCTO ANTE AUSENCIA DE CODIGOS
                    if (!string.IsNullOrEmpty(oEntity.LabProduct)) //& !string.IsNullOrEmpty(oEntity.LabDetail))
                    {
                        Produc = true;
                    }
                    if (Codigo ||
                        oEntity.PriceDroSI != 0 || oEntity.PriceDroCI != 0 ||
                        oEntity.PricePubSI != 0 || oEntity.PricePubCI != 0 ||
                        oEntity.PricePurSI != 0 || oEntity.PricePurCI != 0 ||
                        oEntity.PriceUniSI != 0 || oEntity.PriceUniCI != 0 ||
                        oEntity.PriceUnlSI != 0 || oEntity.PriceUnlCI != 0 ||
                        oEntity.LDisc1 != 0 || oEntity.LDisc2 != 0 ||
                        oEntity.LDisc3 != 0 || oEntity.LDisc4 != 0)
                    {
                        Precio = true;
                    }
                    if (Codigo || (Produc & Precio))
                    {
                        oEntities.Add(oEntity);
                    }
                }
                for (int i = 0; i < oEntities.Count; i++)
                {
                    oEntities[i].Item = i + 1;
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetLabPricesListPFile
        public List<EdlDRO.Compras.enLabPricesListProd> GetLabPricesListPFile(int PListID, List<EdlDRO.Compras.enLabPricesListLab> oCollection)
        {
            List<EdlDRO.Compras.enLabPricesListProd> oEntities = new List<EdlDRO.Compras.enLabPricesListProd>();
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnLabPricesListLab/enLabPricesListLab";
                DataTable dt = oDal.GetLabPricesListPFile(PListID, XmlPath, XmlCollection);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enLabPricesListProd oEntity = new EdlDRO.Compras.enLabPricesListProd();
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfaBetaID"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.PriceLis = Bdl256.fnHelper.ConvertToDecimal(dr["PriceLis"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.Disc3 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc3"]);
                    oEntity.Disc4 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc4"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyPay = Bdl256.fnHelper.ConvertToInt32(dr["QtyPay"]);
                    oEntity.PriceFix = Bdl256.fnHelper.ConvertToDecimal(dr["PriceFix"]);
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

        #region GetLabPricesListPNote
        public void GetLabPricesListPNote(int LaboratoryID, int LListID, 
            Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oCollection, string UserLog)
        {
            List<EdlDRO.Compras.dgLabPricesListProducts> oEntities = new List<EdlDRO.Compras.dgLabPricesListProducts>();
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                DataTable dt = oDal.GetLabPricesListPNote(LaboratoryID, LListID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgLabPricesListProducts oEntity = new EdlDRO.Compras.dgLabPricesListProducts();
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfaBetaID"]);
                    oEntity.LabCode = dr["LabCode"].ToString().Trim();
                    oEntity.DisCode = dr["DisCode"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.LabProduct = dr["LabProduct"].ToString().Trim();
                    oEntity.LabDetail = dr["LabDetail"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                foreach (EdlDRO.Compras.dgLabPricesListProducts item in oEntities)
                {
                    //foreach (EdlDRO.Compras.dgLabPricesListProducts itep in oCollection.Where(x=>x.AlfaBetaID==item.AlfaBetaID &
                    //    x.LabCode==item.LabCode & x.DisCode==item.DisCode & x.BarCode==item.BarCode &
                    //    x.Troquel==item.Troquel & x.Gtin==item.Gtin & x.LabProduct==item.LabProduct & x.LabDetail==item.LabDetail))
                    foreach (EdlDRO.Compras.dgLabPricesListProducts itep in oCollection.Where(x => x.LabProduct == item.LabProduct & x.LabDetail == item.LabDetail))
                    {
                        itep.Note = item.Note;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetLabPricesListProds
        public void GetLabPricesListProds(Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oCollection, int LaboratoryID, int PListID)
        {
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgLabPricesListProducts>();
                DataTable dt = oDal.GetLabPricesListProds(LaboratoryID, PListID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgLabPricesListProducts oEntity = new EdlDRO.Compras.dgLabPricesListProducts();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LabProduct = dr["ProductName"].ToString().Trim();
                    oEntity.LabDetail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfaBetaID"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.PricePubCI = Bdl256.fnHelper.ConvertToDecimal(dr["PPriceLis"]);
                    oEntity.PPriceLis = Bdl256.fnHelper.ConvertToDecimal(dr["PPriceLis"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.PDisc4 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc4"]);
                    oEntity.PQtyIng = Bdl256.fnHelper.ConvertToInt32(dr["PQtyIng"]);
                    oEntity.PQtyPay = Bdl256.fnHelper.ConvertToInt32(dr["PQtyPay"]);
                    oEntity.PPriceFix = Bdl256.fnHelper.ConvertToDecimal(dr["PPriceFix"]);
                    oEntity.PricePubCI = oEntity.PPricePur;
                    oEntity.PriceUniCI = oEntity.PPriceUni;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x => x.Detail));
                for (int i = 0; i < oCollection.Count; i++)
                {
                    oCollection[i].Item = i + 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion        

        #region GetLabPricesListCols
        public void GetLabPricesListCols(List<EdlDRO.enPLabPriceListCol> oCollection)
        {
            DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
            try
            {
                List<EdlDRO.enPLabPriceListCol> oEntities = new List<EdlDRO.enPLabPriceListCol>();
                DataTable dt = oDal.GetLabPricesListCols();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enPLabPriceListCol oEntity = new EdlDRO.enPLabPriceListCol();
                    oEntity.ColID = Bdl256.fnHelper.ConvertToInt32(dr["ColID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Descrip = dr["Descrip"].ToString().Trim();
                    oEntity.ColWid = Bdl256.fnHelper.ConvertToInt32(dr["ColWid"]);
                    oEntity.ColOrd = Bdl256.fnHelper.ConvertToInt32(dr["ColOrd"]);
                    oEntity.ColNro = oEntity.ColOrd != 0 ? oEntity.ColOrd : 0;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion        

        #region GetLaboratoriesList
        public List<EdlDRO.AlfaBeta.enLaboratory> GetLaboratoriesList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enLaboratory> oEntities = new List<EdlDRO.AlfaBeta.enLaboratory>();
            try
            {
                DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
                DataTable dt = oDal.GetLaboratoriesList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enLaboratory oEntity = new EdlDRO.AlfaBeta.enLaboratory();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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
