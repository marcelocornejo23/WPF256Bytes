using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Acreedores
{
    public class daInvTypes : Bdl256.bdINPC
    {
        public daInvTypes()
        {
            spGetList = "[pur].[uspGetInvTypes]";
            spGetData = "[pur].[uspGetCrudInvTypes]";
            spAddData = "[pur].[uspAddCrudInvTypes]";
            spUpdData = "[pur].[uspUpdCrudInvTypes]";
            spActData = "[pur].[uspActCrudInvTypes]";
            spDelData = "[pur].[uspDelCrudInvTypes]";
        }
    }

    public class daInvTypesEnt
    {
        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetInvTypesEnt]", oCon);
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

    #region InvTypesSupp
    public class daInvTypesSupp : Bdl256.bdGetCollection
    {
        public daInvTypesSupp()
        {
            spGetList = "[pur].[uspGetInvTypesSupp]";
        }
    }
    #endregion
}

