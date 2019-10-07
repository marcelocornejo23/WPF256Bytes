using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daFacTypes : Bdl256.bdINPC
    {
        public daFacTypes()
        {
            spGetList = "[sal].[uspGetFacTypes]";
            spGetData = "[sal].[uspGetCrudFacTypes]";
            spAddData = "[sal].[uspAddCrudFacTypes]";
            spUpdData = "[sal].[uspUpdCrudFacTypes]";
            spActData = "[sal].[uspActCrudFacTypes]";
            spDelData = "[sal].[uspDelCrudFacTypes]";
        }

        #region AddData
        public string AddData(string XmlPath, string XmlEntity, 
            string XmlPathCommercial, string XmlPathAccounting,
            string XmlPathDocuments, string XmlPathCommission, 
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
                oCmd.Parameters.Add("@XmlPathCommercial", SqlDbType.VarChar).Value = XmlPathCommercial;
                oCmd.Parameters.Add("@XmlPathAccounting", SqlDbType.VarChar).Value = XmlPathAccounting;
                oCmd.Parameters.Add("@XmlPathDocuments", SqlDbType.VarChar).Value = XmlPathDocuments;
                oCmd.Parameters.Add("@XmlPathCommission", SqlDbType.VarChar).Value = XmlPathCommission;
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
            string XmlPathCommercial, string XmlPathAccounting,
            string XmlPathDocuments, string XmlPathCommission,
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
                oCmd.Parameters.Add("@XmlPathCommercial", SqlDbType.VarChar).Value = XmlPathCommercial;
                oCmd.Parameters.Add("@XmlPathAccounting", SqlDbType.VarChar).Value = XmlPathAccounting;
                oCmd.Parameters.Add("@XmlPathDocuments", SqlDbType.VarChar).Value = XmlPathDocuments;
                oCmd.Parameters.Add("@XmlPathCommission", SqlDbType.VarChar).Value = XmlPathCommission;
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

    public class daFacCommercials : Bdl256.bdINPC
    {
        public daFacCommercials()
        {
            spGetData = "[sal].[uspGetCrudFacCommercials]";
            spUpdData = "[sal].[uspUpdCrudFacCommercials]";
        }
    }
    public class daFacAccounting : Bdl256.bdINPC
    {
        public daFacAccounting()
        {
            spGetData = "[sal].[uspGetCrudFacAccounting]";
            spUpdData = "[sal].[uspUpdCrudFacAccounting]";
        }
    }
    public class daFacDocuments : Bdl256.bdINPC
    {
        public daFacDocuments()
        {
            spGetData = "[sal].[uspGetCrudFacDocuments]";
            spUpdData = "[sal].[uspUpdCrudFacDocuments]";
        }
    }
    public class daFacCommissions : Bdl256.bdINPC
    {
        public daFacCommissions()
        {
            spGetData = "[sal].[uspGetCrudFacCommissions]";
            spUpdData = "[sal].[uspUpdCrudFacCommissions]";
        }
    }
    public class daFacTypeCust
    {
        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetFacTypeCust]", oCon);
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
    }
}

