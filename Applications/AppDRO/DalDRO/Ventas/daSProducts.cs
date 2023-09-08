using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO.Ventas
{
    public class daProducts
    {
        #region GetProductsInf
        public DataTable GetProductsInf(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, int LaboratoryID, int DrugID, 
            string SearchText, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsInf]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("FacItemID", SqlDbType.Int).Value = FacItemID;
                oCmd.Parameters.Add("DesTyp", SqlDbType.Char, 2).Value = DesTyp;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("PBase", SqlDbType.Bit).Value = PBase;
                oCmd.Parameters.Add("PerUtiSug", SqlDbType.SmallMoney).Value = PerUtiSug;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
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

        #region GetProductsDrg
        public DataTable GetProductsDrg(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, int DrugID,
            string Power, int MUnitID, int DosageID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsDrg]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("FacItemID", SqlDbType.Int).Value = FacItemID;
                oCmd.Parameters.Add("DesTyp", SqlDbType.Char, 2).Value = DesTyp;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("PBase", SqlDbType.Bit).Value = PBase;
                oCmd.Parameters.Add("PerUtiSug", SqlDbType.SmallMoney).Value = PerUtiSug;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("Power", SqlDbType.VarChar, 20).Value = Power;
                oCmd.Parameters.Add("MUnitID", SqlDbType.Int).Value = MUnitID;
                oCmd.Parameters.Add("DosageID", SqlDbType.Int).Value = DosageID;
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

        #region GetProductsPdr
        public DataTable GetProductsPdr(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, int LaboratoryID, int PDrugID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsPdr]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("FacItemID", SqlDbType.Int).Value = FacItemID;
                oCmd.Parameters.Add("DesTyp", SqlDbType.Char, 2).Value = DesTyp;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("PBase", SqlDbType.Bit).Value = PBase;
                oCmd.Parameters.Add("PerUtiSug", SqlDbType.SmallMoney).Value = PerUtiSug;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("PDrugID", SqlDbType.Int).Value = PDrugID;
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

        #region GetProductsAlt
        public DataTable GetProductsAlt(string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int ProductID, int StockID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsAlt]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("FacItemID", SqlDbType.Int).Value = FacItemID;
                oCmd.Parameters.Add("DesTyp", SqlDbType.Char, 2).Value = DesTyp;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("PBase", SqlDbType.Bit).Value = PBase;
                oCmd.Parameters.Add("PerUtiSug", SqlDbType.SmallMoney).Value = PerUtiSug;
                oCmd.Parameters.Add("ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("StockID", SqlDbType.Int).Value = StockID;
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

        #region GetProductsStt
        public DataTable GetProductsStt(int ProductID, int CustSttID,
            int Registros, int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsStt]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("CustSttID", SqlDbType.Int).Value = CustSttID;
                oCmd.Parameters.Add("Registros", SqlDbType.Int).Value = Registros;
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

        #region GetProductsPro
        public DataTable GetProductsPro(string XmlPath, string XmlCollection,
            string DocTyp, int DocID,
            int EntityID, int FacTypeID, int FacItemID,
            string DesTyp, int DesID, 
            bool PBase, decimal PerUtiSug,
            int StockID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsPro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.NVarChar).Value = XmlCollection;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("FacItemID", SqlDbType.Int).Value = FacItemID;
                oCmd.Parameters.Add("DesTyp", SqlDbType.Char, 2).Value = DesTyp;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("PBase", SqlDbType.Bit).Value = PBase;
                oCmd.Parameters.Add("PerUtiSug", SqlDbType.SmallMoney).Value = PerUtiSug;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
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

        #region GetProductsPre
        public DataTable GetProductsPre(int CustomerID, string SearchText, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProductsPre]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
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
