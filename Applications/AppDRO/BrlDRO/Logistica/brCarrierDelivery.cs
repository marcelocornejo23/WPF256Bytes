using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brCarrierDelivery
    {
        #region GetData
        public void GetData(Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage> oCollection,
            int ProvinceID, int CityID, int CarrierID,
            int SearchType, string UserLog)
        {
            DalDRO.daCarrierDelivery oDal = new DalDRO.daCarrierDelivery();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage>();
                DataTable dt = oDal.GetData(ProvinceID, CityID, CarrierID, SearchType, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgDeliveryCoverage oEntity = new EdlDRO.dgDeliveryCoverage();
                    oEntity.EntityType = dr["EntityType"].ToString().Trim();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.LogAgentName = dr["LogAgentName"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.LevNum = Bdl256.fnHelper.ConvertToInt32(dr["LevNum"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DeliveryHour = Bdl256.fnHelper.ConvertToInt32(dr["DeliveryHour"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ProvinceName).ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public string UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daCarrierDelivery oDal = new DalDRO.daCarrierDelivery();
            string RetVal = "";
            try
            {
                EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgDeliveryDetail";
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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
