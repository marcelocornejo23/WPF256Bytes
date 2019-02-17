using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacEClip.DAL
{
    public class daInvDes 
    {
        #region GetData
        public DataTable GetData(string XmlPath, string XmlCollection, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspGetInvoices]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.VarChar).Value = XmlCollection;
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
        public int AddData(string XmlPath, string XmlEntity,
            string XmlPathInvoices, string XmlPathCustomers, string XmlPathCities,
            string XmlPathDetails, string XmlPathProdFav, string XmlPathProducts, 
            string XmlPathChecks, string UserLog)
        {
            int RetVal = 0;
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspAddInvoices]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathInvoices", SqlDbType.VarChar).Value = XmlPathInvoices;
                oCmd.Parameters.Add("@XmlPathCustomers", SqlDbType.VarChar).Value = XmlPathCustomers;
                oCmd.Parameters.Add("@XmlPathCities", SqlDbType.VarChar).Value = XmlPathCities;
                oCmd.Parameters.Add("@XmlPathDetails", SqlDbType.VarChar).Value = XmlPathDetails;
                oCmd.Parameters.Add("@XmlPathProdFav", SqlDbType.VarChar).Value = XmlPathProdFav;
                oCmd.Parameters.Add("@XmlPathProducts", SqlDbType.VarChar).Value = XmlPathProducts;
                oCmd.Parameters.Add("@XmlPathChecks", SqlDbType.VarChar).Value = XmlPathChecks;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    Flag = (int)parReturn.Value;
                    RetVal = Flag;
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
    }
}
