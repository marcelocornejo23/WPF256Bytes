using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP.Contabilidad
{
    public class brAppFiles
    {
        #region RepDataPerRet
        public async Task<List<EdlERP.Contabilidad.cmPerRetenciones>> RepDataPerRet(int Report, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                string FileName = "";
                switch (Report)
                {
                    case 0: oCollection = await RepPercepcionesActivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog, token); break;
                    case 1: oCollection = await RepPercepcionesPasivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog, token); break;
                    case 2: oCollection = await RepRetencionesActivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog, token); break;
                    case 3: oCollection = await RepRetencionesPasivo(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog, token); break;
                    case 4: oCollection = await RepRetencionesGcias(Report, FileName, ProvinceID, DateIni, DateEnd, UserLog, token); break;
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
        public async Task<List<EdlERP.Contabilidad.cmPerRetenciones>> RepPercepcionesActivo(int Report, string FileTypeName, int ProvinceID,
        DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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
                    oEntity.TipoRegimen = Bdl256.fnHelper.ConvertToInt32(dr["CodRegPer"]);
                    oEntity.TipoOperacion = Bdl256.fnHelper.ConvertToInt32(dr["CodOpePer"]);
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
        public async Task<List<EdlERP.Contabilidad.cmPerRetenciones>> RepPercepcionesPasivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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
                    oEntity.TipoRegimen = Bdl256.fnHelper.ConvertToInt32(dr["CodRegPer"]);
                    oEntity.TipoOperacion = Bdl256.fnHelper.ConvertToInt32(dr["CodOpePer"]);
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
        public async Task<List<EdlERP.Contabilidad.cmPerRetenciones>> RepRetencionesActivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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
                    oEntity.TipoRegimen = Bdl256.fnHelper.ConvertToInt32(dr["CodRegRet"]);
                    oEntity.TipoOperacion = Bdl256.fnHelper.ConvertToInt32(dr["CodOpeRet"]);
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
        public async Task<List<EdlERP.Contabilidad.cmPerRetenciones>> RepRetencionesPasivo(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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
                    oEntity.TipoRegimen = Bdl256.fnHelper.ConvertToInt32(dr["CodRegRet"]);
                    oEntity.TipoOperacion = Bdl256.fnHelper.ConvertToInt32(dr["CodOpeRet"]);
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
        public async Task<List<EdlERP.Contabilidad.cmPerRetenciones>> RepRetencionesGcias(int Report, string FileTypeName, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmPerRetenciones> oCollection = new List<EdlERP.Contabilidad.cmPerRetenciones>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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

        #region RepIvaDigital
        public async Task<List<EdlERP.Contabilidad.cmIvaDigital>> RepIvaDigital(int Report, string FileTypeName, 
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmIvaDigital> oCollection = new List<EdlERP.Contabilidad.cmIvaDigital>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, 0,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmIvaDigital oEntity = new EdlERP.Contabilidad.cmIvaDigital();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.Aplicativo = Report == 5 ? "LibroVentas" : "LibroCompras";
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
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
                    oEntity.IvaTasas = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasas"]);
                    oEntity.CodigoMoneda = "PES";
                    oEntity.TipoCambio = 1;
                    oEntity.CodigoOperacion = " ";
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

        #region RepIvaDigitalAlicuotas
        public async Task<List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas>> RepIvaDigitalAlicuotas(int Report, string FileTypeName, 
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas> oCollection = new List<EdlERP.Contabilidad.cmIvaDigitalAlicuotas>();
            try
            {
                DalERP.Contabilidad.daAppFiles oDal = new DalERP.Contabilidad.daAppFiles();
                DataTable dt = await oDal.RepData(Report, 0,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Contabilidad.cmIvaDigitalAlicuotas oEntity = new EdlERP.Contabilidad.cmIvaDigitalAlicuotas();
                    oEntity.FileTypeName = FileTypeName;
                    oEntity.Aplicativo = Report == 7 ? "AlicuotasVentas" : "AlicuotasCompras";
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaCodigo = Bdl256.fnHelper.ConvertToInt32(dr["IvaCodigo"]);
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.AmountIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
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
