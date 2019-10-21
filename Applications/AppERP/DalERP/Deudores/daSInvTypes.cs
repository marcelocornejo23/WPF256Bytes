using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daInvTypes : Bdl256.bdINPC
    {
        public daInvTypes()
        {
            spGetList = "[sal].[uspGetInvTypes]";
            spGetData = "[sal].[uspGetCrudInvTypes]";
            spAddData = "[sal].[uspAddCrudInvTypes]";
            spUpdData = "[sal].[uspUpdCrudInvTypes]";
            spActData = "[sal].[uspActCrudInvTypes]";
            spDelData = "[sal].[uspDelCrudInvTypes]";
        }
    }

    #region InvTypesCust
    public class daInvTypesCust : Bdl256.bdGetCollection
    {
        public daInvTypesCust()
        {
            spGetList = "[sal].[uspGetInvTypesCust]";
        }
    }
    #endregion
    public class daInvTypesEnt
    {
        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetInvTypesEnt]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@EntityID", SqlDbType.Int).Value = EntityID;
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

