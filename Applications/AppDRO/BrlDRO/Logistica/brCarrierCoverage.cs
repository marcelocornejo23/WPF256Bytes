using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brCarrierCoverage
    {
        #region GetData
        public void GetData(Edl256.FullObservableCollection<EdlDRO.dgCoverageDetail> oCollection,
            int CarrierID, int CarrierZoneID, int ProvinceID, int CityID, 
            int SearchType, string UserLog)
        {
            DalDRO.daCarrierCoverage oDal = new DalDRO.daCarrierCoverage();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgCoverageDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgCoverageDetail>();
                DataTable dt = oDal.GetData(CarrierID, CarrierZoneID, ProvinceID, CityID, SearchType, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgCoverageDetail oEntity = new EdlDRO.dgCoverageDetail();
                    oEntity.EntityType = dr["EntityType"].ToString().Trim();
                    oEntity.EntityID= Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.ProvinceName= dr["ProvinceName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.LogAgentName= dr["LogAgentName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OrdNum= Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DeliveryHour = Bdl256.fnHelper.ConvertToInt32(dr["DeliveryHour"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DTue = Bdl256.fnHelper.ConvertToBool(dr["DTue"]);
                    oEntity.DWed = Bdl256.fnHelper.ConvertToBool(dr["DWed"]);
                    oEntity.DThu = Bdl256.fnHelper.ConvertToBool(dr["DThu"]);
                    oEntity.DFri = Bdl256.fnHelper.ConvertToBool(dr["DFri"]);
                    oEntity.DSat = Bdl256.fnHelper.ConvertToBool(dr["DSat"]);
                    oEntity.CDay = Bdl256.fnHelper.ConvertToBool(dr["CDay"]);
                    oEntity.CFri = Bdl256.fnHelper.ConvertToBool(dr["CFri"]);
                    oEntity.CSat = Bdl256.fnHelper.ConvertToBool(dr["CSat"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    oEntity.HighValue = Bdl256.fnHelper.ConvertToBool(dr["HighValue"]);
                    oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                    oEntity.DevOrders = Bdl256.fnHelper.ConvertToBool(dr["DevOrders"]);
                    oEntity.Documents = Bdl256.fnHelper.ConvertToBool(dr["Documents"]);
                    oEntity.IsCustom = Bdl256.fnHelper.ConvertToBool(dr["IsCustom"]);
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
            DalDRO.daCarrierCoverage oDal = new DalDRO.daCarrierCoverage();
            string RetVal = "";
            try
            {
                EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgCoverageDetail";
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
