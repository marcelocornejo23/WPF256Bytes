using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brEntries
    {
        #region GetList
        public List<EdlERP.cmEntry> GetList()
        {
            List<EdlERP.cmEntry> oEntities = new List<EdlERP.cmEntry>();
            try
            {
                DalERP.daEntries oDal = new DalERP.daEntries();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmEntry oEntity = new EdlERP.cmEntry();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.EntryID = Bdl256.fnHelper.ConvertToInt32(dr["EntryID"]);
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.EntDesc = dr["EntDesc"].ToString().Trim();
                    oEntity.EntDate = Bdl256.fnHelper.ConvertToDateTime(dr["EntDate"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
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

    public class brDocsEntries : Brl256.brINPC
    {
        public brDocsEntries()
        {
            _oDal = new DalERP.daEntries();
        }
      
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmEntry oEntity = new EdlERP.cmEntry();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.EntryID = Bdl256.fnHelper.ConvertToInt32(dr["EntryID"]);
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.EntDesc = dr["EntDesc"].ToString().Trim();
                    oEntity.EntDate = Bdl256.fnHelper.ConvertToDateTime(dr["EntDate"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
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

        #region GetDetails
        public void GetDetails(Edl256.FullObservableCollection<EdlERP.dgEntriesDetail> oCollection, int EntryID)
        {
            DalERP.daEntries oDal = new DalERP.daEntries();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgEntriesDetail> oEntities = new Edl256.FullObservableCollection<EdlERP.dgEntriesDetail>();
                DataTable dt = oDal.GetDetails(EntryID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntriesDetail oEntity = new EdlERP.dgEntriesDetail();
                    oEntity.EntryID = Bdl256.fnHelper.ConvertToInt32(dr["EntryID"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountHab = Bdl256.fnHelper.ConvertToDecimal(dr["AmountHab"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.AmountDeb));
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
            DalERP.daEntries oDal = new DalERP.daEntries();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgEntriesDetail";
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
        public new int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daEntries oDal = new DalERP.daEntries();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgEntriesDetail";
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
    }
}
