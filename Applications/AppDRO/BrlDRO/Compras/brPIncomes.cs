using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlDRO.Compras
{
    public class brDocsIncomes : Brl256.brDocs
    {
        public brDocsIncomes()
        {
            _oDal = new DalDRO.Compras.daIncomes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmIncome oEntity = new EdlDRO.Compras.cmIncome();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.FechaDia = Bdl256.fnHelper.ConvertToDateTime(dr["FechaDia"]);
                    oEntity.FechaHor = Bdl256.fnHelper.ConvertToInt32(dr["FechaHor"]);
                    oEntity.FechaMin = Bdl256.fnHelper.ConvertToInt32(dr["FechaMin"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oEntity.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                    oEntity.AgentTypeName = dr["AgentTypeName"].ToString().Trim();

                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.CondVehID = Bdl256.fnHelper.ConvertToInt32(dr["CondVehID"]);
                    oEntity.CondEmbID = Bdl256.fnHelper.ConvertToInt32(dr["CondEmbID"]);

                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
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

        #region GetDetail
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Compras.dgIncomeDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Compras.daIncomes oDal = new DalDRO.Compras.daIncomes();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgIncomeDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgIncomeDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgIncomeDetail oEntity = new EdlDRO.Compras.dgIncomeDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.IngStd = Bdl256.fnHelper.ConvertToBool(dr["IngStd"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.RemLet = dr["RemLet"].ToString().Trim();
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvLet = dr["InvLet"].ToString().Trim();
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CreDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daIncomes oDal = new DalDRO.Compras.daIncomes();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgIncomeDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daIncomes oDal = new DalDRO.Compras.daIncomes();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgIncomeDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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

    public class brDocIncomes : Brl256.brDocDoc
    {
        public brDocIncomes()
        {
            _oDal = new DalDRO.Compras.daDocIncomes();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.Compras.cmIncome oEntity = new EdlDRO.Compras.cmIncome();
            try
            {
                string Condition = "DocID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oEntity.FechaDia = Bdl256.fnHelper.ConvertToDateTime(dr["FechaDia"]);
                        oEntity.FechaHor = Bdl256.fnHelper.ConvertToInt32(dr["FechaHor"]);
                        oEntity.FechaMin = Bdl256.fnHelper.ConvertToInt32(dr["FechaMin"]);
                        oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                        oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                        oEntity.CityName = dr["CityName"].ToString().Trim();
                        oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                        oEntity.Cuit = dr["Cuit"].ToString().Trim();
                        oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oEntity.AgentName = dr["AgentName"].ToString().Trim();
                        oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                        oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oEntity.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                        oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                        oEntity.AgentTypeName = dr["AgentTypeName"].ToString().Trim();

                        oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                        oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                        oEntity.CondVehID = Bdl256.fnHelper.ConvertToInt32(dr["CondVehID"]);
                        oEntity.CondEmbID = Bdl256.fnHelper.ConvertToInt32(dr["CondEmbID"]);

                        oEntity.Note = dr["Note"].ToString().Trim();
                        oEntity.StdID = dr["StdID"].ToString().Trim();
                        if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                        oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                        oEntity.StdNote = dr["StdNote"].ToString().Trim();
                        oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                        oEntity.Detour = dr["Detour"].ToString().Trim();
                        oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                        oEntity.Complaint = dr["Complaint"].ToString().Trim();
                        oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                        oEntity.Ticket = dr["Ticket"].ToString().Trim();
                        oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                        oEntity.CreUser = dr["CreUser"].ToString().Trim();
                        oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                        oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                        oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }

    public class brRepIncomes
    {
        #region RepData
        public async Task<List<EdlDRO.Compras.rpIncomes>> RepData(int Report,
            int SupplierID, int CarrierID,
            DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.Compras.rpIncomes> oCollection = new List<EdlDRO.Compras.rpIncomes>();
            try
            {
                DalDRO.Compras.daRepIncomes oDal = new DalDRO.Compras.daRepIncomes();
                DataTable dt = await oDal.RepData(Report, SupplierID, CarrierID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.rpIncomes oEntity = new EdlDRO.Compras.rpIncomes();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.FechaDia = Bdl256.fnHelper.ConvertToDateTime(dr["FechaDia"]);
                    oEntity.FechaHor = Bdl256.fnHelper.ConvertToInt32(dr["FechaHor"]);
                    oEntity.FechaMin = Bdl256.fnHelper.ConvertToInt32(dr["FechaMin"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntity.CondVehName = dr["CondVehName"].ToString().Trim();
                    oEntity.CondEmbName = dr["CondEmbName"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.RemLet = dr["RemLet"].ToString().Trim();
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvLet = dr["InvLet"].ToString().Trim();
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
