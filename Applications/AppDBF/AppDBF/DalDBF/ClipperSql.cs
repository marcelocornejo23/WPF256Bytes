using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daldbf
{
    public class ClipperSQL
    {
        #region UpdData
        public void UpdData(string dbfPath, string dbfName, string SpName)
        {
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
                        string Xml = ds.GetXml();
                        int a = 1;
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
