using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brDocsOrders : Brl256.brDocs
    {
        public brDocsOrders()
        {
            _oDal = new DalDRO.Ventas.daOrders();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmOrder oEntity = new EdlDRO.Ventas.cmOrder();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.PurchaseOrder = dr["PurchaseOrder"].ToString().Trim();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DesTyp = dr["DesTyp"].ToString().Trim();
                    oEntity.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                    oEntity.HighValue = Bdl256.fnHelper.ConvertToBool(dr["HighValue"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.NotDispatch = Bdl256.fnHelper.ConvertToBool(dr["NotDispatch"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    oEntity.FixCarrier = Bdl256.fnHelper.ConvertToBool(dr["FixCarrier"]);
                    oEntity.PrepMan = Bdl256.fnHelper.ConvertToBool(dr["PrepMan"]);
                    oEntity.POrdMan = Bdl256.fnHelper.ConvertToBool(dr["POrdMan"]);
                    oEntity.Reservar = Bdl256.fnHelper.ConvertToBool(dr["Reservar"]);
                    oEntity.Facturar = Bdl256.fnHelper.ConvertToBool(dr["Facturar"]);
                    oEntity.ResNum = Bdl256.fnHelper.ConvertToInt32(dr["ResNum"]);
                    oEntity.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                    oEntity.SisCauseID = Bdl256.fnHelper.ConvertToInt32(dr["SisCauseID"]);
                    oEntity.FileName = dr["FileName"].ToString().Trim();
                    oEntity.ShipNote = dr["ShipNote"].ToString().Trim();
                    oEntity.PerUtiMin = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMin"]);
                    oEntity.PerUtiSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiSug"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.InvDate = Bdl256.fnHelper.ConvertToDateTime(dr["InvDate"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();

                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();

                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                    oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShipDate"]);

                    oEntity.FacLet = dr["FacLet"].ToString().Trim();
                    oEntity.FacDoc = dr["FacDoc"].ToString().Trim();
                    oEntity.FacPto = Bdl256.fnHelper.ConvertToInt32(dr["FacPto"]);
                    oEntity.FacNum = Bdl256.fnHelper.ConvertToInt32(dr["FacNum"]);
                    oEntity.FacDate = Bdl256.fnHelper.ConvertToDateTime(dr["FacDate"]);
                    oEntity.FacStd = dr["FacStd"].ToString().Trim();

                    oEntity.DisNum = Bdl256.fnHelper.ConvertToInt32(dr["DisNum"]);
                    oEntity.DisDate = Bdl256.fnHelper.ConvertToDateTime(dr["DisDate"]);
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

        #region GetDetail
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Ventas.dgOrderDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Ventas.daOrders oDal = new DalDRO.Ventas.daOrders();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Ventas.dgOrderDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgOrderDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgOrderDetail oEntity = new EdlDRO.Ventas.dgOrderDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oEntity.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oEntity.QtyRes = Bdl256.fnHelper.ConvertToInt32(dr["QtyRes"]);
                    oEntity.QtyPro = Bdl256.fnHelper.ConvertToInt32(dr["QtyPro"]);
                    oEntity.QtyInv = Bdl256.fnHelper.ConvertToInt32(dr["QtyInv"]);
                    oEntity.Note = dr["Note"].ToString().Trim();

                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();

                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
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
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item).ThenBy(x => x.ProdDesc));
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
            DalDRO.Ventas.daOrders oDal = new DalDRO.Ventas.daOrders();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgOrderDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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
            DalDRO.Ventas.daOrders oDal = new DalDRO.Ventas.daOrders();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgOrderDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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

        #region GetStages
        public string GetStages(List<Edl256.cmStage> oCollection, int DocID, string UserLog)
        {
            string RetVal = "";
            oCollection.Clear();
            try
            {
                DalDRO.Ventas.daOrders oDal = new DalDRO.Ventas.daOrders();
                DataTable dt = oDal.GetStages(DocID, UserLog);
                if (dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];
                    RetVal = Edl256.Helper.StrZero(Convert.ToInt32(dr["WorkID"].ToString()), 10) +
                        Edl256.Helper.StrZero(Convert.ToInt32(dr["SisCauseID"].ToString()), 3) +
                         dr["SisCauseName"].ToString().Trim();
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["CreUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["ResUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["ResDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["ProUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["ProDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["PrnUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["PrnDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["PreUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["PreDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["UpdUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["ShiUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShiDate"])
                    });
                    oCollection.Add(new Edl256.cmStage()
                    {
                        UpdUser = dr["DelUser"].ToString().Trim(),
                        UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["DelDate"])
                    });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetDisNum
        public string GetDisNum(int DocID, int DisNum, DateTime DisDate, string UserLog)
        {
            string RetVal = "";
            try
            {
                DalDRO.Ventas.daOrders oDal = new DalDRO.Ventas.daOrders();
                DataTable dt = oDal.GetOrdersDisNum(DocID, DisNum, UserLog);
                if (dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];
                    int DisOrd = Bdl256.fnHelper.ConvertToInt32(dr["DisOrd"]);
                    RetVal = dr["ErrMsg"].ToString();
                    if (!string.IsNullOrEmpty(RetVal))
                    {
                        if (DocID == 0 || DocID > DisOrd)
                        {
                            if (DisNum == 0) RetVal = "DEBE INGRESAR EL NUMERO DE REMITO";
                            if (DisDate == DateTime.ParseExact("20010101", "yyyyMMdd", null))
                                RetVal = DisNum == 0 ? "DEBE INGRESAR EL NUMERO Y FECHA DEL REMITO" : "DEBE INGRESAR LA FECHA DEL REMITO";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }

    public class brOrdersSisCauses
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalDRO.Ventas.daOrdersSisCauses oDal = new DalDRO.Ventas.daOrdersSisCauses();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["SisCauseID"].ToString());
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
