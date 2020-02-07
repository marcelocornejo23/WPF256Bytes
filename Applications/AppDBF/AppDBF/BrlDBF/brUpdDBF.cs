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
                // obtiene los datos de SQL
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

                // actualiza SQLCLIBOS
                string SQLDBF = Path + "SQLCLIBOS";
                string sBase = SQLDBF;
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
                                item.CRV.ToString().Replace(",", ".")+ ")";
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
            catch (Exception exCmd)
            {
                RetVal = exCmd.Message;
            }
            return RetVal;
        }
        #endregion
    }
}
