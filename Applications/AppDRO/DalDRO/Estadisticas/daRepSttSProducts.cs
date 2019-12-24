using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO.Estadisticas
{
    public class daSProducts
    {
        #region RepSProducts
        public DataTable RepData(int Report, int STypes, 
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int GroupProdID,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        switch(STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSInvProdsVSum]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSInvProdsRSum]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSInvProdsUSum]";
                                break;
                        }
                        break;
                    case 1:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSInvProdsVMen]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSInvProdsRMen]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSInvProdsUMen]";
                                break;
                        }
                        break;
                    case 2:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSInvProdsVWek]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSInvProdsRWek]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSInvProdsUWek]";
                                break;
                        }
                        break;
                    case 3:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSInvProdsVWed]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSInvProdsRWed]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSInvProdsUWed]";
                                break;
                        }
                        break;
                    case 4:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSInvProdsVDay]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSInvProdsRDay]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSInvProdsUDay]";
                                break;
                        }
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@SPersonID", SqlDbType.Int).Value = SPersonID;
                oCmd.Parameters.Add("@GroupCustID", SqlDbType.Int).Value = GroupCustID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.Int).Value = CustTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = ProvinceID;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.Int).Value = PTypeID;
                oCmd.Parameters.Add("@GroupProdID", SqlDbType.Int).Value = GroupProdID;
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
}
