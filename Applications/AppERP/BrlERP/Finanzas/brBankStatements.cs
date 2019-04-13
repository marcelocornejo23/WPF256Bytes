using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlERP.Finanzas
{
    public class brBankStatements : Brl256.brDocs
    {
        #region GetDocsBankBDocID
        public void GetDocsBankBDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "BankB";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCashDpBankID
        public void GetDocsCashsDpBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int BankID, int DocID, string Condition, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CashDp";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, DocID, Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Acre = Bdl256.fnHelper.ConvertToBool(dr["Acre"]);
                    oEntity.Rech = Bdl256.fnHelper.ConvertToBool(dr["Rech"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCashDpDate
        public void GetDocsCashsDpDate(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CashDp";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByDate(Type, BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCashDpDocID
        public void GetDocsCashsDpDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CashDp";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
