using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daInvoices : Bdl256.bdINPC
    {
        public daInvoices()
        {
            spGetData = "[sal].[uspGetDocsInvoices]";
            spDelData = "[sal].[uspDelDocsInvoices]";
            spActData = "[sal].[uspActDocsInvoices]";
        }

        public DataTable GetAsocDoc(string Doc, int CbteTipo, int DocPto, int DocNum, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetAsocDoc]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@CbteTipo", SqlDbType.Int).Value = CbteTipo;
                oCmd.Parameters.Add("@DocPto", SqlDbType.Int).Value = DocPto;
                oCmd.Parameters.Add("@DocNum", SqlDbType.Int).Value = DocNum;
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
    }
}

