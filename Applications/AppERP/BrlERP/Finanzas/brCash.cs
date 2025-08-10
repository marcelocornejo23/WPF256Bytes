using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brCash
    {
        #region GetList
        public List<EdlERP.enCash> GetList(string UserLog)
        {
            List<EdlERP.enCash> oEntities = new List<EdlERP.enCash>();
            try
            {
                DalERP.daCash oDal = new DalERP.daCash();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCash oEntity = new EdlERP.enCash();
                    oEntity.CashID = Convert.ToInt32(dr["CashID"].ToString());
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

        #region GetList
        public List<EdlERP.enCash> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enCash> oEntities = new List<EdlERP.enCash>();
            try
            {
                DalERP.daCash oDal = new DalERP.daCash();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCash oEntity = new EdlERP.enCash();
                    oEntity.CashID = Convert.ToInt32(dr["CashID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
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

    public class brCashDoc
    {
        #region GetList
        public List<EdlERP.Finanzas.dgCashsBook> GetList(string DocTyp, string UserLog)
        {
            List<EdlERP.Finanzas.dgCashsBook> oEntities = new List<EdlERP.Finanzas.dgCashsBook>();
            try
            {
                DalERP.daCashDoc oDal = new DalERP.daCashDoc();
                DataTable dt = oDal.GetList(DocTyp, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsBook oEntity = new EdlERP.Finanzas.dgCashsBook();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.CashName = dr["Name"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.OrdNum = oEntity.CashID == 0 ? 1 : 0;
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

    public class brCrudCash : Brl256.brINPC
    {
        public brCrudCash()
        {
            _oDal = new DalERP.daCash();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmCash oEntity = new EdlERP.cmCash();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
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

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daCash oDal = new DalERP.daCash();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCashDocs = XmlPath + "/Docs/dgCashDocs";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathCashDocs, UserLog);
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
            DalERP.daCash oDal = new DalERP.daCash();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCashDocs = XmlPath + "/Docs/dgCashDocs";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathCashDocs, UserLog);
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

        #region GetCashDocs
        public void GetCashDocs(Edl256.FullObservableCollection<EdlERP.dgCashDocs> oCollection, int EntityID, string UserLog)
        {
            DalERP.daCash oDal = new DalERP.daCash();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgCashDocs> oEntities = new Edl256.FullObservableCollection<EdlERP.dgCashDocs>();
                DataTable dt = oDal.GetCashDocs(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgCashDocs oEntity = new EdlERP.dgCashDocs();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocTypName = dr["DocTypName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.DocTypName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }

    public class brDocCash : Brl256.brDocEnt
    {
        public brDocCash()
        {
            _oDal = new DalERP.daDocCash();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlERP.cmCash oEntity = new EdlERP.cmCash();
            try
            {
                string Condition = "CashID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                DataRow dr = dt.Rows[0];
                if (dr != null)
                {
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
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
}
