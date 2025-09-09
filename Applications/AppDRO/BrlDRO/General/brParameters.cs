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
            EdlDRO.enParameters oEntity = new EdlDRO.enParameters();
            if (Condition.Length>2)
            {
               GetParamsTax(oEntity, Condition);
            }
            else
            {
                GetParamsSto(oEntity, Condition);    
            }

            return oEntity;
        }

        #region GetParamsTax
        private void GetParamsTax(EdlDRO.enParameters oEntity, string Condition)
        {
            int TaxGroupID = Convert.ToInt32(Condition.Substring(0, 1));
            string DocTyp = Condition.Substring(1, 2);
            bool Iva = true;
            if (System.Configuration.ConfigurationManager.AppSettings["EmpresaIvaID"] != "1" & TaxGroupID == 2)
            {
                Iva = false;
            }
            try
            {
                DalERP.daParameters oDal = new DalERP.daParameters();
                DataTable dt = oDal.GetParameters(DocTyp);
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
                    oEntity.EmailAfterInsert = Bdl256.fnHelper.ConvertToBool(dp["EmailAfterInsert"]);
                    oEntity.EmailAfterUpdate = Bdl256.fnHelper.ConvertToBool(dp["EmailAfterUpdate"]);
                    oEntity.EmailSubject = dp["EmailSubject"].ToString().Trim();
                    oEntity.EmailBody = dp["EmailBody"].ToString().Trim();
                    oEntity.EmailSendAttachments = Bdl256.fnHelper.ConvertToBool(dp["EmailSendAttachments"]);
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dp["IvaTasaID"]);
                    oEntity.IvaTasa = Bdl256.fnHelper.ConvertToDecimal(dp["IvaTasa"]);
                    oEntity.IvaTaxIDPur = Bdl256.fnHelper.ConvertToInt32(dp["IvaTaxIDPur"]);
                    oEntity.IvaTaxIDSal = Bdl256.fnHelper.ConvertToInt32(dp["IvaTaxIDSal"]);
                    oEntity.wsAfipFElect = Bdl256.fnHelper.ConvertToBool(dp["wsAfipFElect"]);
                    oEntity.IdcTasa = Bdl256.fnHelper.ConvertToDecimal(dp["IdcTasa"]);
                    oEntity.BExpCdpID = Bdl256.fnHelper.ConvertToInt32(dp["BExpCdpID"]);
                    oEntity.BExpCdtID = Bdl256.fnHelper.ConvertToInt32(dp["BExpCdtID"]);
                    oEntity.BExpIdcID = Bdl256.fnHelper.ConvertToInt32(dp["BExpIdcID"]);
                    oEntity.AccCheID = dp["AccCheID"].ToString().Trim();
                    oEntity.AccCheName = dp["AccCheName"].ToString().Trim();
                    oEntity.AccChrID = dp["AccChrID"].ToString().Trim();
                    oEntity.AccChrName = dp["AccChrName"].ToString().Trim();
                    oEntity.AccIbaID = dp["AccIbaID"].ToString().Trim();
                    oEntity.AccIbaName = dp["AccIbaName"].ToString().Trim();
                    oEntity.AccSirID = dp["AccSirID"].ToString().Trim();
                    oEntity.AccSirName = dp["AccSirName"].ToString().Trim();
                    oEntity.AccCrgID = dp["AccCrgID"].ToString().Trim();
                    oEntity.AccCrgName = dp["AccCrgName"].ToString().Trim();
                    oEntity.SirTasa = Bdl256.fnHelper.ConvertToDecimal(dp["SirTasa"]);
                    oEntity.DaysTol = Bdl256.fnHelper.ConvertToInt32(dp["DaysTol"]);
                    oEntity.PercExp = Bdl256.fnHelper.ConvertToDecimal(dp["PercExp"]);
                    oEntity.ValDateMin = Bdl256.fnHelper.ConvertToDateTime(dp["ValDateMin"]);
                    oEntity.ValDateMax = Bdl256.fnHelper.ConvertToDateTime(dp["ValDateMax"]);
                    oEntity.ObsAdicionales1 = dp["ObsAdicionales1"].ToString().Trim();
                    oEntity.ObsAdicionales2 = dp["ObsAdicionales2"].ToString().Trim();
                    oEntity.ObsAdicionales3 = dp["ObsAdicionales3"].ToString().Trim();
                    oEntity.ObsAdicionales4 = dp["ObsAdicionales4"].ToString().Trim();
                    oEntity.ObsAdicionales5 = dp["ObsAdicionales5"].ToString().Trim();
                    oEntity.ObsAdicionales6 = dp["ObsAdicionales6"].ToString().Trim();
                    oEntity.StopFacturas = Bdl256.fnHelper.ConvertToBool(dp["StopFacturas"]);

                    oEntity.DaysBud = Bdl256.fnHelper.ConvertToInt32(dp["DaysBud"]);
                    oEntity.PerAvgCtrlProd = Bdl256.fnHelper.ConvertToInt32(dp["PerAvgCtrlProd"]);
                    oEntity.CtrlGlnPedidos = Bdl256.fnHelper.ConvertToBool(dp["CtrlGlnPedidos"]);
                    oEntity.CtrlGlnEnvios = Bdl256.fnHelper.ConvertToBool(dp["CtrlGlnEnvios"]);
                }
                DalERP.daDocNums oDan = new DalERP.daDocNums();
                dt = oDan.GetList(DocTyp);
                foreach (DataRow dr in dt.Rows)
                {

                    EdlERP.enDocNum oEntNum = new EdlERP.enDocNum();
                    oEntNum.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntNum.DocLet = dr["DocLet"].ToString().Trim();
                    oEntNum.Doc = dr["Doc"].ToString().Trim();
                    oEntNum.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntNum.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntNum.Cai = dr["Cai"].ToString().Trim();
                    oEntNum.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEntity.DocNums.Add(oEntNum);
                }

                if (Iva)
                {
                    DalERP.daIvaTasas oDai = new DalERP.daIvaTasas();
                    dt = oDai.GetList(TaxGroupID);
                    foreach (DataRow dr in dt.Rows)
                    {
                        EdlERP.enIvaTasa oEntTas = new EdlERP.enIvaTasa();
                        oEntTas.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                        oEntTas.Name = dr["Name"].ToString().Trim();
                        oEntTas.IvaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTypeID"]);
                        oEntTas.IvaTypeName = dr["IvaTypeName"].ToString().Trim();
                        oEntTas.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                        oEntity.IvaTasas.Add(oEntTas);
                    }
                }

                DalERP.daTaxes oDac = new DalERP.daTaxes();
                dt = oDac.GetList(TaxGroupID, 0);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enTaxes oEntTax = new EdlERP.enTaxes();
                    oEntTax.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntTax.Name = dr["Name"].ToString().Trim();
                    oEntTax.ShortName = dr["ShortName"].ToString().Trim();
                    oEntTax.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                    oEntTax.General = Bdl256.fnHelper.ConvertToBool(dr["General"]);
                    oEntTax.AccountID = dr["AccountID"].ToString().Trim();
                    oEntTax.AccountName = dr["AccountName"].ToString().Trim();
                    if ((TaxGroupID == 1 & oEntTax.TaxID == oEntity.IvaTaxIDSal) || (TaxGroupID == 2 & oEntTax.TaxID == oEntity.IvaTaxIDPur))
                    {
                        for (int i = 0; i < oEntity.IvaTasas.Count; i++)
                        {
                            if (oEntity.IvaTasas[i].Tasa != 0)
                            {
                                EdlERP.enTaxes oEntIva = new EdlERP.enTaxes();
                                oEntIva.TaxID = oEntTax.TaxID;
                                oEntIva.Name = oEntTax.Name;
                                oEntIva.ShortName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(oEntTax.ShortName.ToLower());
                                oEntIva.TaxTypeID = oEntTax.TaxTypeID;
                                oEntIva.General = oEntTax.General;
                                oEntIva.AccountID = oEntTax.AccountID;
                                oEntIva.AccountName = oEntTax.AccountName;
                                oEntIva.IvaTasaID = oEntity.IvaTasas[i].IvaTasaID;
                                oEntIva.Tasa = oEntity.IvaTasas[i].Tasa;
                                oEntity.Taxes.Add(oEntIva);
                            }
                        }
                    }
                    else
                    {
                        if (Iva & oEntTax.TaxTypeID == 1 || oEntTax.TaxTypeID != 1)
                            oEntity.Taxes.Add(oEntTax);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetParamsSto
        private void GetParamsSto(EdlDRO.enParameters oEntity, string Condition)
        {
            string DocTyp = Condition.Substring(0, 2);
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
                    oEntity.EmailAfterInsert = Bdl256.fnHelper.ConvertToBool(dp["EmailAfterInsert"]);
                    oEntity.EmailAfterUpdate = Bdl256.fnHelper.ConvertToBool(dp["EmailAfterUpdate"]);
                    oEntity.EmailSubject = dp["EmailSubject"].ToString().Trim();
                    oEntity.EmailBody = dp["EmailBody"].ToString().Trim();
                    oEntity.EmailSendAttachments = Bdl256.fnHelper.ConvertToBool(dp["EmailSendAttachments"]);
                    oEntity.RevLet = dp["RevLet"].ToString().Trim();
                    oEntity.RevPto = Bdl256.fnHelper.ConvertToInt32(dp["RevPto"]);
                    oEntity.FavLet = dp["FavLet"].ToString().Trim();
                    oEntity.FavPto = Bdl256.fnHelper.ConvertToInt32(dp["FavPto"]);
                    oEntity.DaysBud = Bdl256.fnHelper.ConvertToInt32(dp["DaysBud"]);
                    oEntity.PerAvgCtrlProd = Bdl256.fnHelper.ConvertToInt32(dp["PerAvgCtrlProd"]);
                    oEntity.CtrlGlnPedidos = Bdl256.fnHelper.ConvertToBool(dp["CtrlGlnPedidos"]);
                    oEntity.CtrlGlnEnvios = Bdl256.fnHelper.ConvertToBool(dp["CtrlGlnEnvios"]);
                    oEntity.DaysDel= Bdl256.fnHelper.ConvertToInt32(dp["DaysDel"]);
                    oEntity.ExpMonth = Bdl256.fnHelper.ConvertToInt32(dp["ExpMonth"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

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
                        oEntity.DaysDel = Bdl256.fnHelper.ConvertToInt32(dr["DaysDel"]);
                        oEntity.ExpMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMonth"]);
                    }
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