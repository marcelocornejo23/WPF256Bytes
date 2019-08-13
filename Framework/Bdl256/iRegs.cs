using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bdl256
{
    interface iRegs
    {
        #region Properties
        string spGetList { get; set; }
        string spGetData { get; set; }
        string spUpdData { get; set; }
        #endregion

        #region Methods
        DataTable GetList();
        DataTable GetData(string Condition, string UserLog);
        int UpdData(string XmlPath, string XmlEntity, string UserLog);
        #endregion
    }

    public class bdRegs : iRegs
    {
        #region Properties
        private string spgetlist;
        public string spGetList
        {
            get { return spgetlist; }
            set { spgetlist = value; }
        }

        private string spgetdata;
        public string spGetData
        {
            get { return spgetdata; }
            set { spgetdata = value; }
        }

        private string spupddata;
        public string spUpdData
        {
            get { return spupddata; }
            set { spupddata = value; }
        }
        #endregion

        #region GetList
        public DataTable GetList()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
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

        public DataTable GetList(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar, 20).Value = UserLog;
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

        //public DataTable GetList(string Condition)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
        //        SqlCommand oCmd = new SqlCommand(spGetList, oCon);
        //        oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
        //        oCmd.CommandType = CommandType.StoredProcedure;
        //        oCmd.Parameters.Add("@Condition", SqlDbType.VarChar, 500).Value = Condition;
        //        try
        //        {
        //            oCon.Open();
        //            SqlDataAdapter da = new SqlDataAdapter(oCmd);
        //            da.Fill(dt);
        //        }
        //        catch (Exception exCmd)
        //        {
        //            throw exCmd;
        //        }
        //        finally
        //        {
        //            if (oCmd != null)
        //                oCmd = null;
        //            if (oCon != null)
        //                oCon.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return dt;
        //}
        #endregion

        #region GetData
        public DataTable GetData(string Condition, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Condition", SqlDbType.VarChar, 500).Value = Condition;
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

        #region GetData
        public DataTable GetData(int UserGroupID, int UserLevelID, int PadID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserGroupID", SqlDbType.Int).Value = UserGroupID;
                oCmd.Parameters.Add("@UserLevelID", SqlDbType.Int).Value = UserLevelID;
                oCmd.Parameters.Add("@PadID", SqlDbType.Int).Value = PadID;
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
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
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

        #region UpdData
        public int UpdData(int EntityID, string XmlPath, string XmlCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@EntityID", SqlDbType.Int).Value = EntityID;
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
