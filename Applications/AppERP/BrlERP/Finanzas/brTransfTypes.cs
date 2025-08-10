using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brTransfTypesDoc
    {
        #region GetList
        public List<EdlERP.enTransfType> GetList(string DocTyp, string UserLog)
        {
            List<EdlERP.enTransfType> oEntities = new List<EdlERP.enTransfType>();
            try
            {
                DalERP.daTransfTypesDoc oDal = new DalERP.daTransfTypesDoc();
                DataTable dt = oDal.GetList(DocTyp, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enTransfType oEntity = new EdlERP.enTransfType();
                    oEntity.TTypeID = Convert.ToInt32(dr["TTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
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

    public class brCrudTransfTypes : Brl256.brINPC
    {
        public brCrudTransfTypes()
        {
            _oDal = new DalERP.daTransfTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmTransfType oEntity = new EdlERP.cmTransfType();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBoolean(dr["Idc"]);
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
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
            DalERP.daTransfTypes oDal = new DalERP.daTransfTypes();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathTransfTypesDocs = XmlPath + "/Docs/dgTransfTypesDocs";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathTransfTypesDocs, UserLog);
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
            DalERP.daTransfTypes oDal = new DalERP.daTransfTypes();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathTransfTypesDocs = XmlPath + "/Docs/dgTransfTypesDocs";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathTransfTypesDocs, UserLog);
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

        #region GetTransfTypesDocs
        public void GetTransfTypesDocs(Edl256.FullObservableCollection<EdlERP.dgTransfTypesDocs> oCollection, int EntityID, string UserLog)
        {
            DalERP.daTransfTypes oDal = new DalERP.daTransfTypes();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgTransfTypesDocs> oEntities = new Edl256.FullObservableCollection<EdlERP.dgTransfTypesDocs>();
                DataTable dt = oDal.GetTransfTypesDocs(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgTransfTypesDocs oEntity = new EdlERP.dgTransfTypesDocs();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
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
}
