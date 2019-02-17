using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daIvaTasaTypes : Bdl256.bdINPC
    {
        public daIvaTasaTypes()
        {
            spGetList = "[acc].[uspGetIvaTasaTypes]";
            spGetData = "";
            spAddData = "";
            spUpdData = "";
            spDelData = "";
            spActData = "";
        }
    }
    public class daIvaTasas : Bdl256.bdINPC
    {
        public daIvaTasas()
        {
            spGetList = "[acc].[uspGetIvaTasas]";
            spGetData = "[acc].[uspGetCrudIvaTasas]";
            spAddData = "[acc].[uspAddCrudIvaTasas]";
            spUpdData = "[acc].[uspUpdCrudIvaTasas]";
            spDelData = "[acc].[uspDelCrudIvaTasas]";
            spActData = "[acc].[uspActCrudIvaTasas]";
        }

        #region GetList
        public DataTable GetList(int TaxGroupID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@TaxGroupID", SqlDbType.Int).Value = TaxGroupID;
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

