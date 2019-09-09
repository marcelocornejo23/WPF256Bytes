using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRepAccountingFiles
    {
        #region RepPercepcionesActivo
        public List<EdlERP.cmPerRetenciones> RepPercepcionesActivo(int Report, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.cmPerRetenciones> oCollection = new List<EdlERP.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmPerRetenciones oEntity = new EdlERP.cmPerRetenciones()
                    oEntity.Tipo = "PerAct";
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.AfipCode = dr["AfipCoe"].ToString().Trim();
                    oEntity.AmountTax= Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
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

        #region RepPercepcionesPasivo
        public List<EdlERP.cmPerRetenciones> RepPercepcionesPasivo(int Report, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.cmPerRetenciones> oCollection = new List<EdlERP.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmPerRetenciones oEntity = new EdlERP.cmPerRetenciones();
                    oEntity.Tipo = "PerPas";
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.AfipCode = dr["AfipCoe"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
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

        #region RepRetencionesActivo
        public List<EdlERP.cmPerRetenciones> RepRetencionesActivo(int Report, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.cmPerRetenciones> oCollection = new List<EdlERP.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmPerRetenciones oEntity = new EdlERP.cmPerRetenciones();
                    oEntity.Tipo = "RetAct";
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.AfipCode = dr["AfipCoe"].ToString().Trim();
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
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

        #region RepRetencionesPasivo
        public List<EdlERP.cmPerRetenciones> RepRetencionesPasivo(int Report, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.cmPerRetenciones> oCollection = new List<EdlERP.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmPerRetenciones oEntity = new EdlERP.cmPerRetenciones();
                    oEntity.Tipo = "RetPas";
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.AfipCode = dr["AfipCoe"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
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
