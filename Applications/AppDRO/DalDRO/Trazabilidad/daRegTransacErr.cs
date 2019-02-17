using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO.Trazabilidad
{
    public class daRegTransacErr
    {
        #region GetData
        public DataTable GetData(string State, 
            string Doc, int DocPto, int DocNum,
            int SLogAgentID, int PLogAgentID, 
            int ProductID, int SerialID, 
            long TransNum, int ErrorID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspGetTransacErr]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@State", SqlDbType.Char, 1).Value = State;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@DocPto", SqlDbType.Int).Value = DocPto;
                oCmd.Parameters.Add("@DocNum", SqlDbType.Int).Value = DocNum;
                oCmd.Parameters.Add("@SLogAgentID", SqlDbType.Int).Value = SLogAgentID;
                oCmd.Parameters.Add("@PLogAgentID", SqlDbType.Int).Value = PLogAgentID;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@SerialID", SqlDbType.Int).Value = SerialID;
                oCmd.Parameters.Add("@TransNum", SqlDbType.BigInt).Value = TransNum;
                oCmd.Parameters.Add("@ErrorID", SqlDbType.Int).Value = ErrorID;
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

        #region UpdData
        public int UpdData(string XmlPath, string XmlCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspUpdTransacErr]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.NVarChar).Value = XmlCollection;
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