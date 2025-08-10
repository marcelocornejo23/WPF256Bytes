

using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brBankAccounts
    {
        #region GetList
        public List<EdlERP.enBankAccount> GetList(string UserLog)
        {
            List<EdlERP.enBankAccount> oEntities = new List<EdlERP.enBankAccount>();
            try
            {
                DalERP.daBankAccounts oDal = new DalERP.daBankAccounts();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBankAccount oEntity = new EdlERP.enBankAccount();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.BTypeID = Convert.ToInt32(dr["BTypeID"].ToString());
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

        #region GetList
        public List<EdlERP.enBankAccount> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enBankAccount> oEntities = new List<EdlERP.enBankAccount>();
            try
            {
                DalERP.daBankAccounts oDal = new DalERP.daBankAccounts();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBankAccount oEntity = new EdlERP.enBankAccount();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.CBU = dr["CBU"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AccPDebID = dr["AccPDebID"].ToString().Trim();
                    oEntity.AccPDebName = dr["AccPDebName"].ToString().Trim();
                    oEntity.AccPCreID = dr["AccPCreID"].ToString().Trim();
                    oEntity.AccPCreName = dr["AccPCreName"].ToString().Trim();
                    oEntity.AccPTraID = dr["AccPTraID"].ToString().Trim();
                    oEntity.AccPTraName = dr["AccPTraName"].ToString().Trim();
                    oEntity.AccPTreID = dr["AccPTreID"].ToString().Trim();
                    oEntity.AccPTreName = dr["AccPTreName"].ToString().Trim();
                    oEntity.CurrencyID = Convert.ToInt32(dr["CurrencyID"].ToString());
                    oEntity.Hsa = Convert.ToInt32(dr["Hsa"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.BTypeName = dr["BTypeName"].ToString().Trim();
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

    public class brCrudBankAccounts : Brl256.brINPC
    {
        public brCrudBankAccounts()
        {
            _oDal = new DalERP.daBankAccounts();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBankAccount oEntity = new EdlERP.cmBankAccount();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBoolean(dr["Idc"]);
                    oEntity.SirCreb = Bdl256.fnHelper.ConvertToBoolean(dr["SirCreb"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.BTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BTypeID"]);
                    oEntity.BTypeName = dr["BTypeName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AccPDebID = dr["AccPDebID"].ToString().Trim();
                    oEntity.AccPDebName = dr["AccPDebName"].ToString().Trim();
                    oEntity.AccPCreID = dr["AccPCreID"].ToString().Trim();
                    oEntity.AccPCreName = dr["AccPCreName"].ToString().Trim();
                    oEntity.AccPTraID = dr["AccPTraID"].ToString().Trim();
                    oEntity.AccPTraName = dr["AccPTraName"].ToString().Trim();
                    oEntity.AccPTreID = dr["AccPTreID"].ToString().Trim();
                    oEntity.AccPTreName = dr["AccPTreName"].ToString().Trim();
                    oEntity.CBU = dr["CBU"].ToString().Trim();
                    oEntity.AliasCBU = dr["AliasCBU"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.Hsa = Bdl256.fnHelper.ConvertToInt32(dr["Hsa"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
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

        #region GetExpenses
        public void GetExpenses(Edl256.FullObservableCollection<EdlERP.dgBankExpRel> oCollection, int EntityID, string UserLog)
        {
            DalERP.daBankAccounts oDal = new DalERP.daBankAccounts();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgBankExpRel> oEntities = new Edl256.FullObservableCollection<EdlERP.dgBankExpRel>();
                DataTable dt = oDal.GetExpenses(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgBankExpRel oEntity = new EdlERP.dgBankExpRel();
                    oEntity.EntityID = EntityID;
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.BExpName = dr["BExpName"].ToString().Trim();
                    oEntity.Amount = Convert.ToDecimal(dr["Amount"].ToString());
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BExpName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daBankAccounts oDal = new DalERP.daBankAccounts();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathExpenses = XmlPath + "/Expenses/dgExpenses";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathExpenses, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public new int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daBankAccounts oDal = new DalERP.daBankAccounts();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathExpenses = XmlPath + "/Expenses/dgBankExpRel";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathExpenses, UserLog);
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

    public class brDocBankAccounts : Brl256.brDocEnt
    {
        public brDocBankAccounts()
        {
            _oDal = new DalERP.daDocBankAccounts();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlERP.cmBankAccount oEntity = new EdlERP.cmBankAccount();
            try
            {
                string Condition = "BankID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                DataRow dr = dt.Rows[0];
                if (dr != null)
                {
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBoolean(dr["Idc"]);
                    oEntity.SirCreb = Bdl256.fnHelper.ConvertToBoolean(dr["SirCreb"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.BTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BTypeID"]);
                    oEntity.BTypeName = dr["BTypeName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AccPDebID = dr["AccPDebID"].ToString().Trim();
                    oEntity.AccPDebName = dr["AccPDebName"].ToString().Trim();
                    oEntity.AccPCreID = dr["AccPCreID"].ToString().Trim();
                    oEntity.AccPCreName = dr["AccPCreName"].ToString().Trim();
                    oEntity.AccPTraID = dr["AccPTraID"].ToString().Trim();
                    oEntity.AccPTraName = dr["AccPTraName"].ToString().Trim();
                    oEntity.AccPTreID = dr["AccPTreID"].ToString().Trim();
                    oEntity.AccPTreName = dr["AccPTreName"].ToString().Trim();
                    oEntity.CBU = dr["CBU"].ToString().Trim();
                    oEntity.AliasCBU = dr["AliasCBU"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.Hsa = Bdl256.fnHelper.ConvertToInt32(dr["Hsa"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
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
    public class brTaxesBank
    {
        #region GetList
        public List<EdlERP.enTaxes> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.enTaxes> oEntities = new List<EdlERP.enTaxes>();
            try
            {
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
                DataTable dt = oDal.GetTaxes(EntityID,UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (Bdl256.fnHelper.ConvertToBool(dr["Active"]))
                    {
                        EdlERP.enTaxes oEntity = new EdlERP.enTaxes();
                        oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                        oEntity.Name = dr["TaxName"].ToString().Trim();
                        oEntity.ShortName = dr["ShortName"].ToString().Trim();
                        oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                        oEntities.Add(oEntity);
                    }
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

    public class brBankCheckP
    {
        #region GetList
        public List<EdlERP.cmBankCheck> GetList(string SearchText, string UserLog)
        {
            List<EdlERP.cmBankCheck> oEntities = new List<EdlERP.cmBankCheck>();
            try
            {
                DalERP.daBankCheckP oDal = new DalERP.daBankCheckP();
                DataTable dt = oDal.GetList(Edl256.Helper.ConvertToInt32(SearchText), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBankCheck oEntity = new EdlERP.cmBankCheck();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.BankCityID = dr["BankID"].ToString().Trim() + dr["CityID"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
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
    public class brBankTransP
    {
        #region GetList
        public List<EdlERP.cmBankCheck> GetList(string SearchText, string UserLog)
        {
            List<EdlERP.cmBankCheck> oEntities = new List<EdlERP.cmBankCheck>();
            try
            {
                DalERP.daBankTransP oDal = new DalERP.daBankTransP();
                DataTable dt = oDal.GetList(Edl256.Helper.ConvertToInt32(SearchText), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBankCheck oEntity = new EdlERP.cmBankCheck();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.BankCityID = dr["BankID"].ToString().Trim() + dr["CityID"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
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

    public class brBankTransT
    {
        #region GetList
        public List<EdlERP.enBankTrans> GetList(string SearchText, string UserLog)
        {
            List<EdlERP.enBankTrans> oEntities = new List<EdlERP.enBankTrans>();
            try
            {
                DalERP.daBankTransT oDal = new DalERP.daBankTransT();
                DataTable dt = oDal.GetList(Edl256.Helper.ConvertToInt32(SearchText), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBankTrans oEntity = new EdlERP.enBankTrans();
                    oEntity.TBankID = Convert.ToInt32(dr["TBankID"].ToString());
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TTypeID = Convert.ToInt32(dr["TTypeID"].ToString());
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Received = dr["Received"].ToString().Trim();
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
