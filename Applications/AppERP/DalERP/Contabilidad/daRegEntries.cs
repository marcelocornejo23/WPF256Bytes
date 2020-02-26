using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daRegEntries
    {
        #region EntriesHeader
        public DataTable EntriesHeader(int SubDiaID, string DocTyp, string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[acc].[uspGetRegEntriesHeader]";
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SubDiaID", SqlDbType.Int).Value = SubDiaID;
                oCmd.Parameters.Add("@DocTyp", SqlDbType.Char, 2).Value = DocTyp;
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

        #region EntriesDetail
        public DataTable EntriesDetail(int SubDiaID, string DocTyp, string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[acc].[uspGetRegEntriesDetail]";
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SubDiaID", SqlDbType.Int).Value = SubDiaID;
                oCmd.Parameters.Add("@DocTyp", SqlDbType.Char, 2).Value = DocTyp;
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

        #region UpdEntries
        public int UpdEntries(string XmlPath, string XmlEntity,
            string XmlPathEntries, string XmlPathEntriesDetail, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[acc].[uspUpdRegEntries]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathEntries", SqlDbType.VarChar).Value = XmlPathEntries;
                oCmd.Parameters.Add("@XmlPathEntriesDetail", SqlDbType.VarChar).Value = XmlPathEntriesDetail;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    Flag = (int)parReturn.Value;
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
            return Flag;
        }
        #endregion
    }
}
