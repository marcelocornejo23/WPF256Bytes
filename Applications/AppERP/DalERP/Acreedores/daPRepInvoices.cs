using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Acreedores
{
    public class daRepInvoices
    {
        #region RepInvoices
        public DataTable RepData(int Report, int SupplierID, int InvTypeID, int PayTypeID,
            int SuppGroupID, int SuppTypeID, string ProvinceID,
            string Doc, string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 1:
                        SpName = "[pur].[uspRepInvoicesDet]";
                        break;
                    case 2:
                        SpName = "[pur].[uspRepInvoicesSum]";
                        break;
                    case 3:
                        SpName = "[pur].[uspRepInvoicesMen]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = SupplierID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                oCmd.Parameters.Add("@SuppGroupID", SqlDbType.Int).Value = SuppGroupID;
                oCmd.Parameters.Add("@SuppTypeID", SqlDbType.TinyInt).Value = SuppTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = String.IsNullOrEmpty(ProvinceID) ? "" : ProvinceID;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = String.IsNullOrEmpty(Doc) ? "" : Doc;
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
