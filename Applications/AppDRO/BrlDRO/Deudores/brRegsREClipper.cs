using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Deudores
{
    public class brRegsREClipper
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
                            if (item.CustomerID == 9999)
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

        #region UpdDocClipper
        public void UpdDocClipper(List<EdlDRO.Deudores.enSQLClipper> oCollection, string UserLog)
        {
            List<EdlDRO.Deudores.enSQLClipper> Invoices = new List<EdlDRO.Deudores.enSQLClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string SQLDBF = Path + "SQLBOS";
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
                            string dbCmd = CMDBase +
                                item.CodCli.ToString() + "," +
                                "'"+item.DocTip.ToString() + "'," +
                                item.DocPto.ToString() + "," +
                                item.DocNum.ToString() + "," +
                                item.DocFec.ToString() + "," +
                                item.ImpTop.ToString().Replace(",",".") + "," +
                                item.ImpPib.ToString().Replace(",", ".") + "," +
                                item.TmpNum.ToString() + "," +
                                "'"+item.CanTip.ToString() + "'," +
                                item.CanNum.ToString() + "," +
                                item.CanFec.ToString() + "," +
                                "'"+item.NotDes.ToString() + "',0)";
                            System.Data.Odbc.OdbcCommand oCmd = new System.Data.Odbc.OdbcCommand(dbCmd, dbConn);
                            oCmd.ExecuteNonQuery();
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
