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
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            //List<EdlDRO.Deudores.enDocREClipper> oClipPend = GetDocClipper(UserLog);
            List<EdlDRO.Deudores.enDocREClipper> oInvoices = new List<EdlDRO.Deudores.enDocREClipper>();
            DalDRO.Deudores.daRegsREClipper oDal = new DalDRO.Deudores.daRegsREClipper();
            try
            {
                DataTable dt = oDal.GetInvoices(Bdl256.fnHelper.DateToMM_DD_YYYY(DateIni),
                    Bdl256.fnHelper.DateToMM_DD_YYYY(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enDocREClipper oEntity = new EdlDRO.Deudores.enDocREClipper();
                    oEntity.PayNum = Bdl256.fnHelper.ConvertToInt32(dr["PayNum"]);
                    oEntity.PayDate = Bdl256.fnHelper.ConvertToDateTime(dr["PayDate"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oInvoices.Add(oEntity);
                    //bool flag = false;
                    //foreach (EdlDRO.Deudores.enDocREClipper item in oClipPend.Where(x=>x.DocNum==oEntity.DocNum))
                    //{
                    //    if(oEntity.Doc==item.Doc & oEntity.DocLet==item.DocLet &
                    //        oEntity.DocPto==item.DocPto & oEntity.DocNum==item.DocNum)
                    //    {
                    //        if(oEntity.Amount>=item.Amount)
                    //        {
                    //            flag = true;
                    //        }
                    //        break;
                    //    }
                    //}
                    //if(flag)
                    //    oInvoices.Add(oEntity);
                    //else
                    //{
                    //    int a = 1;
                    //}
                }
                oEntities.Clear();
                oEntities.AddRange(oInvoices.OrderBy(x => x.PayNum).
                    ThenBy(x=>x.DocDate).ThenBy(x=>x.Doc).ThenBy(x=>x.DocPto).ThenBy(x=>x.DocNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocClipper
        private List<EdlDRO.Deudores.enDocREClipper> GetDocClipper(string UserLog)
        {
            List<EdlDRO.Deudores.enDocREClipper> Invoices = new List<EdlDRO.Deudores.enDocREClipper>();
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "PathData").First().ParamValue.ToString();
                string CTC = Path + "CTCBOS";
                string sBase = CTC;
                string sSelect = "";
                sSelect = "SELECT a.com,a.suc,a.nro,a.fec,a.cod,a.imp,a.pag,a.pan,a.pgo " +
                    "FROM " + CTC + " a";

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
                            EdlDRO.Deudores.enDocREClipper Invoice = new EdlDRO.Deudores.enDocREClipper();
                            Invoice.DocLet = "C";
                            Invoice.Doc = dr["COM"].ToString().Trim();
                            Invoice.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                            Invoice.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Invoice.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["FEC"]);
                            Invoice.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Invoice.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["IMP"]) -
                                Bdl256.fnHelper.ConvertToDecimal(dr["PAG"]) -
                                Bdl256.fnHelper.ConvertToDecimal(dr["PAN"]);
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
                string SQLDBF = Path + "SQLREBOS";
                string sBase = SQLDBF;
                string CMDDelete = "DELETE FROM " + SQLDBF;
                string CMDBase = "INSERT INTO " + SQLDBF + " (CODCLI,DOCTIP,DOCPTO,DOCNUM,DOCFEC,IMPPAG,RETVAL) VALUES (";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        System.Data.Odbc.OdbcCommand oDel = new System.Data.Odbc.OdbcCommand(CMDDelete, dbConn);
                        oDel.ExecuteNonQuery();
                        foreach (EdlDRO.Deudores.enSQLREClipper item in oCollection)
                        {
                            string dbCmd = CMDBase +
                                item.CodCli.ToString() + "," +
                                "'"+item.DocTip.ToString() + "'," +
                                item.DocPto.ToString() + "," +
                                item.DocNum.ToString() + "," +
                                item.DocFec.ToString() + "," +
                                item.ImpPag.ToString().Replace(",",".")+",0)";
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
