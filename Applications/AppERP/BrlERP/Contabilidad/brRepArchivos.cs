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
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepPercepcionesActivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.AfipCode = dr["AfipCode"].ToString().Trim();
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
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepPercepcionesPasivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.AfipCode = dr["AfipCode"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
                    oEntity.AsocDocLet = dr["AsocDocLet"].ToString().Trim();
                    oEntity.AsocCbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["AsocCbteTipo"]);
                    oEntity.AsocDoc = dr["AsocDoc"].ToString().Trim();
                    oEntity.AsocDocPto = Bdl256.fnHelper.ConvertToInt32(dr["AsocDocPto"]);
                    oEntity.AsocDocNum = Bdl256.fnHelper.ConvertToInt32(dr["AsocDocNum"]);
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
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepRetencionesActivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.AfipCode = dr["AfipCode"].ToString().Trim();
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
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepRetencionesPasivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.daRepAccountingFiles oDal = new DalERP.daRepAccountingFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.AfipCode = dr["AfipCode"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
                    oEntity.AsocDocPto = Bdl256.fnHelper.ConvertToInt32(dr["AsocDocPto"]);
                    oEntity.AsocDocNum = Bdl256.fnHelper.ConvertToInt32(dr["AsocDocNum"]);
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
