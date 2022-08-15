using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SntDRO
{
    public class daTransInf
    {
        #region GetPendInfIC
        public DataTable GetPendInfIC(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfIC]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region GetPendInfRV
        public DataTable GetPendInfRV(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfRV]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region GetPendInfFV
        public DataTable GetPendInfFV(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfFV]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region GetPendInfDC
        public DataTable GetPendInfDC(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfDC]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region GetPendInfID
        public DataTable GetPendInfID(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfID]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region GetPendInfDE
        public DataTable GetPendInfDE(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfDE]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region GetPendInfPE
        public DataTable GetPendInfPE(string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = daTransHelper.GetPendTransmissions("[snt].[uspGetPendInfPE]", DateIni, DateEnd, UserLog);
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            return dt;
        }
        #endregion

        #region UpdData
        public string UpdData(string ProcType, string XmlPath, string XmlCollection, string UserLog)
        {
            string RetVal = "";
            int Flag = -1;
            try
            {
                string spName = "";
                switch (ProcType)
                {
                    case "I":
                        spName = "[snt].[uspUpdTransacInf]";
                        break;
                    case "A":
                        spName = "[snt].[uspUpdTransacAnn]";
                        break;
                    default:
                        spName = "[snt].[uspUpdTransacErr]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spName, oCon);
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
                RetVal = "Error Base de Datos: " + ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region LocData
        public int LocData(DateTime LocDate, string LocUser, string Doc, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspUpdTransacLoc]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@LocDate", SqlDbType.DateTime).Value = LocDate;
                oCmd.Parameters.Add("@LocUser", SqlDbType.VarChar).Value = LocUser;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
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

    public class daTransHelper
    {
        #region GetPendTransmissions
        public static DataTable GetPendTransmissions(string Sp, string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(Sp, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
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

    public class daWebService
    {
        #region UpdData
        public string UpdData(int ProcTypeID, string XmlPath, string XmlCollection, string UserLog)
        {
            string RetVal = "";
            int Flag = -1;
            try
            {
                string spName = "";
                switch (ProcTypeID)
                {
                    case 0:
                        spName = "[snt].[uspUpdAnmatAgentes]";
                        break;
                    case 1:
                        spName = "[snt].[uspUpdAnmatMedicamentos]";
                        break;
                    case 2:
                        spName = "[snt].[uspUpdAnmatStock]";
                        break;
                    case 3:
                        spName = "[snt].[uspUpdAnmatTransaccionesAlertadas]";
                        break;
                    case 4:
                        spName = "[snt].[uspUpdAnmatTransaccionesNoConfirmadas]";
                        break;
                    case 5:
                        spName = "[snt].[uspUpdAnmatTransaccionesInformadas]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spName, oCon);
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
                RetVal = "Error Base de Datos: " + ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region GetGtinPropios
        public DataTable GetGtinPropios(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspGetAnmatGtinPropios]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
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

        #region GetAnmatAgentes
        public DataTable GetAnmatAgentes(string Gln, string Cuit, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspGetAnmatAgentes]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Gln", SqlDbType.Char, 13).Value = Gln;
                oCmd.Parameters.Add("@Cuit", SqlDbType.Char, 11).Value = Cuit;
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

        #region UpdAnmatAgente
        public int UpdAnmatAgente(string XmlPath, string XmlCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspUpdAnmatAgente]", oCon);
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
    public class daBaseHelper
    {
        #region GetParameters
        public DataTable GetParameters()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[snt].[uspGetParameters]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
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
}
