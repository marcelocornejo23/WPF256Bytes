using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Estadisticas
{
    public class daPPayments
    {
        #region RepPPayments
        public DataTable RepData(int Report, int STypes, 
            int SupplierID, int InvTypeID, 
            int GroupID, int SuppTypeID, int ProvinceID,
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
                                SpName = "[stt].[uspRepPPaymentsSum]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenSum]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsExpSum]";
                                break;
                        }
                        break;
                    case 1:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsMen]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenMen]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsExpMen]";
                                break;
                        }
                        break;
                    case 2:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsWek]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccou" +
                                    "ntsPenWek]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsExpWek]";
                                break;
                        }
                        break;
                    case 3:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsWed]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenWed]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsExpWed]";
                                break;
                        }
                        break;
                    case 4:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsDay]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenDay]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsExpDay]";
                                break;
                        }
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = SupplierID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                oCmd.Parameters.Add("@SuppTypeID", SqlDbType.Int).Value = SuppTypeID;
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
