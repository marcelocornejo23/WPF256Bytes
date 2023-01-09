using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daProdPacks : Bdl256.bdINPC
    {
        public daProdPacks()
        {
            spGetList = "[pro].[uspGetProdPacks]";
            spGetData = "[pro].[uspGetCrudProdPacks]";
            spAddData = "[pro].[uspAddCrudProdPacks]";
            spUpdData = "[pro].[uspUpdCrudProdPacks]";
            spDelData = "[pro].[uspDelCrudProdPacks]";
            spActData = "[pro].[uspActCrudProdPacks]";
        }

        #region GetSeries
        public DataTable GetSeries(int PackID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pro].[uspGetProdPacksSeries]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("PackID", SqlDbType.Int).Value = PackID;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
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
            return dt;
        }
        #endregion
    }
}

