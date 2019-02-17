using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Trazabilidad
{
    public class brRepTransacInf
    {
        #region RepTransacInfDet
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacInfDet(string Doc, DateTime DateIni, DateTime DateEnd,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacInfDet(Doc, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                GetCollection(dt, oCollection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepTransacInfStt
        public List<EdlERP.Estadisticas.rpMonthly> RepTransacInfStt(string Doc, DateTime DateIni, DateTime DateEnd,
                string UserLog)
        {
            List<EdlERP.Estadisticas.rpMonthly> oCollection = new List<EdlERP.Estadisticas.rpMonthly>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacInfStt(Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Estadisticas.rpMonthly oEntity = new EdlERP.Estadisticas.rpMonthly();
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

        #region RepTransacInfDoc
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacInfDoc(string Doc, int DocPto, int DocNum,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacInfDoc(Doc, DocPto, DocNum, UserLog);
                GetCollection(dt, oCollection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepTransacInfTra
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacInfTra(int TransNum,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacInfTra(TransNum, UserLog);
                GetCollection(dt, oCollection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepTransacInfSer
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacInfSer(int SerialID,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacInfSer(SerialID, UserLog);
                GetCollection(dt, oCollection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepTransacInfFul
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacInfFul(int SerialID,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacInfFul(SerialID, UserLog);
                GetCollection(dt, oCollection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepTransacErrDet
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacErrDet(string ErrState, string Doc, int ErrorID, DateTime DateIni, DateTime DateEnd,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacErrDet(ErrState, Doc, ErrorID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Trazabilidad.rpTransacInfDet oEntity = new EdlDRO.Trazabilidad.rpTransacInfDet();
                    oEntity.ErrState = dr["ErrState"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.TransNum = Bdl256.fnHelper.ConvertToInt32(dr["TransNum"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.Convenio = dr["Convenio"].ToString().Trim();
                    oEntity.f_evento = dr["f_evento"].ToString().Trim();
                    oEntity.h_evento = dr["h_evento"].ToString().Trim();
                    oEntity.id_evento = dr["id_evento"].ToString().Trim();
                    oEntity.evento = dr["evento"].ToString().Trim();
                    oEntity.ErrMsg = dr["ErrMsg"].ToString().Trim();
                    oEntity.State = dr["State"].ToString().Trim();
                    oEntity.OperadorID = Bdl256.fnHelper.ConvertToInt32(dr["OperadorID"]);
                    oEntity.Operador = dr["Operador"].ToString().Trim();
                    oEntity.GLN = dr["GLN"].ToString().Trim();
                    oEntity.CUIT = dr["CUIT"].ToString().Trim();
                    oEntity.EntidadID = Bdl256.fnHelper.ConvertToInt32(dr["EntidadID"]);
                    oEntity.Entidad = dr["Entidad"].ToString().Trim();
                    oEntity.n_remito = dr["n_remito"].ToString().Trim();
                    oEntity.n_factura = dr["n_factura"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.GTIN = dr["GTIN"].ToString().Trim();
                    oEntity.numero_serial = dr["numero_serial"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.lote = dr["lote"].ToString().Trim();
                    oEntity.vencimiento = dr["vencimiento"].ToString().Trim();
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

        #region RepTransacErrSum
        public List<EdlDRO.Trazabilidad.rpTransacErrSum> RepTransacErrSum(string ErrState, string Doc, int ErrorID, DateTime DateIni, DateTime DateEnd,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacErrSum> oCollection = new List<EdlDRO.Trazabilidad.rpTransacErrSum>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacErrSum(ErrState, Doc, ErrorID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Trazabilidad.rpTransacErrSum oEntity = new EdlDRO.Trazabilidad.rpTransacErrSum();
                    oEntity.ErrState = dr["ErrState"].ToString().Trim();
                    oEntity.ErrorID = Bdl256.fnHelper.ConvertToInt32(dr["ErrorID"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.Series = Bdl256.fnHelper.ConvertToInt32(dr["Series"]);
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

        #region RepTransacAnnDet
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacAnnDet(string Doc, DateTime DateIni, DateTime DateEnd,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacAnnDet(Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                GetCollection(dt, oCollection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region GetCollection
        private void GetCollection(DataTable dt, List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection)
        {
            foreach (DataRow dr in dt.Rows)
            {
                EdlDRO.Trazabilidad.rpTransacInfDet oEntity = new EdlDRO.Trazabilidad.rpTransacInfDet();
                oEntity.Doc = dr["Doc"].ToString().Trim();
                oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                oEntity.TransNum = Bdl256.fnHelper.ConvertToInt32(dr["TransNum"]);
                oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                oEntity.Convenio = dr["Convenio"].ToString().Trim();
                oEntity.f_evento = dr["f_evento"].ToString().Trim();
                oEntity.h_evento = dr["h_evento"].ToString().Trim();
                oEntity.id_evento = dr["id_evento"].ToString().Trim();
                oEntity.evento = dr["evento"].ToString().Trim();
                oEntity.ErrMsg = dr["ErrMsg"].ToString().Trim();
                oEntity.State = dr["State"].ToString().Trim();
                oEntity.OperadorID = Bdl256.fnHelper.ConvertToInt32(dr["OperadorID"]);
                oEntity.Operador = dr["Operador"].ToString().Trim();
                oEntity.GLN = dr["GLN"].ToString().Trim();
                oEntity.CUIT = dr["CUIT"].ToString().Trim();
                oEntity.EntidadID = Bdl256.fnHelper.ConvertToInt32(dr["EntidadID"]);
                oEntity.Entidad = dr["Entidad"].ToString().Trim();
                oEntity.n_remito = dr["n_remito"].ToString().Trim();
                oEntity.n_factura = dr["n_factura"].ToString().Trim();
                oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                oEntity.GTIN = dr["GTIN"].ToString().Trim();
                oEntity.numero_serial = dr["numero_serial"].ToString().Trim();
                oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                oEntity.ProductName = dr["ProductName"].ToString().Trim();
                oEntity.Detail = dr["Detail"].ToString().Trim();
                oEntity.lote = dr["lote"].ToString().Trim();
                oEntity.vencimiento = dr["vencimiento"].ToString().Trim();
                oCollection.Add(oEntity);
            }
        }
        #endregion

        #region RepTransacPenDet
        public List<EdlDRO.Trazabilidad.rpTransacInfDet> RepTransacPenDet(string Doc, DateTime DateIni, DateTime DateEnd,
                string UserLog)
        {
            List<EdlDRO.Trazabilidad.rpTransacInfDet> oCollection = new List<EdlDRO.Trazabilidad.rpTransacInfDet>();
            try
            {
                DalDRO.Trazabilidad.daRepTransacInf oDal = new DalDRO.Trazabilidad.daRepTransacInf();
                DataTable dt = oDal.RepTransacPenDet(Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Trazabilidad.rpTransacInfDet oEntity = new EdlDRO.Trazabilidad.rpTransacInfDet();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.Convenio = dr["Convenio"].ToString().Trim();
                    oEntity.OperadorID = Bdl256.fnHelper.ConvertToInt32(dr["OperadorID"]);
                    oEntity.Operador = dr["Operador"].ToString().Trim();
                    oEntity.GLN = dr["GLN"].ToString().Trim();
                    oEntity.CUIT = dr["CUIT"].ToString().Trim();
                    oEntity.EntidadID = Bdl256.fnHelper.ConvertToInt32(dr["EntidadID"]);
                    oEntity.Entidad = dr["Entidad"].ToString().Trim();
                    oEntity.GTIN = dr["GTIN"].ToString().Trim();
                    oEntity.numero_serial = dr["numero_serial"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.lote = dr["lote"].ToString().Trim();
                    oEntity.vencimiento = dr["vencimiento"].ToString().Trim();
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
