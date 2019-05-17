using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDBF
{
    public class ClipperSQL
    {
        #region UpdData
        public int UpdData(string dbfPath, string dbfName, string SpName, string UserLog)
        {
            int RetVal = 0;
            try
            {
                string dbfFile = dbfPath + dbfName + ".DBF";
                string dbfQuer = "SELECT * FROM " + dbfFile;
                string dbfConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(dbfFile);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(dbfConn))
                {
                    try
                    {
                        dbConn.Open();
                        System.Data.Odbc.OdbcDataAdapter da = new System.Data.Odbc.OdbcDataAdapter(dbfQuer, dbConn);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dbConn.Close();
                        DataSet ds = new DataSet();
                        ds.Tables.Add(dt);

                        //ds.WriteXml(@"C:\SQL\Golfers.xml",XmlWriteMode.WriteSchema);
                        //string XmlCollection = System.IO.File.ReadAllText(@"C:\SQL\Golfers.xml");

                        string XmlCollection = ds.GetXml();
                        string XmlPath = "NewDataSet/Table1";
                        RetVal = SqlData(SpName, XmlPath, XmlCollection, UserLog);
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
            return RetVal;
        }
        #endregion

        #region SqlData
        public int SqlData(string SpName, string XmlPath, string XmlCollection, string UserLog)
        {
            int Rows = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.NVarChar).Value = XmlCollection;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Rows", SqlDbType.Int);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    Rows = (int)parReturn.Value;
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Rows;
        }
        #endregion
    }
}
