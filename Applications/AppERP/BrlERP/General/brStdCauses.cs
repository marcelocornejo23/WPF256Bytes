using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brStdCauses
    {
        #region GetList
        public List<EdlERP.enStdCause> GetList(string UserLog)
        {
            List<EdlERP.enStdCause> oEntities = new List<EdlERP.enStdCause>();
            try
            {
                DalERP.daStdCauses oDal = new DalERP.daStdCauses();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enStdCause oEntity = new EdlERP.enStdCause();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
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

    public class brCrudStdCauses : Brl256.brINPC
    {
        public brCrudStdCauses()
        {
            _oDal = new DalERP.daStdCauses();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmStdCause oEntity = new EdlERP.cmStdCause();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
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

        #region GetStdCauseDocs
        public void GetStdCauseDocs(Edl256.FullObservableCollection<EdlERP.dgStdCauseDoc> oCollection, int EntityID, string UserLog)
        {
            DalERP.daStdCauses oDal = new DalERP.daStdCauses();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgStdCauseDoc> oEntities = new Edl256.FullObservableCollection<EdlERP.dgStdCauseDoc>();
                DataTable dt = oDal.GetStdCauseDocs(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgStdCauseDoc oEntity = new EdlERP.dgStdCauseDoc();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
                    oEntity.StdD = Bdl256.fnHelper.ConvertToBool(dr["StdD"]);
                    oEntity.StdR = Bdl256.fnHelper.ConvertToBool(dr["StdR"]);
                    oEntity.StdP = Bdl256.fnHelper.ConvertToBool(dr["StdP"]);
                    oEntity.StdC = Bdl256.fnHelper.ConvertToBool(dr["StdC"]);
                    oEntity.StdA = Bdl256.fnHelper.ConvertToBool(dr["StdA"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocType).ThenBy(x => x.Name));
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
            DalERP.daStdCauses oDal = new DalERP.daStdCauses();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathStdCauseDocs = XmlPath + "/StdCauseDocs/dgStdCauseDoc";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathStdCauseDocs, UserLog);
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
            DalERP.daStdCauses oDal = new DalERP.daStdCauses();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathStdCauseDocs = XmlPath + "/StdCauseDocs/dgStdCauseDoc";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathStdCauseDocs, UserLog);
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
