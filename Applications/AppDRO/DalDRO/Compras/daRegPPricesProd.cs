using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting;

namespace DalDRO.Compras
{
    public class daRegPricesProd
    {
        #region GetProducts
        public DataTable GetProducts(int LaboratoryID, int DrugID, int PTypeID, int CTempID, int HTypeID, int GroupID,
            int LabListRel, int ClipperRel, int UpdUPrice, int InPriceList, int UpdReplCost, int Active, int Enabled,
            bool CostDes, bool PriceDes, bool InfNote, bool StockCri, bool Discontinued, bool TempLack, bool AllowChg, 
            bool AllowDev, bool QuoteReq, bool AlfaBeta, int ClipperCost, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetPricesProdProd]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("PTypeID", SqlDbType.Int).Value = PTypeID;
                oCmd.Parameters.Add("CTempID", SqlDbType.Int).Value = CTempID;
                oCmd.Parameters.Add("HTypeID", SqlDbType.Int).Value = HTypeID;
                oCmd.Parameters.Add("GroupID", SqlDbType.Int).Value = GroupID;
                oCmd.Parameters.Add("LabListRel", SqlDbType.Int).Value = LabListRel;
                oCmd.Parameters.Add("ClipperRel", SqlDbType.Int).Value = ClipperRel;
                oCmd.Parameters.Add("UpdUPrice", SqlDbType.Int).Value = UpdUPrice;
                oCmd.Parameters.Add("InPriceList", SqlDbType.Int).Value = InPriceList;
                oCmd.Parameters.Add("UpdReplCost", SqlDbType.Int).Value = UpdReplCost;
                oCmd.Parameters.Add("Active", SqlDbType.Int).Value = Active;
                oCmd.Parameters.Add("Enabled", SqlDbType.Int).Value = Enabled;
                oCmd.Parameters.Add("CostDes", SqlDbType.Bit).Value = CostDes;
                oCmd.Parameters.Add("PriceDes", SqlDbType.Bit).Value = PriceDes;
                oCmd.Parameters.Add("InfNote", SqlDbType.Bit).Value = InfNote;
                oCmd.Parameters.Add("StockCri", SqlDbType.Bit).Value = StockCri;
                oCmd.Parameters.Add("Discontinued", SqlDbType.Bit).Value = Discontinued;
                oCmd.Parameters.Add("TempLack", SqlDbType.Bit).Value = TempLack;
                oCmd.Parameters.Add("AllowChg", SqlDbType.Bit).Value = AllowChg;
                oCmd.Parameters.Add("AllowDev", SqlDbType.Bit).Value = AllowDev;
                oCmd.Parameters.Add("QuoteReq", SqlDbType.Bit).Value = QuoteReq;
                oCmd.Parameters.Add("AlfaBeta", SqlDbType.Bit).Value = AlfaBeta;
                oCmd.Parameters.Add("ClipperCost", SqlDbType.Int).Value = ClipperCost;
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
                SqlCommand oCmd = new SqlCommand("[pur].[uspUpdPricesProdProd]", oCon);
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