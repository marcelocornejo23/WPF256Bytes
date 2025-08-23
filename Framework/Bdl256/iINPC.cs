using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Bdl256
{
    interface iENPC
    {
        #region Properties
        string spGetList { get; set; }
        #endregion

        #region Methods
        DataTable GetList(string UserLog);
        DataTable GetList(int EntityID, string UserLog);
        #endregion
    }

    public class bdENPC : iENPC
    {
        #region Properties
        private string spgetlist;
        public string spGetList
        {
            get { return spgetlist; }
            set { spgetlist = value; }
        }
        #endregion

        #region GetList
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

        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@EntityID", SqlDbType.Int).Value = EntityID;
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

    interface iINPC
    {
        #region Properties
        string spGetList { get; set; }
        string spGetData { get; set; }
        string spAddData { get; set; }
        string spUpdData { get; set; }
        string spActData { get; set; }
        string spDelData { get; set; }
        string spRepData { get; set; }
        #endregion

        #region Methods
        DataTable GetList(string UserLog);
        DataTable GetData(string Condition, string UserLog);
        DataTable GetData(string Condition, string UserLog, bool Pages, int MaxRecordsUI);
        Task<DataTable> GetDataAsync(string Condition, string UserLog, bool Pages, CancellationToken cancellationToken);
        int ActData(string XmlPath, string XmlEntity, bool? Active, bool? Enabled, string UserLog);
        int ActData(string XmlPath, string XmlEntity, string StdID, string UserLog);
        int DelData(string XmlPath, string XmlEntity, string UserLog);
        Task<DataTable> RepData(int Report, string UserLog, CancellationToken cancellationToken);
        DataTable ParData();
        #endregion
    }

    public class baINPC : iINPC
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

        private string spgetdetails;
        public string spGetDetails
        {
            get { return spgetdetails; }
            set { spgetdetails = value; }
        }

        private string spadddata;
        public string spAddData
        {
            get { return spadddata; }
            set { spadddata = value; }
        }

        private string spupddata;
        public string spUpdData
        {
            get { return spupddata; }
            set { spupddata = value; }
        }

        private string spactdata;
        public string spActData
        {
            get { return spactdata; }
            set { spactdata = value; }
        }

        private string spdeldata;
        public string spDelData
        {
            get { return spdeldata; }
            set { spdeldata = value; }
        }

        private string sprepdata;
        public string spRepData
        {
            get { return sprepdata; }
            set { sprepdata = value; }
        }

        private string sppardata;
        public string spParData
        {
            get { return sppardata; }
            set { sppardata = value; }
        }

        private string spupdcollections;
        public string spUpdCollections
        {
            get { return spupdcollections; }
            set { spupdcollections = value; }
        }
        #endregion

        #region GetList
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

        #region GetDataPages
        public DataTable GetData(string Condition, string UserLog, bool Pages, int MaxRecordsUI)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(spGetData, oCon))
                {
                    oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Condition", SqlDbType.NVarChar, 500).Value = Condition;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar, 20).Value = UserLog;
                    SqlParameter pPageNum = oCmd.Parameters.Add("@PageNum", SqlDbType.Int);
                    SqlParameter pMaxRows = oCmd.Parameters.Add("@MaxRows", SqlDbType.Int);
                    pMaxRows.Direction = ParameterDirection.Output;
                    oCon.Open();
                    if (!Pages)
                    {
                        pPageNum.Value = 1;
                        using (SqlDataAdapter da = new SqlDataAdapter(oCmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    else
                    {
                        bool morePages = true;
                        int pageNum = 1;
                        bool schemaCreated = false;
                        int totalRecords = 0;
                        int maxRecords = 0;

                        while (morePages)
                        {
                            pPageNum.Value = pageNum;

                            using (SqlDataReader reader = oCmd.ExecuteReader())
                            {
                                if (!schemaCreated)
                                {
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
                                    }
                                    schemaCreated = true;
                                }

                                while (reader.Read())
                                {
                                    DataRow row = dt.NewRow();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                                    }
                                    dt.Rows.Add(row);
                                }
                            }

                            if (pageNum == 1 && dt.Rows.Count > 0)
                            {
                                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalRecords"]);
                                maxRecords = (pMaxRows.Value != DBNull.Value) ? Convert.ToInt32(pMaxRows.Value) : 1000;

                                // Acá verificamos si el total supera el límite
                                if (MaxRecordsUI>0 && totalRecords > MaxRecordsUI)
                                {
                                    throw new Exception($"LA CONSULTA TRAE DEMASIADOS REGISTROS ({totalRecords}). POR FAVOR REDEFINA SU BUSQUEDA PARA NO SUPERAR LOS {MaxRecordsUI} REGISTROS MAXIMOS PERMITIDOS.");
                                }
                            }

                            int totalPages = (int)Math.Ceiling((double)totalRecords / maxRecords);
                            morePages = pageNum < totalPages;
                            pageNum++;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region GetDataAsync SIN USO
        public async Task<DataTable> GetDataAsync(string Condition, string UserLog, bool Pages, CancellationToken cancellationToken = default)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(spGetData, oCon))
                {
                    oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Condition", SqlDbType.NVarChar, 500).Value = Condition;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar, 20).Value = UserLog;
                    SqlParameter pPageNum = oCmd.Parameters.Add("@PageNum", SqlDbType.Int);
                    SqlParameter pMaxRows = oCmd.Parameters.Add("@MaxRows", SqlDbType.Int);
                    pMaxRows.Direction = ParameterDirection.Output;
                    await oCon.OpenAsync(cancellationToken);
                    if (!Pages)
                    {
                        pPageNum.Value = 1;
                        using (SqlDataAdapter da = new SqlDataAdapter(oCmd))
                        {
                            await Task.Run(() => da.Fill(dt), cancellationToken);
                        }
                    }
                    else
                    {
                        bool morePages = true;
                        int pageNum = 1;
                        bool schemaCreated = false;
                        int totalRecords = 0;
                        int maxRecords = 0;
                        while (morePages)
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            pPageNum.Value = pageNum;
                            using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(cancellationToken))
                            {
                                if (!schemaCreated)
                                {
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
                                    }
                                    schemaCreated = true;
                                }
                                while (await reader.ReadAsync(cancellationToken))
                                {
                                    cancellationToken.ThrowIfCancellationRequested();

                                    DataRow row = dt.NewRow();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        row[i] = await reader.IsDBNullAsync(i, cancellationToken) ? DBNull.Value : reader.GetValue(i);
                                    }
                                    dt.Rows.Add(row);
                                }
                            }
                            if (pageNum == 1 && dt.Rows.Count > 0)
                            {
                                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalRecords"]);
                                maxRecords = (pMaxRows.Value != DBNull.Value) ? Convert.ToInt32(pMaxRows.Value) : 1000;
                            }
                            int totalPages = (int)Math.Ceiling((double)totalRecords / maxRecords);
                            morePages = pageNum < totalPages;
                            pageNum++;
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region ActData
        public int ActData(string XmlPath, string XmlEntity, string StdID, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spActData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@StdID", SqlDbType.Char, 1).Value = StdID;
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

        public int ActData(string XmlPath, string XmlEntity, bool? Active, bool? Enabled, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spActData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@Active", SqlDbType.Bit).Value = (Active == null) ? DBNull.Value : (object)Active;
                oCmd.Parameters.Add("@Enabled", SqlDbType.Bit).Value = (Enabled == null) ? DBNull.Value : (object)Enabled;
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

        #region DelData
        public int DelData(string XmlPath, string XmlEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spDelData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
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

        #region RepData
        public async Task<DataTable> RepData(int Filter, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(spRepData, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region ParData
        public DataTable ParData()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spParData, oCon);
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
    }

    public class bdINPC : baINPC
    {
        #region AddData
        public string AddData(string XmlPath, string XmlEntity, string UserLog)
        {
            string RetVal = "";
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spAddData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parRetVal = new SqlParameter("@Retval", SqlDbType.VarChar, 100);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    RetVal = (string)parRetVal.Value;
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
            return RetVal;
        }
        #endregion

        #region UpdData
        public int UpdData(string XmlPath, string XmlEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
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

    interface iParameters
    {
        #region Properties
        string spGetParameters { get; set; }
        #endregion

        #region Methods
        DataTable GetParameters(string Condition);
        #endregion
    }

    public class bdParameters : iParameters
    {
        #region Properties
        private string spgetparameters;
        public string spGetParameters
        {
            get { return spgetparameters; }
            set { spgetparameters = value; }
        }
        #endregion

        #region GetParameters
        public DataTable GetParameters(string Condition)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetParameters, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Condition", SqlDbType.VarChar, 500).Value = Condition;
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

    interface iDocEnt
    {
        #region Properties
        string spGetData { get; set; }
        string spUpdData { get; set; }
        #endregion

        #region Methods
        DataTable GetData(string Condition, string UserLog);
        int UpdData(string XmlPath, string XmlEntity, string UserLog);
        #endregion
    }

    public class bdDocEnt : iDocEnt
    {
        #region Properties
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

        #region UpdData
        public int UpdData(string XmlPath, string XmlEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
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

    interface iDocDoc
    {
        #region Properties
        string spGetData { get; set; }
        string spAddData { get; set; }
        string spUpdData { get; set; }
        #endregion

        #region Methods
        DataTable GetData(string Condition, string UserLog);
        string AddData(string XmlPath, string XmlEntity, string UserLog);
        int UpdData(string XmlPath, string XmlEntity, string UserLog);
        #endregion
    }

    public class bdDocDoc : iDocDoc
    {
        #region Properties
        private string spgetdata;
        public string spGetData
        {
            get { return spgetdata; }
            set { spgetdata = value; }
        }
        private string spadddata;
        public string spAddData
        {
            get { return spadddata; }
            set { spadddata = value; }
        }
        private string spupddata;
        public string spUpdData
        {
            get { return spupddata; }
            set { spupddata = value; }
        }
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

        #region AddData
        public string AddData(string XmlPath, string XmlEntity, string UserLog)
        {
            string RetVal = "";
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spAddData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parRetVal = new SqlParameter("@Retval", SqlDbType.VarChar, 100);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    RetVal = (string)parRetVal.Value;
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
            return RetVal;
        }
        #endregion

        #region UpdData
        public int UpdData(string XmlPath, string XmlEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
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
