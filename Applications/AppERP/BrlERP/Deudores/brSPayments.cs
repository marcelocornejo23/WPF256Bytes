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
                    if (Bdl256.fnHelper.ConvertToBool(dr["Active"]))
                    {
                        EdlERP.Finanzas.dgTaxesBook oEntity = new EdlERP.Finanzas.dgTaxesBook();
                        oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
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

        #region GetAccountsPen
        public void GetAccountsPen(Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oCollection, 
            int CustomerID, int InvTypeID , DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices>();
                DataTable dt = oDal.GetAccountsPen(CustomerID, InvTypeID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgInvoices oEntity = new EdlERP.Finanzas.dgInvoices();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ExpDate).ThenBy(x=>x.Doc));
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
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ExpDate).ThenBy(x => x.Doc));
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
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTranT = XmlPath + "/TranTBook/dgTranTBook";
                string XmlPathTaxes = XmlPath + "/TaxesBook/dgTaxesBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathInvoices = XmlPath + "/Invoices/dgInvoices";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathTranT,
                    XmlPathTaxes, XmlPathCashs,
                    XmlPathEntry, XmlPathInvoices, UserLog);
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
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTranT = XmlPath + "/TranTBook/dgTranTBook";
                string XmlPathTaxes = XmlPath + "/TaxesBook/dgTaxesBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathInvoices = XmlPath + "/Invoices/dgInvoices";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathTranT,
                    XmlPathTaxes, XmlPathCashs,
                    XmlPathEntry, XmlPathInvoices, UserLog);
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
    }
}
