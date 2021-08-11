using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Ventas
{
    public class daRegPricesList
    {
        #region GetData
        public DataTable GetData(int GPListID, int PListID1, int PListID2, int PListID3, int PListID4, int PListID5,
            int LaboratoryID, int DrugID, int PTypeID, int HTypeID, int GroupID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetPricesListProd]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("GPListID", SqlDbType.Int).Value = GPListID;
                oCmd.Parameters.Add("PListID1", SqlDbType.Int).Value = PListID1;
                oCmd.Parameters.Add("PListID2", SqlDbType.Int).Value = PListID2;
                oCmd.Parameters.Add("PListID3", SqlDbType.Int).Value = PListID3;
                oCmd.Parameters.Add("PListID4", SqlDbType.Int).Value = PListID4;
                oCmd.Parameters.Add("PListID5", SqlDbType.Int).Value = PListID5;
                oCmd.Parameters.Add("LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("PTypeID", SqlDbType.Int).Value = PTypeID;
                oCmd.Parameters.Add("HTypeID", SqlDbType.Int).Value = HTypeID;
                oCmd.Parameters.Add("GroupID", SqlDbType.Int).Value = GroupID;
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
        public DataTable UpdData(string XmlPath, string XmlCollection,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspUpdPricesListProd]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.NVarChar).Value = XmlCollection;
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
