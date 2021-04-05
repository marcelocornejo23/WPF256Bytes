using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daPackages : Bdl256.bdINPC
    {
        #region GetCarrierZone
        public DataTable GetCarrierZone(int AgentID, int CityID,
            int CarrierID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetPackCarrierZone]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@AgentID", SqlDbType.Int).Value = AgentID;
                oCmd.Parameters.Add("@CityID", SqlDbType.Int).Value = CityID;
                oCmd.Parameters.Add("@CarrierID", SqlDbType.Int).Value = CarrierID;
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

        #region GetServiceCode
        public DataTable GetServiceCode(int CarrierID, int ShipTypeID,
            int ColdType, bool Urgent, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetPackServiceCode]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CarrierID", SqlDbType.Int).Value = CarrierID;
                oCmd.Parameters.Add("@ShipTypeID", SqlDbType.Int).Value = ShipTypeID;
                oCmd.Parameters.Add("@ColdType", SqlDbType.Int).Value = ColdType;
                oCmd.Parameters.Add("@Urgent", SqlDbType.Bit).Value = Urgent;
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

        #region UpdPackages
        public int UpdPackages(string XmlPath, string XmlEntity, 
            string XmlPathDetail, string UserLog)
        {
            int PackID = 0;
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspUpdPackages]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathDetail", SqlDbType.VarChar).Value = XmlPathDetail;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parRetVal = new SqlParameter("@PackID", SqlDbType.Int);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    PackID = (int)parRetVal.Value;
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
            return PackID;
        }
        #endregion
    }

    public class daCrudPackages : Bdl256.bdINPC
    {
        public daCrudPackages()
        {
            spGetData = "[log].[uspGetCrudPackages]";
            spAddData = "[log].[uspAddCrudPackages]";
            spUpdData = "[log].[uspUpdCrudPackages]";
            spDelData = "[log].[uspDelCrudPackages]";
            spActData = "[log].[uspActCrudPackages]";
        }
    }
}