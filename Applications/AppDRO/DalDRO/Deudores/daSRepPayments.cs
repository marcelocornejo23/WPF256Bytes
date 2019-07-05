using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO.Deudores
{
    public class daRepPayments
    {
        #region RepPayments
        public DataTable RepData(int Report, int CustomerID,
            int SPersonID, int CustGroupID, int CustTypeID, string ProvinceID,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 1:
                        SpName = "[sal].[uspRepPaymentsDet]";
                        break;
                    case 2:
                        SpName = "[sal].[uspRepPaymentsSum]";
                        break;
                    case 3:
                        SpName = "[sal].[uspRepPaymentsMen]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@SPersonID", SqlDbType.TinyInt).Value = SPersonID;
                oCmd.Parameters.Add("@CustGroupID", SqlDbType.Int).Value = CustGroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = String.IsNullOrEmpty(ProvinceID) ? "" : ProvinceID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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
