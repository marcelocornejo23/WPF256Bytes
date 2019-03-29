using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsPaymentsVarI : BrlERP.Finanzas.brFincBase
    {
        public brDocsPaymentsVarI()
        {
            _oDal = new DalERP.Finanzas.daPaymentsVarI();
        }

        #region GetExpensesDoc
        public void GetExpensesDoc(Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenses> oCollection,
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daPaymentsVarI oDal = new DalERP.Finanzas.daPaymentsVarI();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenses> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenses>();
                DataTable dt = oDal.GetExpensesDoc(DocTyp, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgExpenses oEntity = new EdlERP.Finanzas.dgExpenses();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AccountName));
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
            DalERP.Finanzas.daPaymentsVarE oDal = new DalERP.Finanzas.daPaymentsVarE();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTranT = XmlPath + "/TranTBook/dgTranTBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathExpenses = XmlPath + "/Expenses/dgExpenses";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathTranT, XmlPathCashs,
                    XmlPathEntry, XmlPathExpenses, UserLog);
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
            DalERP.Finanzas.daPaymentsVarE oDal = new DalERP.Finanzas.daPaymentsVarE();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathTranT = XmlPath + "/TranTBook/dgTranTBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathExpenses = XmlPath + "/Expenses/dgExpenses";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathTranT, XmlPathCashs,
                    XmlPathEntry, XmlPathExpenses, UserLog);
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