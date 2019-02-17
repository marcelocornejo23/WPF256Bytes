using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brShipmentsFiles
    {
        #region GetShipmentsFilesSum
        public void GetShipmentsFilesSum(Edl256.FullObservableCollection<EdlDRO.dgShipmentFileSum> oCollection,
            DateTime DateIni, DateTime DateEnd)
        {
            string dateini = Bdl256.fnHelper.DateToYYYYMMDD(DateIni);
            string dateend = Bdl256.fnHelper.DateToYYYYMMDD(DateEnd);
            DalDRO.daShipmentsFiles oDal = new DalDRO.daShipmentsFiles();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgShipmentFileSum> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgShipmentFileSum>();
                DataTable dt = oDal.GetShipmentsFilesSum(dateini, dateend);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgShipmentFileSum oEntity = new EdlDRO.dgShipmentFileSum();
                    oEntity.DispatchID = dr["DispatchID"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.Process = Bdl256.fnHelper.ConvertToBool(dr["Process"]);
                    oEntity.FileTxt = Bdl256.fnHelper.ConvertToBool(dr["ShipFileTxt"]);
                    oEntity.FileXls = Bdl256.fnHelper.ConvertToBool(dr["ShipFileXls"]);
                    oEntity.FilePdf = Bdl256.fnHelper.ConvertToBool(dr["ShipFilePdf"]);
                    oEntity.FileEsp = Bdl256.fnHelper.ConvertToBool(dr["ShipFileEsp"]);
                    oEntity.EmailToAddress = dr["ShipFileEmail"].ToString().Trim();
                    oEntity.FileZip = Bdl256.fnHelper.ConvertToBool(dr["ShipFileZip"]);
                    oEntity.TxtHeader = Bdl256.fnHelper.ConvertToBool(dr["ShipTxtHeader"]);
                    oEntity.TxtSchema = Bdl256.fnHelper.ConvertToBool(dr["ShipTxtSchema"]);
                    oEntity.TxtFixed = Bdl256.fnHelper.ConvertToBool(dr["ShipTxtFixed"]);
                    oEntity.TxtSeparator = dr["ShipTxtSeparator"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CarrierName).ThenBy(x=>x.UpdDate).ThenBy(x=>x.DispatchID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetShipmentsFilesDet
        public void GetShipmentsFilesDet(Edl256.FullObservableCollection<EdlDRO.dgShipmentFileDet> oCollection,
            Edl256.FullObservableCollection<EdlDRO.dgShipmentFileSum> oDispatchs)
        {
            DalDRO.daShipmentsFiles oDal = new DalDRO.daShipmentsFiles();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgShipmentFileDet> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgShipmentFileDet>();
                string DispatchList = "";
                for (int i = 0; i < oDispatchs.Count; i++)
                {
                    if (oDispatchs[i].Process)
                        DispatchList = DispatchList + "'"+oDispatchs[i].DispatchID+ "',";
                }
                if (DispatchList.Length > 0)
                {
                    DispatchList = DispatchList.Substring(0, DispatchList.Length - 1);
                    DataTable dt = oDal.GetShipmentsFilesDet(DispatchList);
                    foreach (DataRow dr in dt.Rows)
                    {
                        EdlDRO.dgShipmentFileDet oEntity = new EdlDRO.dgShipmentFileDet();
                        oEntity.DispatchID = dr["DispatchID"].ToString().Trim();
                        oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                        oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShipDate"]);
                        //oEntity.DPersonID = Bdl256.fnHelper.ConvertToInt32(dr["DPersonID"]);
                        //oEntity.DPersonName = dr["DPersonName"].ToString().Trim();
                        oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                        oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                        oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                        oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                        oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                        oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                        oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.LogAgentName = dr["LogAgentName"].ToString().Trim();
                        oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                        oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                        oEntity.CityName = dr["CityName"].ToString().Trim();
                        oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                        oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oEntity.Address = dr["Address"].ToString().Trim();
                        //oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                        //oEntity.Note = dr["Note"].ToString().Trim();
                        oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oEntity.NotDispatch = Bdl256.fnHelper.ConvertToBool(dr["NotDispatch"]);
                        oEntity.LargeVolume = Bdl256.fnHelper.ConvertToBool(dr["LargeVolume"]);
                        //oEntity.RouteOrd = Bdl256.fnHelper.ConvertToInt32(dr["RouteOrd"]);
                        oEntity.ReEntry = Bdl256.fnHelper.ConvertToInt32(dr["ReEntry"]);
                        //oEntity.Urgent = Bdl256.fnHelper.ConvertToBool(dr["Urgent"]);
                        oEntity.ServiceTypeName = dr["ServiceTypeName"].ToString().Trim();
                        oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                        oEntity.Docs = dr["Docs"].ToString().Trim();
                        oEntity.DocsCount = Bdl256.fnHelper.CharCount(dr["Docs"].ToString().Trim(), "-")/2;
                        oEntities.Add(oEntity);
                    }
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CarrierName).
                       ThenBy(x => x.CarrierID).ThenBy(x => x.ShipDate).ThenBy(x=>x.ShipID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
