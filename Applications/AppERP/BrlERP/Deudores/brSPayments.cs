using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brDocsPayments : BrlERP.Finanzas.brFincBase
    {
        public brDocsPayments()
        {
            _oDal = new DalERP.Deudores.daPayments();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmDocPayments oEntity = new EdlERP.Deudores.cmDocPayments();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.PrvNum = Bdl256.fnHelper.ConvertToInt32(dr["PrvNum"]);
                    oEntity.PrvDate = Bdl256.fnHelper.ConvertToDateTime(dr["PrvDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.CustPayName = dr["CustPayName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountVar = Bdl256.fnHelper.ConvertToDecimal(dr["AmountVar"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteHeader = dr["NoteHeader"].ToString().Trim();
                    oEntity.NoteFooter = dr["NoteFooter"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Closed = Bdl256.fnHelper.ConvertToBool(dr["Closed"]);
                    //oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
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

        #region GetTaxes
        public void GetTaxes(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook> oCollection,
            int EntityID, int DocID, string UserLog)
        {
            Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook>();
            try
            {
                DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
                DataTable dt = oDal.GetTaxes(EntityID, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (Bdl256.fnHelper.ConvertToBool(dr["Active"]) || Bdl256.fnHelper.ConvertToDecimal(dr["Amount"])>0)
                    {
                        EdlERP.Finanzas.dgTaxesBook oEntity = new EdlERP.Finanzas.dgTaxesBook();
                        oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                        oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                        oEntity.TaxName = dr["TaxName"].ToString().Trim();
                        oEntity.ShortName = dr["ShortName"].ToString().Trim().ToUpper();
                        oEntity.AccountID = dr["AccountID"].ToString().Trim();
                        oEntity.AccountName = dr["AccountName"].ToString().Trim();
                        oEntity.Coeficiente = Bdl256.fnHelper.ConvertToDecimal(dr["Coeficiente"]);
                        oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                        oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                        oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                        oEntities.Add(oEntity);
                    }
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ShortName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetRetenciones
        public void GetRetenciones(Edl256.FullObservableCollection<EdlERP.Finanzas.dgRetencionesAct> oCollection,
            int DocID, string UserLog)
        {
            Edl256.FullObservableCollection<EdlERP.Finanzas.dgRetencionesAct> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgRetencionesAct>();
            try
            {
                DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
                DataTable dt = oDal.GetRetenciones(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgRetencionesAct oEntity = new EdlERP.Finanzas.dgRetencionesAct();
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = dr["DocNum"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ShortName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAccountsPen
        public void GetAccountsPen(Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oCollection,
            int CustomerID, bool FlagPay, int DocID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Finanzas.dgInvoices> oColPagado = new List<EdlERP.Finanzas.dgInvoices>();
            oColPagado.AddRange(oCollection);
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices>();
                DataTable dt = oDal.GetAccountsPen(CustomerID, FlagPay, DocID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgInvoices oEntity = new EdlERP.Finanzas.dgInvoices();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    bool addItem = true;
                    foreach (EdlERP.Finanzas.dgInvoices item in oColPagado)
                    {
                        if (item.DocID == oEntity.DocID)
                        {
                            addItem = false;
                            break;
                        }
                    }
                    if (addItem)
                    {
                        oEntity.Doc = dr["Doc"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Note = "";
                        //dr["Note"].ToString().Trim();
                        oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                        oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                        oEntity.RecDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                        oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                        oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                        oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                        oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                        oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                        oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                        oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                        oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                        oEntities.Add(oEntity);
                    }
                }
                oEntities.AddRange(oColPagado);
                oCollection.Clear();
                oCollection.AddRange(oEntities.OrderBy(x => x.DueDate).ThenBy(x => x.Doc));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAccountsDoc
        public void GetAccountsDoc(Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices>();
                DataTable dt = oDal.GetAccountsDoc(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgInvoices oEntity = new EdlERP.Finanzas.dgInvoices();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.Note = "";
                    //dr["Note"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.RecDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                    oEntity.AmountPag = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPag"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DueDate).ThenBy(x => x.Doc));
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
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)oEntity;
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)obj.Entity;
            obj.Entity = null;
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTranT = XmlPath + "/TranTBook/dgTranTBook";
                string XmlPathTaxes = XmlPath + "/TaxesBook/dgTaxesBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathAccRel = XmlPath + "/AccRel/enAccRel";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathRetenciones = XmlPath + "/Retenciones/dgRetencionesAct";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathTranT,
                    XmlPathTaxes, XmlPathCashs,
                    XmlPathAccRel, XmlPathEntry,
                    XmlPathRetenciones, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                obj.Entity = oCustomer;
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)oEntity;
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)obj.Entity;
            obj.Entity = null;
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTranT = XmlPath + "/TranTBook/dgTranTBook";
                string XmlPathTaxes = XmlPath + "/TaxesBook/dgTaxesBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathAccRel = XmlPath + "/AccRel/enAccRel";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathRetenciones = XmlPath + "/Retenciones/dgRetencionesAct";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathTranT,
                    XmlPathTaxes, XmlPathCashs,
                    XmlPathAccRel, XmlPathEntry,
                    XmlPathRetenciones, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                obj.Entity = oCustomer;
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}
