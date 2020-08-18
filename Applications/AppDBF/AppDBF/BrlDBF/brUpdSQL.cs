using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDBF
{
    public class brUpdSQL
    {
        #region UpdCliSql
        public string UpdCliSql(string Path, string UserLog)
        {
            string RetVal = "";
            try
            {
                List<EdlDBF.enUpdCliSql> oEntities = new List<EdlDBF.enUpdCliSql>();
                string SQLDBF = Path + "CLIBOS";
                string sBase = SQLDBF;
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                                   System.IO.Path.GetDirectoryName(sBase);
                string sSelect = "Select cod,vto,vth,cre,lcr,ven,rub From " + sBase;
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
                            EdlDBF.enUpdCliSql Entity = new EdlDBF.enUpdCliSql();
                            Entity.COD = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Entity.VTO = Bdl256.fnHelper.ConvertToInt32(dr["VTO"]);
                            Entity.VTH = Bdl256.fnHelper.ConvertToInt32(dr["VTH"]);
                            Entity.CRE = Bdl256.fnHelper.ConvertToDecimal(dr["CRE"]);
                            Entity.VEN = Bdl256.fnHelper.ConvertToInt32(dr["VEN"]);
                            Entity.RUB = Bdl256.fnHelper.ConvertToInt32(dr["RUB"]);
                            Entity.LCR = dr["LCR"].ToString().Trim();
                            oEntities.Add(Entity);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntities);
                string XmlPath = "ArrayOfEnUpdCliSql/enUpdCliSql";
                DalDBF.daUpdSQL oDal = new DalDBF.daUpdSQL();
                int Flag = oDal.UpdCustomers(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception exCmd)
            {
                RetVal = exCmd.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdFinSql
        public string UpdFinSql(string Path, string UserLog)
        {
            string RetVal = "";
            try
            {
                List<EdlDBF.enUpdFinSql> oEntities = new List<EdlDBF.enUpdFinSql>();
                string SQLDBF = Path + "CTCBOS";
                string sBase = SQLDBF;
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                                   System.IO.Path.GetDirectoryName(sBase);
                string sSelect = "Select cod,com,suc,nro,vth From " + sBase + " Where Vth>0 and Com<>'NC'";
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
                            EdlDBF.enUpdFinSql Entity = new EdlDBF.enUpdFinSql();
                            Entity.COD = Bdl256.fnHelper.ConvertToInt32(dr["COD"]);
                            Entity.COM = dr["COM"].ToString().Trim();
                            Entity.SUC = Bdl256.fnHelper.ConvertToInt32(dr["SUC"]);
                            Entity.NRO = Bdl256.fnHelper.ConvertToInt32(dr["NRO"]);
                            Entity.VTH = Bdl256.fnHelper.ConvertToInt32(dr["VTH"]);
                            oEntities.Add(Entity);
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntities);
                string XmlPath = "ArrayOfEnUpdFinSql/enUpdFinSql";
                DalDBF.daUpdSQL oDal = new DalDBF.daUpdSQL();
                int Flag = oDal.UpdInvFinDate(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception exCmd)
            {
                RetVal = exCmd.Message;
            }
            return RetVal;
        }
        #endregion
    }
}
