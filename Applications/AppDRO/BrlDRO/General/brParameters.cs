using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace BrlDRO
{
    public class brParameters : Brl256.brParameters
    {
        public brParameters()
        {
            _oDal = new DalDRO.daParameters();
        }

        #region GetParameters
        public override Edl256.enParameters GetParameters(string Condition)
        {
            string DocTyp = Condition.Substring(0, 2);
            EdlDRO.enParameters oEntity = new EdlDRO.enParameters();
            try
            {
                DataTable dt = _oDal.GetParameters(DocTyp);
                if (dt.Rows.Count > 0)
                {
                    DataRow dp = dt.Rows[0];
                    oEntity.PrintFormName = dp["PrintFormName"].ToString().Trim();
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dp["PDFPrinter"]);
                    oEntity.MaxCopies = Bdl256.fnHelper.ConvertToInt32(dp["MaxCopies"]);
                    oEntity.DefCopies = Bdl256.fnHelper.ConvertToInt32(dp["DefCopies"]);
                    oEntity.DifCopies = Bdl256.fnHelper.ConvertToInt32(dp["DifCopies"]);
                    oEntity.PosCopies = Bdl256.fnHelper.ConvertToInt32(dp["PosCopies"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dp["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dp["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dp["PrintPreview"]);
                    oEntity.SendEMail = Bdl256.fnHelper.ConvertToBool(dp["SendEMail"]);
                    oEntity.RevLet = dp["RevLet"].ToString().Trim();
                    oEntity.RevPto = Bdl256.fnHelper.ConvertToInt32(dp["RevPto"]);
                    oEntity.FavLet = dp["FavLet"].ToString().Trim();
                    oEntity.FavPto = Bdl256.fnHelper.ConvertToInt32(dp["FavPto"]);
                    oEntity.DaysBud = Bdl256.fnHelper.ConvertToInt32(dp["DaysBud"]);
                    oEntity.PerAvgCtrlProd = Bdl256.fnHelper.ConvertToInt32(dp["PerAvgCtrlProd"]);
                    oEntity.CtrlGlnPedidos = Bdl256.fnHelper.ConvertToBool(dp["CtrlGlnPedidos"]);
                    oEntity.CtrlGlnEnvios = Bdl256.fnHelper.ConvertToBool(dp["CtrlGlnEnvios"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }

    public class brRegsParameters
    {
        #region GetData
        public void GetData(EdlDRO.cmParameters oEntity, string UserLog)
        {
            try
            {
                DalDRO.daRegsParameters oDal = new DalDRO.daRegsParameters();
                DataTable dt = oDal.GetData(UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccCheID = dr["AccCheID"].ToString().Trim();
                    oEntity.AccChrID = dr["AccChrID"].ToString().Trim();
                    oEntity.AccCrgID = dr["AccCrgID"].ToString().Trim();
                    oEntity.AccVarID = dr["AccVarID"].ToString().Trim();
                    oEntity.AccIdcID = dr["AccIdcID"].ToString().Trim();
                    oEntity.AccIbaID = dr["AccIbaID"].ToString().Trim();
                    oEntity.AccSirID = dr["AccSirID"].ToString().Trim();
                    oEntity.AccCdtID = dr["AccCdtID"].ToString().Trim();
                    oEntity.AccCdpID = dr["AccCdpID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.AccCheName = dr["AccCheName"].ToString().Trim();
                    oEntity.AccChrName = dr["AccChrName"].ToString().Trim();
                    oEntity.AccCrgName = dr["AccCrgName"].ToString().Trim();
                    oEntity.AccVarName = dr["AccVarName"].ToString().Trim();
                    oEntity.AccIdcName = dr["AccIdcName"].ToString().Trim();
                    oEntity.AccIbaName = dr["AccIbaName"].ToString().Trim();
                    oEntity.AccSirName = dr["AccSirName"].ToString().Trim();
                    oEntity.AccCdtName = dr["AccCdtName"].ToString().Trim();
                    oEntity.AccCdpName = dr["AccCdpName"].ToString().Trim();
                    oEntity.BExpCdpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpCdpID"]);
                    oEntity.BExpCdtID = Bdl256.fnHelper.ConvertToInt32(dr["BExpCdtID"]);
                    oEntity.BExpIdcID = Bdl256.fnHelper.ConvertToInt32(dr["BExpIdcID"]);
                    oEntity.IvaTasa = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTasa"]);
                    oEntity.IdcTasa = Bdl256.fnHelper.ConvertToDecimal(dr["IdcTasa"]);
                    oEntity.SirTasa = Bdl256.fnHelper.ConvertToDecimal(dr["SirTasa"]);
                    oEntity.DaysTol = Bdl256.fnHelper.ConvertToInt32(dr["DaysTol"]);
                    oEntity.PercExp = Bdl256.fnHelper.ConvertToDecimal(dr["PercExp"]);
                    oEntity.ValDateMin = Bdl256.fnHelper.ConvertToDateTime(dr["ValDateMin"]);
                    oEntity.ValDateMax = Bdl256.fnHelper.ConvertToDateTime(dr["ValDateMax"]);
                    oEntity.StopFacturas = Bdl256.fnHelper.ConvertToBool(dr["StopFacturas"]);
                    oEntity.DaysBud = Bdl256.fnHelper.ConvertToInt32(dr["DaysBud"]);
                    oEntity.PerAvgCtrlProd = Bdl256.fnHelper.ConvertToInt32(dr["PerAvgCtrlProd"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUpdPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.DiscDrog = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDrog"]);
                    oEntity.DaysUpdCostTroq = Bdl256.fnHelper.ConvertToInt32(dr["DaysUpdCostTroq"]);
                    oEntity.DaysUpdCostHosp = Bdl256.fnHelper.ConvertToInt32(dr["DaysUpdCostHosp"]);
                    oEntity.PerVarPrice = Bdl256.fnHelper.ConvertToInt32(dr["PerVarPrice"]);
                    oEntity.DayVarPrice = Bdl256.fnHelper.ConvertToInt32(dr["DayVarPrice"]);
                    oEntity.CtrlGlnPedidos = Bdl256.fnHelper.ConvertToBool(dr["CtrlGlnPedidos"]);
                    oEntity.CtrlGlnEnvios = Bdl256.fnHelper.ConvertToBool(dr["CtrlGlnEnvios"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public void UpdData(EdlDRO.cmParameters oEntity, string UserLog)
        {
            try
            {
                DalDRO.daRegsParameters oDal = new DalDRO.daRegsParameters();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                oDal.UpdData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdProd
        public void UpdProd(EdlDRO.cmParameters oEntity, string UserLog)
        {
            try
            {
                DalDRO.daRegsParameters oDal = new DalDRO.daRegsParameters();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                oDal.UpdProd(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}