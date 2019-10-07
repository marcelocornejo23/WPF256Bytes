using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Acreedores
{
    public class daFacTypes : Bdl256.bdINPC
    {
        public daFacTypes()
        {
            spGetList = "[pur].[uspGetFacTypes]";
            spGetData = "[pur].[uspGetCrudFacTypes]";
            spAddData = "[pur].[uspAddCrudFacTypes]";
            spUpdData = "[pur].[uspUpdCrudFacTypes]";
            spActData = "[pur].[uspActCrudFacTypes]";
            spDelData = "[pur].[uspDelCrudFacTypes]";
        }
    }

    public class daFacCommercials : Bdl256.bdINPC
    {
        public daFacCommercials()
        {
            spGetData = "[pur].[uspGetCrudFacCommercials]";
            spUpdData = "[pur].[uspUpdCrudFacCommercials]";
        }
    }
    public class daFacAccounting : Bdl256.bdINPC
    {
        public daFacAccounting()
        {
            spGetData = "[pur].[uspGetCrudFacAccounting]";
            spUpdData = "[pur].[uspUpdCrudFacAccounting]";
        }
    }
    public class daFacTypeSupp
    {
        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetFacTypeSupp]", oCon);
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


