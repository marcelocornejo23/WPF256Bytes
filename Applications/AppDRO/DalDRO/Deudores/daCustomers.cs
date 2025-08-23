using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace DalDRO
{
    public class daCustomers : Bdl256.bdINPC
    {
        public daCustomers()
        {
            spGetList = "[sal].[uspGetCustomers]";
            spGetData = "[sal].[uspGetCrudCustomers]";
            spAddData = "[sal].[uspAddCrudCustomers]";
            spUpdData = "[sal].[uspUpdCrudCustomers]";
            spDelData = "[sal].[uspDelCrudCustomers]";
            spActData = "[sal].[uspActCrudCustomers]";
        }

        #region GetList
        public DataTable GetList(string SearchText, bool SearchByID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetList, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
                oCmd.Parameters.Add("@SearchByID", SqlDbType.Bit).Value = SearchByID;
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

        #region GetSubAccounts
        public DataTable GetSubAccounts(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetCrudSubAccounts]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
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

        #region GetAdmDocs
        public DataTable GetAdmDocs(int EntityID, int EntityTypeID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetCrudAdmDocCust]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("EntityTypeID", SqlDbType.Int).Value = EntityTypeID;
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

        #region GetFacTypes
        public DataTable GetFacTypes(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetCrudFacTypesEnt]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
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

        #region GetPercepcionesIB
        public DataTable GetPercepcionesIB(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[acc].[uspGetCrudPercepcionesIBCust]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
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

        #region GetTaxes
        public DataTable GetTaxes(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[acc].[uspGetCrudTaxesCust]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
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

        #region GetEmails
        public DataTable GetEmails(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[gen].[uspGetCrudEmailsCust]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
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

        #region GetAgents
        public DataTable GetAgents(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetCrudAgentsCust]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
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

        #region GetBusinessAgents
        public DataTable GetBusinessAgents(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetCrudBusinessAgentCust]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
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
        public string AddData(string XmlPath, string XmlEntity,
            string XmlPathSubAccounts, string XmlPathAdmDocs,
            string XmlPathFacTypes, string XmlPathPercepcionesIB, 
            string XmlPathTaxes, string XmlPathEmails,
            string XmlPathAgents,string XmlPathBusinessAgents,
            string UserLog)
        {
            string RetVal = "";
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spAddData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathSubAccounts", SqlDbType.VarChar).Value = XmlPathSubAccounts;
                oCmd.Parameters.Add("@XmlPathAdmDocs", SqlDbType.VarChar).Value = XmlPathAdmDocs;
                oCmd.Parameters.Add("@XmlPathFacTypes", SqlDbType.VarChar).Value = XmlPathFacTypes;
                oCmd.Parameters.Add("@XmlPathPercepcionesIB", SqlDbType.VarChar).Value = XmlPathPercepcionesIB;
                oCmd.Parameters.Add("@XmlPathTaxes", SqlDbType.VarChar).Value = XmlPathTaxes;
                oCmd.Parameters.Add("@XmlPathEmails", SqlDbType.VarChar).Value = XmlPathEmails;
                oCmd.Parameters.Add("@XmlPathAgents", SqlDbType.VarChar).Value = XmlPathAgents;
                oCmd.Parameters.Add("@XmlPathBusinessAgents", SqlDbType.VarChar).Value = XmlPathBusinessAgents;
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
        public int UpdData(string XmlPath, string XmlEntity,
            string XmlPathSubAccounts, string XmlPathAdmDocs,
            string XmlPathFacTypes, string XmlPathPercepcionesIB, 
            string XmlPathTaxes, string XmlPathEmails,
            string XmlPathAgents, string XmlPathBusinessAgents,
            string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathSubAccounts", SqlDbType.VarChar).Value = XmlPathSubAccounts;
                oCmd.Parameters.Add("@XmlPathAdmDocs", SqlDbType.VarChar).Value = XmlPathAdmDocs;
                oCmd.Parameters.Add("@XmlPathFacTypes", SqlDbType.VarChar).Value = XmlPathFacTypes;
                oCmd.Parameters.Add("@XmlPathPercepcionesIB", SqlDbType.VarChar).Value = XmlPathPercepcionesIB;
                oCmd.Parameters.Add("@XmlPathTaxes", SqlDbType.VarChar).Value = XmlPathTaxes;
                oCmd.Parameters.Add("@XmlPathEmails", SqlDbType.VarChar).Value = XmlPathEmails;
                oCmd.Parameters.Add("@XmlPathAgents", SqlDbType.VarChar).Value = XmlPathAgents;
                oCmd.Parameters.Add("@XmlPathBusinessAgents", SqlDbType.VarChar).Value = XmlPathBusinessAgents;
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

        #region RepDataGen
        public async Task<DataTable> RepDataGen(int Filter, int InvTypeID, int GroupID,
            int SPersonID, int CustTypeID, int ProvinceID, int CityID,
            int SManagerID, int AManagerID, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sal].[uspRepCustomersGen]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@SPersonID", SqlDbType.TinyInt).Value = SPersonID;
                    oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                    oCmd.Parameters.Add("@ProvinceID", SqlDbType.TinyInt).Value = ProvinceID;
                    oCmd.Parameters.Add("@CityID", SqlDbType.Int).Value = CityID;
                    oCmd.Parameters.Add("@SManagerID", SqlDbType.TinyInt).Value = SManagerID;
                    oCmd.Parameters.Add("@AManagerID", SqlDbType.TinyInt).Value = AManagerID;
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

        #region RepDataCom
        public async Task<DataTable> RepDataCom(int Filter, int InvTypeID, int GroupID,
            int SPersonID, int CustTypeID, string FilComID, string FilPayID,
            int PayTypeID, int PayMethID, string DaysDue, string FDiscount, 
            int PListID, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sal].[uspRepCustomersCom]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@SPersonID", SqlDbType.TinyInt).Value = SPersonID;
                    oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                    oCmd.Parameters.Add("@FilComID", SqlDbType.Char).Value = FilComID;
                    oCmd.Parameters.Add("@FilPayID", SqlDbType.Char).Value = FilPayID;
                    oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                    oCmd.Parameters.Add("@PayMethID", SqlDbType.TinyInt).Value = PayMethID;
                    oCmd.Parameters.Add("@DaysDue", SqlDbType.Char).Value = DaysDue;
                    oCmd.Parameters.Add("@FDiscount", SqlDbType.Char).Value = FDiscount;
                    oCmd.Parameters.Add("@PListID", SqlDbType.TinyInt).Value = PListID;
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
    }

    public class daDocCustomers : Bdl256.bdDocEnt
    {
        public daDocCustomers()
        {
            spGetData = "[sal].[uspGetCrudCustomers]";
            spUpdData = "[sal].[uspUpdDocsCustomers]";
        }

        #region GetList
        public DataTable GetList(string SearchText, bool SearchByID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetCustomersDro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
                oCmd.Parameters.Add("@SearchByID", SqlDbType.Bit).Value = SearchByID;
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

