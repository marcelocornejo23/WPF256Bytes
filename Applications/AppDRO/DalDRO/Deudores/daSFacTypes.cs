using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Deudores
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

    #region FacTypesEntCommercials
    public class daFacTypesEntCommercials : Bdl256.bdGetCollection
    {
        public daFacTypesEntCommercials()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayTypeMethDays]";
        }
    }
    #endregion

    #region FacTypesEntPayTypeDays
    public class daFacTypesEntPayTypeDays : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypeDays()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayTypeDays]";
        }
    }
    #endregion

    #region FacTypesEntPriceList
    public class daFacTypesEntPriceList : Bdl256.bdGetCollection
    {
        public daFacTypesEntPriceList()
        {
            spGetList = "[sal].[uspGetFacTypesEntPriceList]";
        }
    }
    #endregion
}

