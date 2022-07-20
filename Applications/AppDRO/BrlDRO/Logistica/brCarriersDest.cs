using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brCarriersDest
    {
        #region GetList
        public List<EdlDRO.enCarrierDest> GetList(int AgentID, int CityID, int CarrierID, bool NotDispatch, string UserLog)
        {
            List<EdlDRO.enCarrierDest> oEntities = new List<EdlDRO.enCarrierDest>();
            try
            {
                DalDRO.daCarriersDest oDal = new DalDRO.daCarriersDest();
                DataTable dt = oDal.GetList(AgentID, CityID, CarrierID, NotDispatch, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrierDest oEntity = new EdlDRO.enCarrierDest();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DeliveryHour = Bdl256.fnHelper.ConvertToInt32(dr["DeliveryHour"]);
                    oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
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
                    //oEntity.NotDispatch = oEntity.CarrierID == 999 ? (NotDispatch ? 0 : 2) : 1;
                    oEntity.NotDispatch = oEntity.CarrierID == 999 ?  0 : 1;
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
