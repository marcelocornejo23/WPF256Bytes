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
        public void GetInvoices(Edl256.FullObservableCollection<EdlDRO.Deudores.enDocREClipper> oEntities,
            string UserLog)
        {
            List<EdlDRO.Deudores.enDocREClipper> oInvoices = new List<EdlDRO.Deudores.enDocREClipper>();
            DalDRO.Deudores.daRegsREClipper oDal = new DalDRO.Deudores.daRegsREClipper();
            try
            {
                DataTable dt = oDal.GetInvoices(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enDocREClipper oEntity = new EdlDRO.Deudores.enDocREClipper();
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
                oEntities.Clear();
                oEntities.AddRange(oInvoices.OrderBy(x => x.PayNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdInvoices
        public void UpdInvoices(string UserLog)
        {
            List<EdlDRO.Deudores.enSQLREClipper> oCollection = GetDocClipper(UserLog);
            DalDRO.Deudores.daRegsREClipper oDal = new DalDRO.Deudores.daRegsREClipper();
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnSQLREClipper/enSQLREClipper";
                Flag = oDal.UpdInvoices(XmlPath, XmlCollection, UserLog);
                if (Flag != -1)
                {
                    DelDocClipper(UserLog);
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
        }
        #endregion

        #region GetDocClipper
        private List<EdlDRO.Deudores.enSQLREClipper> GetDocClipper(string UserLog)
        {
            List<EdlDRO.Deudores.enSQLREClipper> Invoices = new List<EdlDRO.Deudores.enSQLREClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string CTC = Path + "SQLREBOS";
                string sBase = CTC;
                string sSelect = "";
                sSelect = "SELECT * FROM " + CTC + " WHERE RETVAL=1";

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
                            EdlDRO.Deudores.enSQLREClipper Invoice = new EdlDRO.Deudores.enSQLREClipper();
                            Invoice.Recibo = Bdl256.fnHelper.ConvertToInt32(dr["Recibo"]);
                            Invoice.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DOCID"]);
                            Invoice.DocIDD = Bdl256.fnHelper.ConvertToInt32(dr["DOCIDD"]);
                            Invoice.DocIDC = Bdl256.fnHelper.ConvertToInt32(dr["DOCIDC"]);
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

        #region UpdDocClipper
        public void UpdDocClipper(List<EdlDRO.Deudores.enSQLREClipper> oCollection, string UserLog)
        {
            List<EdlDRO.Deudores.enSQLREClipper> Invoices = new List<EdlDRO.Deudores.enSQLREClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string SQLDBF = Path + "SQLRECBOS";
                string sBase = SQLDBF;
                string CMDBase = "INSERT INTO " + SQLDBF + " (RECIBO,CODCLI,CODCLID,DOCTIPD,DOCPTOD,DOCNUMD,CODCLIC,DOCTIPC,DOCPTOC,DOCNUMC,IMPPAG,DOCID,DOCIDD,DOCIDC,RETVAL) VALUES (";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        foreach (EdlDRO.Deudores.enSQLREClipper item in oCollection)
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region DelDocClipper
        private void DelDocClipper(string UserLog)
        {
            List<EdlDRO.Deudores.enSQLREClipper> Invoices = new List<EdlDRO.Deudores.enSQLREClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string SQLDBF = Path + "SQLRECBOS";
                string sBase = SQLDBF;
                string CMDDelete = "DELETE FROM " + SQLDBF + " WHERE RETVAL=1";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
