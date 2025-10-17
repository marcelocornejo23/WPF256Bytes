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
        public List<EdlDRO.AlfaBeta.enLaboratory> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enLaboratory> oEntities = new List<EdlDRO.AlfaBeta.enLaboratory>();
            try
            {
                DalDRO.AlfaBeta.daLaboratories oDal = new DalDRO.AlfaBeta.daLaboratories();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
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
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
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
                    oEntity.DaysUpdCostTroq = Bdl256.fnHelper.ConvertToInt32(dr["DaysUpdCostTroq"]);
                    oEntity.DaysUpdCostHosp = Bdl256.fnHelper.ConvertToInt32(dr["DaysUpdCostHosp"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.Disc3 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc3"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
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

        #region GetLabPriceList
        public void GetLabPriceList(Edl256.FullObservableCollection<EdlDRO.dgPLabPriceList> oCollection, int EntityID)
        {
            DalDRO.AlfaBeta.daLaboratories oDal = new DalDRO.AlfaBeta.daLaboratories();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgPLabPriceList> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPLabPriceList>();
                DataTable dt = oDal.GetLabPriceList(EntityID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgPLabPriceList oEntity = new EdlDRO.dgPLabPriceList();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.LTypeName = dr["LTypeName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.LListID));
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
                string XmlPathLabPriceList = XmlPath + "/LabPriceList/dgPLabPriceList";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathLabPriceList, UserLog);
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
                string XmlPathLabPriceList = XmlPath + "/LabPriceList/dgPLabPriceList";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathLabPriceList, UserLog);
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

    public class brLabClips
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enLaboratory> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enLaboratory> oEntities = new List<EdlDRO.AlfaBeta.enLaboratory>();
            try
            {
                DalDRO.AlfaBeta.daLabClips oDal = new DalDRO.AlfaBeta.daLabClips();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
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
}
