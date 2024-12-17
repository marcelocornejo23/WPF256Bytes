using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting;

namespace DalDRO.Compras
{
    public class daRegPricesCost
    {
        #region GetProducts
        public DataTable GetProducts(int ProductID, int LaboratoryID, int DrugID, int PTypeID, int HTypeID, int GroupID, 
            int CostDesc, int Active, int Enabled, int UCostCli, int RelErpCli, 
            int UpdUPrice, int UpdLPrice, int UpdBaseCost, int UpdReplCost, 
            int UpdReplCosN, int ClipStock, int InPriceList, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetPricesCostProd]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("PTypeID", SqlDbType.Int).Value = PTypeID;
                oCmd.Parameters.Add("HTypeID", SqlDbType.Int).Value = HTypeID;
                oCmd.Parameters.Add("GroupID", SqlDbType.Int).Value = GroupID;
                oCmd.Parameters.Add("CostDesc", SqlDbType.Int).Value = CostDesc;
                oCmd.Parameters.Add("Active", SqlDbType.Int).Value = Active;
                oCmd.Parameters.Add("Enabled", SqlDbType.Int).Value = Enabled;
                oCmd.Parameters.Add("UCostCli", SqlDbType.Int).Value = UCostCli;
                oCmd.Parameters.Add("RelErpCli", SqlDbType.Int).Value = RelErpCli;
                oCmd.Parameters.Add("UpdUPrice", SqlDbType.Int).Value = UpdUPrice;
                oCmd.Parameters.Add("UpdLPrice", SqlDbType.Int).Value = UpdLPrice;
                oCmd.Parameters.Add("UpdBaseCost", SqlDbType.Int).Value = UpdBaseCost;
                oCmd.Parameters.Add("UpdReplCost", SqlDbType.Int).Value = UpdReplCost;
                oCmd.Parameters.Add("UpdReplCosN", SqlDbType.Int).Value = UpdReplCosN;
                oCmd.Parameters.Add("ClipStock", SqlDbType.Int).Value = ClipStock;
                oCmd.Parameters.Add("InPriceList", SqlDbType.Int).Value = InPriceList;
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

        #region UpdProducts
        public int UpdProducts(string XmlPath, string XmlEntity,
            string XmlPathProducts, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspUpdPricesCostProd]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathProducts", SqlDbType.VarChar).Value = XmlPathProducts;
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