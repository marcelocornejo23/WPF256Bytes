using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Contabilidad
{
    public class brAppFiles
    {
        #region RepData
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepData(int Report, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                string FileName = "";
                switch (Report)
                {
                    case 0: oCollection = RepPercepcionesActivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog); break;
                    case 1: oCollection = RepPercepcionesPasivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog); break;
                    case 2: oCollection = RepRetencionesActivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog); break;
                    case 3: oCollection = RepRetencionesPasivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog); break;
                    case 4: oCollection = RepRetencionesGcias(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog); break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepPercepcionesActivo
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepPercepcionesActivo(int Report, string FileTypeName, int ProvinceID,
        DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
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

        #region RepPercepcionesPasivo
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepPercepcionesPasivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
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
                    oEntity.AsoLet = dr["AsoLet"].ToString().Trim();
                    oEntity.AsoCbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["AsoCbteTipo"]);
                    oEntity.AsoDoc = dr["AsoDoc"].ToString().Trim();
                    oEntity.AsoPto = Bdl256.fnHelper.ConvertToInt32(dr["AsoPto"]);
                    oEntity.AsoNum = Bdl256.fnHelper.ConvertToInt32(dr["AsoNum"]);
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
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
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
                    oEntity.CerPto = Bdl256.fnHelper.ConvertToInt32(dr["CerPto"]);
                    oEntity.CerNum = dr["CerNum"].ToString().Trim();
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
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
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
                    oEntity.CerPto = Bdl256.fnHelper.ConvertToInt32(dr["CerPto"]);
                    oEntity.CerNum = Bdl256.fnHelper.ConvertToInt32(dr["CerNum"]).ToString();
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

        #region RepRetencionesGcias
        public List<EdlERP.Contabilidad.cmPerRetenciones> RepRetencionesGcias(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmPerRetenciones oEntity = new EdlERP.Contabilidad.cmPerRetenciones();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
                    oEntity.AfipCode = dr["AfipCode"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.Frecuecia = dr["Frecuencia"].ToString().Trim();
                    oEntity.Aplicativo = dr["Aplicativo"].ToString().Trim();
                    oEntity.CerPto = Bdl256.fnHelper.ConvertToInt32(dr["CerPto"]);
                    oEntity.CerNum = Bdl256.fnHelper.ConvertToInt32(dr["CerNum"]).ToString();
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
