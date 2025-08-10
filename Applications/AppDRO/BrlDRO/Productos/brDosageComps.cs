using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brCrudDosageComps : Brl256.brINPC
    {
        public brCrudDosageComps()
        {
            _oDal = new DalDRO.daDosageComps();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmDosageComp oEntity = new EdlDRO.cmDosageComp();
                    oEntity.DosageCompID = Bdl256.fnHelper.ConvertToInt32(dr["DosageCompID"]);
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

        #region GetDosageCompForms
        public void GetDosageCompForms(Edl256.FullObservableCollection<EdlDRO.dgDosageForm> oCollection, int DosageCompID, string UserLog)
        {
            DalDRO.daDosageComps oDal = new DalDRO.daDosageComps();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgDosageForm> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgDosageForm>();
                DataTable dt = oDal.GetDosageCompForms(DosageCompID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgDosageForm oEntity = new EdlDRO.dgDosageForm();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DosageName));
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
            DalDRO.daDosageComps oDal = new DalDRO.daDosageComps();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDosageForms = XmlPath + "/DosageForms/dgDosageForm";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDosageForms, UserLog);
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
            DalDRO.daDosageComps oDal = new DalDRO.daDosageComps();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDosageForms = XmlPath + "/DosageForms/dgDosageForm";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDosageForms, UserLog);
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
