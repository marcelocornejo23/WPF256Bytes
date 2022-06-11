using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    public class brRegsMenuUsers
    {
        #region GetData
        public int GetData(List<Edl256.dgMenuUser> oCollection, int UserID, string UserLog)
        {
            try
            {
                List<Edl256.dgMenuUser> oEntities = new List<Edl256.dgMenuUser>();
                Dal256.daMenuUsers oDal = new Dal256.daMenuUsers();
                DataTable dt = oDal.GetData(UserID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.dgMenuUser oEntity = new Edl256.dgMenuUser();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.MenuOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["MenuOrdNum"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.PrintTrayID = Bdl256.fnHelper.ConvertToInt32(dr["PrintTrayID"]);
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.IsShortCut = Bdl256.fnHelper.ConvertToBool(dr["IsShortCut"]);
                    oEntity.IsOpen = Bdl256.fnHelper.ConvertToBool(dr["IsOpen"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PadOrdNum).ThenBy(x => x.MenuOrdNum));
                int padid = 0;
                int alternationindex = 1;
                for (int i = 0; i < oCollection.Count; i++)
                {
                    if (oCollection[i].PadID != padid)
                    {
                        padid = oCollection[i].PadID;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oCollection[i].AlternationIndex = alternationindex;
                }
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
        public string UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            Dal256.daMenuUsers oDal = new Dal256.daMenuUsers();
            string RetVal = "";
            try
            {
                Edl256.rgMenuUser obj = (Edl256.rgMenuUser)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgMenuUser";
                string XmlPathPrinters = XmlPath + "/Printers/dgMenuUser";
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, XmlPathPrinters, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion
    }
}
