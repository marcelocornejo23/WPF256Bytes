using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDBF
{
    public class brUpdDBF
    {
        #region UpdCliBos
        public string UpdCliBos(string Path, string UserLog)
        {
            string RetVal = "";
            try
            {
                string SQLDBF = Path + "SQLCLIBOS";
                string sBase = SQLDBF;

                #region GetDataFromSQL
                List<EdlDBF.enUpdCliBos> oCollection = new List<EdlDBF.enUpdCliBos>();
                DalDBF.daUpdDBF oDal = new DalDBF.daUpdDBF();
                DataTable dt = oDal.GetValoresPendientes(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDBF.enUpdCliBos oEntity = new EdlDBF.enUpdCliBos();
                    oEntity.COD = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CRV = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oCollection.Add(oEntity);
                }
                #endregion

                #region actualiza SQLCLIBOS
                string CMDDelete = "DELETE FROM " + SQLDBF;
                string CMDBase = "INSERT INTO " + SQLDBF + " (COD,CRV) VALUES (";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        System.Data.Odbc.OdbcCommand oDel = new System.Data.Odbc.OdbcCommand(CMDDelete, dbConn);
                        oDel.ExecuteNonQuery();
                        foreach (EdlDBF.enUpdCliBos item in oCollection)
                        {
                            string dbCmd = CMDBase +
                                item.COD.ToString() + "," +
                                item.CRV.ToString().Replace(",", ".") + ")";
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
                #endregion
            }
            catch (Exception exCmd)
            {
                RetVal = exCmd.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdSqlBos
        public string UpdSqlBos(string Path, string UserLog)
        {
            string RetVal = "";
            DateTime DateIni = DateTime.ParseExact("20181031", "yyyyMMdd", null);
            DateTime DateEnd = DateTime.Now;
            List<EdlDBF.enSQLClipper> oSQLClip = new List<EdlDBF.enSQLClipper>();
            List<EdlDBF.enDocNCClipper> oCollection = new List<EdlDBF.enDocNCClipper>();
            DalDBF.daUpdDBF oDal = new DalDBF.daUpdDBF();
            try
            {
                string SQLDBF = Path + "SQLCTCBOS";
                string sBase = SQLDBF;

                #region GetData
                string Condition = "DocDate>='" + Bdl256.fnHelper.DateToYYYYMMDD(DateIni)
                    + "' and DocDate<dateadd(dd,1,'" + Bdl256.fnHelper.DateToYYYYMMDD(DateEnd) + "')";
                DataTable dt = oDal.GetDocsInvClipper(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDBF.enDocNCClipper oEntity = new EdlDBF.enDocNCClipper();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountPIBr = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIBr"]);
                    oEntity.StdDoc = dr["StdDoc"].ToString().Trim();
                    oEntity.TmpNum = Bdl256.fnHelper.ConvertToInt32(dr["TmpNum"]);
                    oCollection.Add(oEntity);
                }
                #endregion

                #region SetCollection
                foreach (EdlDBF.enDocNCClipper item in oCollection)
                {
                    string docdate = "{d'" + Bdl256.fnHelper.ConvertToYYYY_MM_DD(item.DocDate) + "'}";
                    string candate = "{d'1999-01-01'}";
                    string cantip = "";
                    int cannum = 0;
                    if (!String.IsNullOrEmpty(item.StdDoc))
                    {
                        cantip = item.StdDoc.Substring(0, 2);
                        cannum = Convert.ToInt32(item.StdDoc.Substring(8, 8));
                        candate = "{d'" + item.StdDoc.Substring(23, 4) + "-" + item.StdDoc.Substring(20, 2) + "-" + item.StdDoc.Substring(17, 2) + "'}";
                    }
                    oSQLClip.Add(new EdlDBF.enSQLClipper()
                    {
                        CodCli = item.CustomerID,
                        DocTip = item.Doc,
                        DocPto = item.DocPto,
                        DocNum = item.DocNum,
                        DocFec = docdate,
                        ImpTop = item.Amount,
                        ImpPib = item.AmountPIBr,
                        TmpNum = item.TmpNum,
                        CanTip = cantip,
                        CanNum = cannum,
                        CanFec = candate,
                        NotDes = item.StdDoc
                    });
                }
                #endregion

                #region SQLBOS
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
                        foreach (EdlDBF.enSQLClipper item in oSQLClip)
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
                #endregion
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdRecBos
        public string UpdRecBos(string Path, string UserLog)
        {
            string RetVal = "";
            try
            {
                string SQLDBF = Path + "SQLRECBOS";
                string sBase = SQLDBF;
                List<EdlDBF.enSQLREClipper> oSQLClip = new List<EdlDBF.enSQLREClipper>();

                #region UpdInvoices
                #region GetDocClipper
                string sSelect = "";
                sSelect = "SELECT * FROM " + SQLDBF + " WHERE RETVAL=1";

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
                            EdlDBF.enSQLREClipper Invoice = new EdlDBF.enSQLREClipper();
                            Invoice.Recibo = Bdl256.fnHelper.ConvertToInt32(dr["Recibo"]);
                            Invoice.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DOCID"]);
                            Invoice.DocIDD = Bdl256.fnHelper.ConvertToInt32(dr["DOCIDD"]);
                            Invoice.DocIDC = Bdl256.fnHelper.ConvertToInt32(dr["DOCIDC"]);
                            oSQLClip.Add(Invoice);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                #endregion

                DalDBF.daUpdDBF oDal = new DalDBF.daUpdDBF();
                int Flag = -1;
                try
                {
                    string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oSQLClip);
                    string XmlPath = "ArrayOfEnSQLREClipper/enSQLREClipper";
                    Flag = oDal.UpdInvoicesPago(XmlPath, XmlCollection, UserLog);
                    if (Flag != -1)
                    {
                        #region DelDocClipper
                        string CMDDelete = "DELETE FROM " + SQLDBF + " WHERE RETVAL=1";
                        sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                            System.IO.Path.GetDirectoryName(sBase);
                        using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                        {
                            try
                            {
                                dbConn.Open();
                                System.Data.Odbc.OdbcCommand oDel = new System.Data.Odbc.OdbcCommand(CMDDelete, dbConn);
                                oDel.ExecuteNonQuery();
                                dbConn.Close();
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }
                        #endregion
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    oDal = null;
                }
                #endregion

                List<EdlDBF.enDocREClipper> oInvoices = new List<EdlDBF.enDocREClipper>();
                #region GetInvoices
                try
                {
                    DataTable dt = oDal.GetInvoicesPago(UserLog);
                    foreach (DataRow dr in dt.Rows)
                    {
                        EdlDBF.enDocREClipper oEntity = new EdlDBF.enDocREClipper();
                        oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oEntity.DocIDD = Bdl256.fnHelper.ConvertToInt32(dr["DocIDD"]);
                        oEntity.DocIDC = Bdl256.fnHelper.ConvertToInt32(dr["DocIDC"]);
                        oEntity.DocD = dr["DocD"].ToString().Trim();
                        oEntity.DocC = dr["DocC"].ToString().Trim();
                        oEntity.PayNum = Bdl256.fnHelper.ConvertToInt32(dr["PayNum"]);
                        oEntity.PayDate = Bdl256.fnHelper.ConvertToDateTime(dr["PayDate"]);
                        oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                        oEntity.CustDocDID = Bdl256.fnHelper.ConvertToInt32(dr["CustDocDID"]);
                        oEntity.CustDocCID = Bdl256.fnHelper.ConvertToInt32(dr["CustDocCID"]);
                        oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                        oInvoices.Add(oEntity);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                #endregion

                #region Process
                oSQLClip.Clear();
                foreach (EdlDBF.enDocREClipper item in oInvoices)
                {
                    oSQLClip.Add(new EdlDBF.enSQLREClipper()
                    {
                        Recibo = item.PayNum,
                        CodCli = item.CustomerID,
                        CodCliD = item.CustDocDID,
                        DocTipD = item.DocD.Substring(0, 2),
                        DocPtoD = Convert.ToInt32(item.DocD.Substring(3, 5)),
                        DocNumD = Convert.ToInt32(item.DocD.Substring(8, 8)),
                        CodCliC = item.CustDocCID,
                        DocTipC = item.DocC.Substring(0, 2),
                        DocPtoC = Convert.ToInt32(item.DocC.Substring(3, 5)),
                        DocNumC = Convert.ToInt32(item.DocC.Substring(8, 8)),
                        DocID = item.DocID,
                        DocIDD = item.DocIDD,
                        DocIDC = item.DocIDC,
                        ImpPag = item.Amount
                    });
                }

                string CMDBase = "INSERT INTO " + SQLDBF + " (RECIBO,CODCLI,CODCLID,DOCTIPD,DOCPTOD,DOCNUMD,CODCLIC,DOCTIPC,DOCPTOC,DOCNUMC,IMPPAG,DOCID,DOCIDD,DOCIDC,RETVAL) VALUES (";
                sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        foreach (EdlDBF.enSQLREClipper item in oSQLClip)
                        {
                            string dbCmd = CMDBase +
                                item.Recibo.ToString() + "," +
                                item.CodCli.ToString() + "," +
                                item.CodCliD.ToString() + "," +
                                "'" + item.DocTipD.ToString() + "'," +
                                item.DocPtoD.ToString() + "," +
                                item.DocNumD.ToString() + "," +
                                item.CodCliC.ToString() + "," +
                                "'" + item.DocTipC.ToString() + "'," +
                                item.DocPtoC.ToString() + "," +
                                item.DocNumC.ToString() + "," +
                                item.ImpPag.ToString().Replace(",", ".") + "," +
                                item.DocID.ToString() + "," +
                                item.DocIDD.ToString() + "," +
                                item.DocIDC.ToString() + "," +
                                "0)";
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
                #endregion
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion
    }
}