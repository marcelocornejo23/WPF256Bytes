using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daEvents : Bdl256.bdINPC
    {
        public daEvents()
        {
            spGetList = "[snt].[uspGetEvents]";
            spGetData = "[snt].[uspGetCrudEvents]";
            spAddData = "[snt].[uspAddCrudEvents]";
            spUpdData = "[snt].[uspUpdCrudEvents]";
            spDelData = "[snt].[uspDelCrudEvents]";
            spActData = "";
        }
    }

    public class daEventsDoc
    {
        #region GetList
        public DataTable GetList(int EventTypeID, int ATypeSID, int ATypeTID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspGetEventsDoc]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@EventTypeID", SqlDbType.Int).Value = EventTypeID;
                oCmd.Parameters.Add("@ATypeSID", SqlDbType.Int).Value = ATypeSID;
                oCmd.Parameters.Add("@ATypeTID", SqlDbType.Int).Value = ATypeTID;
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

