using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daFacTypes : Bdl256.bdINPC
    {
        public daFacTypes()
        {
            spGetList = "[sal].[uspGetFacTypes]";
            spGetData = "[sal].[uspGetCrudFacTypes]";
            spAddData = "[sal].[uspAddCrudFacTypes]";
            spUpdData = "[sal].[uspUpdCrudFacTypes]";
            spActData = "[sal].[uspActCrudFacTypes]";
            spDelData = "[sal].[uspDelCrudFacTypes]";
        }
    }

    public class daFacCommercials : Bdl256.bdINPC
    {
        public daFacCommercials()
        {
            spGetData = "[sal].[uspGetCrudFacCommercials]";
            spUpdData = "[sal].[uspUpdCrudFacCommercials]";
        }
    }
    public class daFacAccounting : Bdl256.bdINPC
    {
        public daFacAccounting()
        {
            spGetData = "[sal].[uspGetCrudFacAccounting]";
            spUpdData = "[sal].[uspUpdCrudFacAccounting]";
        }
    }
    public class daFacDocuments : Bdl256.bdINPC
    {
        public daFacDocuments()
        {
            spGetData = "[sal].[uspGetCrudFacDocuments]";
            spUpdData = "[sal].[uspUpdCrudFacDocuments]";
        }
    }
    public class daFacCommissions : Bdl256.bdINPC
    {
        public daFacCommissions()
        {
            spGetData = "[sal].[uspGetCrudFacCommissions]";
            spUpdData = "[sal].[uspUpdCrudFacCommissions]";
        }
    }
    public class daFacTypesEnt
    {
        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetFacTypesEnt]", oCon);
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

