using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daRegProductsData
    {
        #region GetProductsDat
        public DataTable GetProductsDat(int LaboratoryID, int DrugID, int PTypeID, int DosageID, 
            int HTypeID, int AMethID, int CTypeID, int STypeID, int TClassID, int CTempID, 
            bool Facturados, bool Revisar, bool Revisado, bool Serialized, bool Labelled, 
            bool Active, bool SNTInf, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pro].[uspGetProductsDat]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("PTypeID", SqlDbType.Int).Value = PTypeID;
                oCmd.Parameters.Add("DosageID", SqlDbType.Int).Value = DosageID;
                oCmd.Parameters.Add("HTypeID", SqlDbType.Int).Value = HTypeID;
                oCmd.Parameters.Add("AMethID", SqlDbType.Int).Value = AMethID;
                oCmd.Parameters.Add("CTypeID", SqlDbType.Int).Value = CTypeID;
                oCmd.Parameters.Add("STypeID", SqlDbType.Int).Value = STypeID;
                oCmd.Parameters.Add("TClassID", SqlDbType.Int).Value = TClassID;
                oCmd.Parameters.Add("CTempID", SqlDbType.Int).Value = CTempID;
                oCmd.Parameters.Add("Facturados", SqlDbType.Bit).Value = Facturados;
                oCmd.Parameters.Add("Revisado", SqlDbType.Bit).Value = Revisado;
                oCmd.Parameters.Add("Revisar", SqlDbType.Bit).Value = Revisar;
                oCmd.Parameters.Add("Serialized", SqlDbType.Bit).Value = Serialized;
                oCmd.Parameters.Add("Labelled", SqlDbType.Bit).Value = Labelled;
                oCmd.Parameters.Add("Active", SqlDbType.Bit).Value = Active;
                oCmd.Parameters.Add("SNTInf", SqlDbType.Bit).Value = SNTInf;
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

        #region UpdProductsDat
        public string UpdProductsDat(string XmlPath, string XmlCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pro].[uspUpdProductsDat]", oCon);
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
            return Flag.ToString();
        }
        #endregion
    }
}
