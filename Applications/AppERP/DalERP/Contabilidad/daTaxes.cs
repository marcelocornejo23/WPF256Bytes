using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daTaxes : Bdl256.bdINPC
    {
        public daTaxes()
        {
            spGetList = "[acc].[uspGetTaxes]";
            spGetData = "[acc].[uspGetCrudTaxes]";
            spAddData = "[acc].[uspAddCrudTaxes]";
            spUpdData = "[acc].[uspUpdCrudTaxes]";
            spDelData = "[acc].[uspDelCrudTaxes]";
            spActData = "[acc].[uspActCrudTaxes]";
        }

        #region GetList
        public DataTable GetList(int TaxGroupID, int TaxTypeID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@TaxGroupID", SqlDbType.Int).Value = TaxGroupID;
                oCmd.Parameters.Add("@TaxTypeID", SqlDbType.Int).Value = TaxTypeID;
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

