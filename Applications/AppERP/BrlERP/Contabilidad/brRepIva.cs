using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRepIva
    {
        #region RepIvaDet
        public async Task<List<EdlERP.rpIvaDet>> RepIvaDet(int Report,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpIvaDet> oCollection = new List<EdlERP.rpIvaDet>();
            try
            {
                DalERP.daRepIva oDal = new DalERP.daRepIva();
                DataTable dt = await oDal.RepData(Report,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpIvaDet oEntity = new EdlERP.rpIvaDet();
                    oEntity.Periodo = dr["Periodo"].ToString().Trim();
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.AmountIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIva"]);
                    oEntity.AmountExe = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExe"]);
                    oEntity.AmountOTri = Bdl256.fnHelper.ConvertToDecimal(dr["AmountOTri"]);
                    oEntity.AmountIInt = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIInt"]);
                    oEntity.AmountNGra = Bdl256.fnHelper.ConvertToDecimal(dr["AmountNGra"]);
                    oEntity.AmountPMun = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPMun"]);
                    oEntity.AmountPIBr = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIBr"]);
                    oEntity.AmountPIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIva"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepIvaIns
        public async Task<List<EdlERP.rpIvaDet>> RepIvaIns(int Report,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpIvaDet> oCollection = new List<EdlERP.rpIvaDet>();
            try
            {
                DalERP.daRepIva oDal = new DalERP.daRepIva();
                DataTable dt = await oDal.RepData(Report,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpIvaDet oEntity = new EdlERP.rpIvaDet();
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaTas1Grav = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTas1Grav"]);
                    oEntity.IvaTas1Tax = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTas1Tax"]);
                    oEntity.IvaTas2Grav = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTas2Grav"]);
                    oEntity.IvaTas2Tax = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTas2Tax"]);
                    oEntity.IvaTas3Grav = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTas3Grav"]);
                    oEntity.IvaTas3Tax = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTas3Tax"]);
                    oEntity.AmountExe = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExe"]);
                    oEntity.AmountOTri = Bdl256.fnHelper.ConvertToDecimal(dr["AmountOTri"]);
                    oEntity.AmountIInt = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIInt"]);
                    oEntity.AmountNGra = Bdl256.fnHelper.ConvertToDecimal(dr["AmountNGra"]);
                    oEntity.AmountPMun = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPMun"]);
                    oEntity.AmountPIBr = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIBr"]);
                    oEntity.AmountPIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIva"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepIvaMen
        public async Task<List<EdlERP.General.rpMonthly>> RepIvaMen(int Report,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.General.rpMonthly> oCollection = new List<EdlERP.General.rpMonthly>();
            try
            {
                DalERP.daRepIva oDal = new DalERP.daRepIva();
                DataTable dt = await oDal.RepData(Report,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.General.rpMonthly oEntity = new EdlERP.General.rpMonthly();
                    oEntity.Periodo = dr["Periodo"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.Concepto = dr["Concepto"].ToString().Trim();
                    oEntity.ENE = Bdl256.fnHelper.ConvertToDecimal(dr["ENE"]);
                    oEntity.FEB = Bdl256.fnHelper.ConvertToDecimal(dr["FEB"]);
                    oEntity.MAR = Bdl256.fnHelper.ConvertToDecimal(dr["MAR"]);
                    oEntity.ABR = Bdl256.fnHelper.ConvertToDecimal(dr["ABR"]);
                    oEntity.MAY = Bdl256.fnHelper.ConvertToDecimal(dr["MAY"]);
                    oEntity.JUN = Bdl256.fnHelper.ConvertToDecimal(dr["JUN"]);
                    oEntity.JUL = Bdl256.fnHelper.ConvertToDecimal(dr["JUL"]);
                    oEntity.AGO = Bdl256.fnHelper.ConvertToDecimal(dr["AGO"]);
                    oEntity.SEP = Bdl256.fnHelper.ConvertToDecimal(dr["SEP"]);
                    oEntity.OCT = Bdl256.fnHelper.ConvertToDecimal(dr["OCT"]);
                    oEntity.NOV = Bdl256.fnHelper.ConvertToDecimal(dr["NOV"]);
                    oEntity.DIC = Bdl256.fnHelper.ConvertToDecimal(dr["DIC"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepIvaSia
        public async Task<List<EdlERP.rpIvaSia>> RepIvaSia(int Report,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpIvaSia> oCollection = new List<EdlERP.rpIvaSia>();
            try
            {
                DalERP.daRepIva oDal = new DalERP.daRepIva();
                DataTable dt = await oDal.RepData(Report,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpIvaSia oEntity = new EdlERP.rpIvaSia();
                    oEntity.Periodo = dr["Periodo"].ToString().Trim();
                    oEntity.Tipo = dr["Tipo"].ToString().Trim();
                    oEntity.Concepto = dr["Concepto"].ToString().Trim();
                    oEntity.TasaIva = Bdl256.fnHelper.ConvertToDecimal(dr["TasaIva"]);
                    oEntity.Iva = Bdl256.fnHelper.ConvertToDecimal(dr["Iva"]);
                    oEntity.Gravado = Bdl256.fnHelper.ConvertToDecimal(dr["GravIB"]);
                    oEntity.Iva = Bdl256.fnHelper.ConvertToDecimal(dr["Iva"]);
                    oEntity.Facturado = Bdl256.fnHelper.ConvertToDecimal(dr["Facturado"]);
                    oEntity.Total = Bdl256.fnHelper.ConvertToDecimal(dr["Total"]);
                    oEntity.Saldo = Bdl256.fnHelper.ConvertToDecimal(dr["Saldo"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
