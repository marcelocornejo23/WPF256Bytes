using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlERP.Finanzas
{
    public class brFincBase : Brl256.brDocs
    {
        #region GetDocsCashs
        public void GetDocsCashs(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsBook> oCollection, 
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsBook>();
                DataTable dt = oDal.GetDocsCashs(DocTyp, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsBook oEntity = new EdlERP.Finanzas.dgCashsBook();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.OrdNum = oEntity.CashID == 0 ? 1 : 0;
                    oEntity.DocTyp = DocTyp;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x=>x.Amount).ThenBy(x => x.OrdNum).ThenBy(x=>x.CashID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsChecT
        public void GetDocsChecT(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook> oCollection,
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook>();
                DataTable dt = oDal.GetDocsChecT(DocTyp, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecTBook oEntity = new EdlERP.Finanzas.dgChecTBook();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.IsLocked = Bdl256.fnHelper.ConvertToBool(dr["IsLocked"]);
                    oEntity.MsgLocked = dr["MsgLocked"].ToString().Trim();
                    oEntity.Own = Bdl256.fnHelper.ConvertToBool(dr["Own"]);
                    oEntity.Selected = true;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankName).ThenBy(x => x.CheckNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsChecP
        public void GetDocsChecP(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPBook> oCollection,
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPBook>();
                DataTable dt = oDal.GetDocsChecP(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecPBook oEntity = new EdlERP.Finanzas.dgChecPBook();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.IsLocked = Bdl256.fnHelper.ConvertToBool(dr["IsLocked"]);
                    oEntity.MsgLocked = dr["MsgLocked"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankName).ThenBy(x => x.CheckNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTranT
        public void GetDocsTranT(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook> oCollection,
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook>();
                DataTable dt = oDal.GetDocsTranT(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranTBook oEntity = new EdlERP.Finanzas.dgTranTBook();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankName).ThenBy(x => x.TTypeName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTranP
        public void GetDocsTranP(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPBook> oCollection,
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPBook>();
                DataTable dt = oDal.GetDocsTranP(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranPBook oEntity = new EdlERP.Finanzas.dgTranPBook();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.IsLocked = Bdl256.fnHelper.ConvertToBool(dr["IsLocked"]);
                    oEntity.MsgLocked = dr["MsgLocked"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankName).ThenBy(x => x.TTypeName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetChecT
        public EdlERP.Finanzas.dgChecTBook GetChecT(string Doc, int BankID, int CityID, string CheckNum, int CurrencyID, string UserLog)
        {
            EdlERP.Finanzas.dgChecTBook oEntity = new EdlERP.Finanzas.dgChecTBook();
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook>();
                DataTable dt = oDal.GetChecT(Doc, BankID, CityID, CheckNum, CurrencyID, UserLog);
                if(dt.Rows.Count>0)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.MsgInvalid = dr["MsgInvalid"].ToString().Trim();
                    oEntity.CustChecID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetChecP
        public EdlERP.Finanzas.dgChecPBook GetChecP(int BankID, string CheckNum, string UserLog)
        {
            EdlERP.Finanzas.dgChecPBook oEntity = new EdlERP.Finanzas.dgChecPBook();
            DalERP.Finanzas.daFincBase oDal = new DalERP.Finanzas.daFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPBook>();
                DataTable dt = oDal.GetChecP(BankID, CheckNum, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.MsgInvalid = dr["MsgInvalid"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
