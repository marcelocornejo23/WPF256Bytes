using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Acreedores
{
    public class brDocsPayments : BrlERP.Finanzas.brFincBase
    {
        public brDocsPayments()
        {
            _oDal = new DalERP.Acreedores.daPayments();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.cmDocPayments oEntity = new EdlERP.Acreedores.cmDocPayments();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.SuppPayName = dr["SuppPayName"].ToString().Trim();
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

        #region GetParGanancias
        public void GetParGanancias(List<EdlERP.enParGanancias> oCollection, 
            int EntityID, int DocID, DateTime DocDate, string UserLog)
        {
            List<EdlERP.enParGanancias> oEntities = new List<EdlERP.enParGanancias>();
            try
            {
                DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
                DataTable dt = oDal.GetParGanancias(EntityID, DocID, Bdl256.fnHelper.DateToYYYYMMDD(DocDate), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enParGanancias oEntity = new EdlERP.enParGanancias();
                    oEntity.RetGciaID = Bdl256.fnHelper.ConvertToInt32(dr["RetGciaID"]);
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
                    oEntity.MinimoNoImponible = Bdl256.fnHelper.ConvertToDecimal(dr["MinimoNoImponible"]);
                    oEntity.MinimoRetencion = Bdl256.fnHelper.ConvertToDecimal(dr["MinimoRetencion"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.EscalaMinimo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMinimo"]);
                    oEntity.EscalaMaximo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMaximo"]);
                    oEntity.EscalaMontoFijo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMontoFijo"]);
                    oEntity.AmountPayM = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPayM"]);
                    oEntity.AmountRetM = Bdl256.fnHelper.ConvertToDecimal(dr["AmountRetM"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.RetGciaID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetParIngBrutos
        public void GetParIngBrutos(List<EdlERP.enParIngBrutos> oCollection,
            int EntityID, string UserLog)
        {
            List<EdlERP.enParIngBrutos> oEntities = new List<EdlERP.enParIngBrutos>();
            try
            {
                DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
                DataTable dt = oDal.GetParIngBrutos(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enParIngBrutos oEntity = new EdlERP.enParIngBrutos();
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.Coeficiente = Bdl256.fnHelper.ConvertToDecimal(dr["Coeficiente"]);
                    oEntity.ExcIniDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExcIniDate"]);
                    oEntity.ExcEndDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExcEndDate"]);
                    oEntity.ExcPercent = Bdl256.fnHelper.ConvertToDecimal(dr["ExcPercent"]);
                    oEntity.IMin1Ret = Bdl256.fnHelper.ConvertToDecimal(dr["IMin1Ret"]);
                    oEntity.IMin2Ret = Bdl256.fnHelper.ConvertToDecimal(dr["IMin2Ret"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.TaxID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetTaxes
        public void GetTaxes(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook> oCollection,
            int EntityID, int DocID, string UserLog)
        {
            Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook>();
            try
            {
                DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
                DataTable dt = oDal.GetTaxes(EntityID, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (Bdl256.fnHelper.ConvertToBool(dr["Active"]) || Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]) > 0)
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

        #region GetRetGanancias
        public void GetRetGanancias(List<EdlERP.cmRetPasGanancias> oCollection, 
            int DocID, string UserLog)
        {
            oCollection.Clear();
            List<EdlERP.cmRetPasGanancias> oEntities = new List<EdlERP.cmRetPasGanancias>();
            try
            {
                DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
                DataTable dt = oDal.GetRetGanancias(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmRetPasGanancias oEntity = new EdlERP.cmRetPasGanancias();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Comprobante = dr["Comprobante"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.PayPto = Bdl256.fnHelper.ConvertToInt32(dr["PayPto"]);
                    oEntity.PayNum = Bdl256.fnHelper.ConvertToInt32(dr["PayNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
                    oEntity.GciaInscName = dr["GciaInscName"].ToString().Trim();
                    oEntity.MinimoNoImponible = Bdl256.fnHelper.ConvertToDecimal(dr["MinimoNoImponible"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.GciaComm = Bdl256.fnHelper.ConvertToDecimal(dr["GciaComm"]);
                    oEntity.EscalaMinimo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMinimo"]);
                    oEntity.EscalaMaximo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMaximo"]);
                    oEntity.EscalaMontoFijo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMontoFijo"]);
                    oEntity.AmountPayM = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPayM"]);
                    oEntity.AmountRetM = Bdl256.fnHelper.ConvertToDecimal(dr["AmountRetM"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountRet = Bdl256.fnHelper.ConvertToDecimal(dr["AmountRet"]);
                    oEntity.AutoRetencion = Bdl256.fnHelper.ConvertToBool(dr["AutoRetencion"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetRetIngBrutos
        public void GetRetIngBrutos(List<EdlERP.cmRetPasIngBrutos> oCollection, 
            int DocID, string UserLog)
        {
            oCollection.Clear();
            List<EdlERP.cmRetPasIngBrutos> oEntities = new List<EdlERP.cmRetPasIngBrutos>();
            try
            {
                DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
                DataTable dt = oDal.GetRetIngBrutos(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmRetPasIngBrutos oEntity = new EdlERP.cmRetPasIngBrutos();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.Comprobante = dr["Comprobante"].ToString().Trim();
                    oEntity.RetProvinceID = dr["RetProvinceID"].ToString().Trim();
                    oEntity.RetProvinceName = dr["RetProvinceName"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.PayPto = Bdl256.fnHelper.ConvertToInt32(dr["PayPto"]);
                    oEntity.PayNum = Bdl256.fnHelper.ConvertToInt32(dr["PayNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBTypeName = dr["IngBTypeName"].ToString().Trim();
                    oEntity.Minimo = Bdl256.fnHelper.ConvertToDecimal(dr["Minimo"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.Coeficiente = Bdl256.fnHelper.ConvertToDecimal(dr["Coeficiente"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountRet = Bdl256.fnHelper.ConvertToDecimal(dr["AmountRet"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAccountsPen
        public void GetAccountsPen(Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oCollection,
            int SupplierID, bool FlagPay, int DocID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Finanzas.dgInvoices> oColPagado = new List<EdlERP.Finanzas.dgInvoices>();
            oColPagado.AddRange(oCollection);
            DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices>();
                DataTable dt = oDal.GetAccountsPen(SupplierID, FlagPay, DocID,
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
                        oEntity.Note = dr["Note"].ToString().Trim();
                        oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                        oEntity.RecDate = Bdl256.fnHelper.ConvertToDateTime(dr["RecDate"]);
                        oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                        oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                        oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                        oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                        oEntity.AmountIvc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIvc"]);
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
            DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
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
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.RecDate = Bdl256.fnHelper.ConvertToDateTime(dr["RecDate"]);
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                    oEntity.AmountPag = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPag"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.AmountIvc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIvc"]);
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
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)oEntity;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)obj.Entity;
            obj.Entity = null;
            DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecP = XmlPath + "/ChecPBook/dgChecPBook";
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTaxes = XmlPath + "/TaxesBook/dgTaxesBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathAccRel = XmlPath + "/AccRel/enAccRel";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathRetGanancias = XmlPath + "/RetGanancias/cmRetPasGanancias";
                string XmlPathRetIngBrutos = XmlPath + "/RetIngBrutos/cmRetPasIngBrutos";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathChecP, XmlPathTranP, XmlPathChecT,
                    XmlPathTaxes, XmlPathCashs,
                    XmlPathAccRel, XmlPathEntry,
                    XmlPathRetGanancias, XmlPathRetIngBrutos,
                    UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                obj.Entity = oSupplier;
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)oEntity;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)obj.Entity;
            obj.Entity = null;
            DalERP.Acreedores.daPayments oDal = new DalERP.Acreedores.daPayments();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecP = XmlPath + "/ChecPBook/dgChecPBook";
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTaxes = XmlPath + "/TaxesBook/dgTaxesBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathAccRel = XmlPath + "/AccRel/enAccRel";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathRetGanancias = XmlPath + "/RetGanancias/cmRetPasGanancias";
                string XmlPathRetIngBrutos = XmlPath + "/RetIngBrutos/cmRetPasIngBrutos";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathChecP, XmlPathTranP, XmlPathChecT,
                    XmlPathTaxes, XmlPathCashs,
                    XmlPathAccRel, XmlPathEntry,
                    XmlPathRetGanancias, XmlPathRetIngBrutos,
                    UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                obj.Entity = oSupplier;
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}
