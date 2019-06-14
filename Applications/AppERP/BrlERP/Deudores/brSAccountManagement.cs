using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brAccountManagement
    {
        #region GetData
        public int GetData(EdlERP.Deudores.cmAccountManagement obj)
        {
            Edl256.FullObservableCollection<EdlERP.Deudores.cmAccountManagementDoc> oCollection = obj.Docs;
            try
            {
                List<EdlERP.Deudores.cmAccountManagementDoc> oEntities = new List<EdlERP.Deudores.cmAccountManagementDoc>();
                DalERP.Deudores.daAccountManagement oDal = new DalERP.Deudores.daAccountManagement();
                DataTable dt = oDal.GetData(obj.CustomerID, obj.StateSearch, 
                    Bdl256.fnHelper.DateToYYYYMMDD(obj.DateIni), Bdl256.fnHelper.DateToYYYYMMDD(obj.DateEnd));
                int DocID = 0;
                EdlERP.Deudores.cmAccountManagementDoc oEntity = new EdlERP.Deudores.cmAccountManagementDoc();
                foreach (DataRow dr in dt.Rows)
                {
                    if(DocID!= Bdl256.fnHelper.ConvertToInt32(dr["DocID"]))
                    {
                        if (DocID != 0) oEntities.Add(oEntity);
                        DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oEntity = new EdlERP.Deudores.cmAccountManagementDoc();
                        oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oEntity.Doc = dr["Doc"].ToString().Trim();
                        oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                        oEntity.ExpDays = Bdl256.fnHelper.ConvertToInt32(dr["ExpDays"]);
                        oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                        oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                        oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                        oEntity.State = dr["State"].ToString().Trim();
                        oEntity.Note = dr["Note"].ToString().Trim();
                    }
                    EdlERP.Deudores.dgAccountManagementHis oHistory = new EdlERP.Deudores.dgAccountManagementHis();
                    oHistory.CreUser = dr["CreUser"].ToString().Trim();
                    oHistory.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oHistory.State = dr["State"].ToString().Trim();
                    oHistory.Note = dr["Note"].ToString().Trim();
                    oEntity.History.Add(oHistory);
                }
                if(DocID!=0) oEntities.Add(oEntity);
                oCollection.AddRange(oEntities.OrderBy(x => x.DocDate).ThenBy(x => x.Doc));
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.Deudores.daAccountManagement oDal = new DalERP.Deudores.daAccountManagement();
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDocs = XmlPath + "/Docs/cmAccountManagementDoc";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDocs, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
