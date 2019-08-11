using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.AlfaBeta
{
    public class brLaboratories
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enLaboratory> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enLaboratory> oEntities = new List<EdlDRO.AlfaBeta.enLaboratory>();
            try
            {
                DalDRO.AlfaBeta.daLaboratories oDal = new DalDRO.AlfaBeta.daLaboratories();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enLaboratory oEntity = new EdlDRO.AlfaBeta.enLaboratory();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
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

    public class brCrudLaboratories : Brl256.brINPC
    {
        public brCrudLaboratories()
        {
            _oDal = new DalDRO.AlfaBeta.daLaboratories();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmLaboratory oEntity = new EdlDRO.AlfaBeta.cmLaboratory();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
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

        #region GetPriceList
        public void GetPriceList(Edl256.FullObservableCollection<EdlDRO.dgPPriceList> oCollection, int EntityID)
        {
            DalDRO.AlfaBeta.daLaboratories oDal = new DalDRO.AlfaBeta.daLaboratories();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgPPriceList> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPPriceList>();
                DataTable dt = oDal.GetPriceList(EntityID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgPPriceList oEntity = new EdlDRO.dgPPriceList();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.LTypeName = dr["LTypeName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.PListID));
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
            DalDRO.AlfaBeta.daLaboratories oDal = new DalDRO.AlfaBeta.daLaboratories();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPriceList = XmlPath + "/PriceList/dgPPriceList";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathPriceList, UserLog);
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
            DalDRO.AlfaBeta.daLaboratories oDal = new DalDRO.AlfaBeta.daLaboratories();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathPriceList = XmlPath + "/PriceList/dgPPriceList";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathPriceList, UserLog);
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
