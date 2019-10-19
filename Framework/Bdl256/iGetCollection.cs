using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bdl256
{
    interface iGetCollection
    {
        #region Properties
        string spGetList { get; set; }
        string spGetListById { get; set; }
        #endregion

        #region Methods
        DataTable GetList();
        DataTable GetListById(int Id);
        DataTable GetListById(string Id);
        #endregion
    }

    public class bdGetCollection : iGetCollection
    {
        #region Properties
        private string spgetlist;

        public string spGetList
        {
            get { return spgetlist; }
            set { spgetlist = value; }
        }
        private string spgetlistbyid;

        public string spGetListById
        {
            get { return spgetlistbyid; }
            set { spgetlistbyid = value; }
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
        #endregion

        #region GetListUserLog
        public DataTable GetList(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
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

        #region GetListFilter
        public DataTable GetList(int Filter, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Filter", SqlDbType.Int).Value = Filter;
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

        #region GetListById
        public DataTable GetListById(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Id", SqlDbType.Int).Value = Id;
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

        public DataTable GetListById(string Id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Id", SqlDbType.VarChar, 10).Value = Id;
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
