using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Deudores
{
    public class brRegsNCClipper
    {
        #region GetInvoices
        public void GetInvoices(Edl256.FullObservableCollection<EdlDRO.Deudores.enDocNCClipper> oCollection, int ProcID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            DalDRO.Deudores.daRegsNCClipper oDal = new DalDRO.Deudores.daRegsNCClipper();
            try
            {
                List<EdlDRO.Deudores.enDocClipper> Invoices = GetDocClipper(Bdl256.fnHelper.DateToMM_DD_YYYY(DateIni), 
                    Bdl256.fnHelper.DateToMM_DD_YYYY(DateEnd), UserLog);
                string Condition = "";
                switch (ProcID)
                {
                    #region NOTAS DE CREDITO POR ANULACION
                    case 1:
                        foreach (EdlDRO.Deudores.enDocClipper item in Invoices)
                        {
                            if (item.CustomerID == 9999 & item.TmpNum!=0)
                            {
                                Condition += item.TmpNum.ToString().Trim() + ",";
                            }
                        }
                        if (!String.IsNullOrEmpty(Condition))
                        {
                            Condition = "TmpNum In (" + Condition.Substring(0, Condition.Length - 1) + ") And StdID<>'C' And Amount>0";
                        }
                        break;
                    #endregion

                    #region NOTAS DE CREDITO POR AUTORIZACIONES DUPLICADAS
                    case 2:
                        List<EdlDRO.Deudores.enDocNCClipper> oColDupl = new List<EdlDRO.Deudores.enDocNCClipper>();
                        GetDocClipDup(oColDupl, Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                            Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                        foreach (EdlDRO.Deudores.enDocNCClipper item in oColDupl)
                        {
                            bool IsFound = false;
                            foreach (EdlDRO.Deudores.enDocClipper clip in Invoices)
                            {
                                if (item.Doc == clip.Doc & item.DocLet == clip.DocLet & item.DocPto == clip.DocPto & item.DocNum == clip.DocNum)
                                {
                                    IsFound = true;
                                    break;
                                }
                            }
                            if (!IsFound)
                            {
                                Condition += item.DocID.ToString().Trim() + ",";
                            }
                        }
                        if (!String.IsNullOrEmpty(Condition))
                        {
                            Condition = "DocID In (" + Condition.Substring(0, Condition.Length - 1) + ") And StdID<>'C' And Amount>0";
                        }
                        break;
                    #endregion

                    #region CONCILIACION CON SISTEMA CLIPPER
                    case 3:
                        List<EdlDRO.Deudores.enDocNCClipper> oColInv = new List<EdlDRO.Deudores.enDocNCClipper>();
                        Condition = "DocDate>='" + Bdl256.fnHelper.DateToYYYYMMDD(DateIni) + "' and DocDate<dateadd(dd,1,'" + Bdl256.fnHelper.DateToYYYYMMDD(DateEnd)+"')";
                        GetData(oColInv, Condition, UserLog);
                        Condition = "";
                        foreach (EdlDRO.Deudores.enDocNCClipper item in oColInv)
                        {
                            bool IsFound = false;
                            foreach (EdlDRO.Deudores.enDocClipper clip in Invoices)
                            {
                                if (item.CustomerID==clip.CustomerID & item.Doc == clip.Doc & item.DocLet == clip.DocLet & item.DocPto == clip.DocPto & item.DocNum == clip.DocNum)
                                {
                                    IsFound = true;
                                    break;
                                }
                            }
                            if (!IsFound)
                            {
                                Condition += item.DocID.ToString().Trim() + ",";
                            }
                        }
                        if (!String.IsNullOrEmpty(Condition))
                        {
                            Condition = "DocID In (" + Condition.Substring(0, Condition.Length - 1) + ")";
                        }
                        break;
                        #endregion
                }
                List<EdlDRO.Deudores.enDocNCClipper> oEntities = new List<EdlDRO.Deudores.enDocNCClipper>();
                if (!String.IsNullOrEmpty(Condition))
                {
                    GetData(oEntities, Condition, UserLog);
                    oCollection.AddRange(oEntities.OrderBy(x => x.DocDate).ThenBy(x => x.DocNum));
                }
                int Counter = 0;
                foreach (EdlDRO.Deudores.enDocNCClipper item in oCollection)
                {
                    Counter++;
                    item.ItemNum = Counter;
                    item.NCDoc = item.Doc == "NC" ? "ND" : "NC";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetData
        private void GetData(List<EdlDRO.Deudores.enDocNCClipper> oEntities, string Condition, string UserLog)
        {
            DalDRO.Deudores.daRegsNCClipper oDal = new DalDRO.Deudores.daRegsNCClipper();
            try
            {
                DataTable dt = oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enDocNCClipper oEntity = new EdlDRO.Deudores.enDocNCClipper();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.FCE = Bdl256.fnHelper.ConvertToBoolean(dr["FCE"]);
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Trans = Bdl256.fnHelper.ConvertToInt32(dr["Trans"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.Concepto = Bdl256.fnHelper.ConvertToInt32(dr["Concepto"]);
                    oEntity.PerSerIni = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerIni"]);
                    oEntity.PerSerEnd = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerEnd"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.AmountNGra = Bdl256.fnHelper.ConvertToDecimal(dr["AmountNGra"]);
                    oEntity.AmountIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIva"]);
                    oEntity.IvaTasas = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasas"]);
                    oEntity.AmountPIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIva"]);
                    oEntity.AmountPIBr = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIBr"]);
                    oEntity.AmountPMun = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPMun"]);
                    oEntity.AmountIInt = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIInt"]);
                    oEntity.AmountOTri = Bdl256.fnHelper.ConvertToDecimal(dr["AmountOTri"]);
                    oEntity.AmountIFac = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIFac"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteHeader = dr["NoteHeader"].ToString().Trim();
                    oEntity.NoteFooter = dr["NoteFooter"].ToString().Trim();
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdDocID = Bdl256.fnHelper.ConvertToInt32(dr["StdDocID"]);
                    oEntity.StdDoc = dr["StdDoc"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Closed = Bdl256.fnHelper.ConvertToBool(dr["Closed"]);
                    oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ObsAdicionales1 = dr["ObsAdicionales1"].ToString().Trim();
                    oEntity.ObsAdicionales2 = dr["ObsAdicionales2"].ToString().Trim();
                    oEntity.ObsAdicionales3 = dr["ObsAdicionales3"].ToString().Trim();
                    oEntity.ObsAdicionales4 = dr["ObsAdicionales4"].ToString().Trim();
                    oEntity.ObsAdicionales5 = dr["ObsAdicionales5"].ToString().Trim();
                    oEntity.ObsAdicionales6 = dr["ObsAdicionales6"].ToString().Trim();
                    oEntity.TmpNum = Bdl256.fnHelper.ConvertToInt32(dr["TmpNum"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocClipper
        public List<EdlDRO.Deudores.enDocClipper> GetDocClipper(string DateIni, string DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.enDocClipper> Invoices = new List<EdlDRO.Deudores.enDocClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string CTC = Path + "CTCBOS";
                string CLI = Path + "CLIBOS";
                string sBase = CTC;
                string sSelect = "";
                sSelect = "SELECT a.com,a.suc,a.nro,a.fec,a.cod,a.imp,a.tmp " +
                    "FROM " + CTC + " a " +
                    "WHERE a.Com<>'RE' and fec>=#" + DateIni + "# and fec<=#" + DateEnd + "#";

                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);

                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(sSelect, dbConn);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        foreach (DataRow dr in dt.Rows)
                        {
                            EdlDRO.Deudores.enDocClipper Invoice = new EdlDRO.Deudores.enDocClipper();
                            Invoice.DocLet = "C";
                            Invoice.Doc = dr["COM"].ToString().Trim();
                            Invoice.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                            Invoice.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Invoice.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["FEC"]);
                            Invoice.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Invoice.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]);
                            Invoice.TmpNum = Bdl256.fnHelper.ConvertToInt32(dr["TMP"]);
                            Invoices.Add(Invoice);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Invoices;
        }
        #endregion

        #region GetDocClipDup
        private void GetDocClipDup(List<EdlDRO.Deudores.enDocNCClipper> oEntities, string DateIni, string DateEnd, string UserLog)
        {
            DalDRO.Deudores.daRegsNCClipper oDal = new DalDRO.Deudores.daRegsNCClipper();
            try
            {
                DataTable dt = oDal.GetInvoicesDupl(DateIni, DateEnd, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enDocNCClipper oEntity = new EdlDRO.Deudores.enDocNCClipper();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdDocClipper
        public void UpdDocClipper(List<EdlDRO.Deudores.enSQLClipper> oCollection, string UserLog)
        {
            List<EdlDRO.Deudores.enSQLClipper> Invoices = new List<EdlDRO.Deudores.enSQLClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string SQLDBF = Path + "SQLCTC";
                string sBase = SQLDBF;
                string CMDDelete = "DELETE FROM " + SQLDBF;
                string CMDBase = "INSERT INTO " + SQLDBF + " (CODCLI,DOCTIP,DOCPTO,DOCNUM,DOCFEC,IMPTOT,IMPPIB,TMPNUM,CANTIP,CANNUM,CANFEC,NOTDES,RETVAL) VALUES (";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        System.Data.Odbc.OdbcCommand oDel = new System.Data.Odbc.OdbcCommand(CMDDelete, dbConn);
                        oDel.ExecuteNonQuery();
                        foreach (EdlDRO.Deudores.enSQLClipper item in oCollection)
                        {
                            if (item.DocNum > 0)
                            {
                                string dbCmd = CMDBase +
                                    item.CodCli.ToString() + "," +
                                    "'" + item.DocTip.ToString() + "'," +
                                    item.DocPto.ToString() + "," +
                                    item.DocNum.ToString() + "," +
                                    item.DocFec.ToString() + "," +
                                    item.ImpTop.ToString().Replace(",", ".") + "," +
                                    item.ImpPib.ToString().Replace(",", ".") + "," +
                                    item.TmpNum.ToString() + "," +
                                    "'" + item.CanTip.ToString() + "'," +
                                    item.CanNum.ToString() + "," +
                                    item.CanFec.ToString() + "," +
                                    "'" + item.NotDes.ToString() + "',0)";
                                System.Data.Odbc.OdbcCommand oCmd = new System.Data.Odbc.OdbcCommand(dbCmd, dbConn);
                                oCmd.ExecuteNonQuery();
                            }
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
