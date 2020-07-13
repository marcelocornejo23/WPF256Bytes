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
        public event ErrorEventHandler ErrorEvent;
        public delegate void ErrorEventHandler(object sender, Brl256.ErrorEventArgs e);

        #region GetData
        public void GetData(Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage> oCollection,
            int ProvinceID, int CityID, int CarrierID,
            int SearchType, string UserLog)
        {
            if (ProvinceID == 0 & CityID == 0 & CarrierID == 0)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA"));
            }
            else
            {
                DalDRO.daCarrierDelivery oDal = new DalDRO.daCarrierDelivery();
                try
                {
                    Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgDeliveryCoverage>();
                    DataTable dt = oDal.GetData(ProvinceID, CityID, CarrierID, SearchType, UserLog);
                    if (dt.Rows.Count == 0)
                    {
                        if (ErrorEvent != null)
                            ErrorEvent(this, new Brl256.ErrorEventArgs("NO SE OBTUVIERON DATOS"));
                    }
                    else
                    {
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
                            oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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
                            oEntities.Add(oEntity);
                        }
                        oCollection.AddRange(oEntities.OrderBy(x => x.ProvinceName).ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName));
                    }
                }
                catch (Exception ex)
                {
                    if (ErrorEvent != null)
                        ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                    else
                        throw ex;
                }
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
                string XmlPathDetail = XmlPath + "/Coverage/dgDeliveryCoverage";
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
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
