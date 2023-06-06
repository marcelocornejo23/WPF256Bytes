using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daDosageForms : Bdl256.bdINPC
    {
        public daDosageForms()
        {
            spGetList = "[alf].[uspGetDosageForms]";
            spGetData = "[alf].[uspGetCrudDosageForms]";
            spAddData = "[alf].[uspAddCrudDosageForms]";
            spUpdData = "[alf].[uspUpdCrudDosageForms]";
            spDelData = "[alf].[uspDelCrudDosageForms]";
            spActData = "[alf].[uspActCrudDosageForms]";
        }

        #region GetDosageFormComps
        public DataTable GetDosageFormComps(int DosageID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pro].[uspGetDosageFormComps]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DosageID", SqlDbType.Int).Value = DosageID;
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

