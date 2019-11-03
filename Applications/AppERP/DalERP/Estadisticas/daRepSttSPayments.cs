using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Estadisticas
{
    public class daSPayments
    {
        #region RepSPayments
        public DataTable RepData(int Report, int STypes, 
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsSum]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenSum]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsExpSum]";
                                break;
                        }
                        break;
                    case 1:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsMen]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenMen]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsExpMen]";
                                break;
                        }
                        break;
                    case 2:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsWek]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccou" +
                                    "ntsPenWek]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsExpWek]";
                                break;
                        }
                        break;
                    case 3:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsWed]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenWed]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsExpWed]";
                                break;
                        }
                        break;
                    case 4:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsDay]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenDay]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsExpDay]";
                                break;
                        }
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@SPersonID", SqlDbType.Int).Value = SPersonID;
                oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.Int).Value = CustTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = ProvinceID;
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
