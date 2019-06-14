using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Acreedores
{
    public class brAccountManagement
    {
        #region GetData
        public int GetData(EdlERP.Acreedores.cmAccountManagement obj)
        {
            Edl256.FullObservableCollection<EdlERP.Acreedores.cmAccountManagementDoc> oCollection = obj.Docs;
            try
            {
                List<EdlERP.Acreedores.cmAccountManagementDoc> oEntities = new List<EdlERP.Acreedores.cmAccountManagementDoc>();
                DalERP.Acreedores.daAccountManagement oDal = new DalERP.Acreedores.daAccountManagement();
                DataTable dt = oDal.GetData(obj.SupplierID, obj.StateSearch,
                    Bdl256.fnHelper.DateToYYYYMMDD(obj.DateIni), Bdl256.fnHelper.DateToYYYYMMDD(obj.DateEnd));
                int DocID = 0;
                EdlERP.Acreedores.cmAccountManagementDoc oEntity = new EdlERP.Acreedores.cmAccountManagementDoc();
                foreach (DataRow dr in dt.Rows)
                {
                    if (DocID != Bdl256.fnHelper.ConvertToInt32(dr["DocID"]))
                    {
                        if (DocID != 0) oEntities.Add(oEntity);
                        DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oEntity = new EdlERP.Acreedores.cmAccountManagementDoc();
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
                    EdlERP.Acreedores.dgAccountManagementHis oHistory = new EdlERP.Acreedores.dgAccountManagementHis();
                    oHistory.CreUser = dr["CreUser"].ToString().Trim();
                    oHistory.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oHistory.State = dr["State"].ToString().Trim();
                    oHistory.Note = dr["Note"].ToString().Trim();
                    oEntity.History.Add(oHistory);
                }
                if (DocID != 0) oEntities.Add(oEntity);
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
                DalERP.Acreedores.daAccountManagement oDal = new DalERP.Acreedores.daAccountManagement();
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
