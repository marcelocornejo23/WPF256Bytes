using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRegsParGanancias
    {
        #region GetData
        public int GetData(List<EdlERP.dgParGanancias> oCollection, string UserLog)
        {
            try
            {
                List<EdlERP.dgParGanancias> oEntities = new List<EdlERP.dgParGanancias>();
                DalERP.daParGanancias oDal = new DalERP.daParGanancias();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgParGanancias oEntity = new EdlERP.dgParGanancias();
                    oEntity.RetGciaID = Bdl256.fnHelper.ConvertToInt32(dr["RetGciaID"]);
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
                    oEntity.GciaInscName = dr["GciaInscName"].ToString().Trim();
                    oEntity.MinimoNoImponible = Bdl256.fnHelper.ConvertToDecimal(dr["MinimoNoImponible"]);
                    oEntity.MinimoRetencion = Bdl256.fnHelper.ConvertToDecimal(dr["MinimoRetencion"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.EscalaMinimo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMinimo"]);
                    oEntity.EscalaMaximo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMaximo"]);
                    oEntity.EscalaMontoFijo = Bdl256.fnHelper.ConvertToDecimal(dr["EscalaMontoFijo"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.RetGciaID));
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(List<EdlERP.dgParGanancias> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.daParGanancias oDal = new DalERP.daParGanancias();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgParGanancias/dgParGanancias";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }

    public class brRetGanancias
    {
        #region RepData
        public async Task<List<EdlERP.enRetencionesPas>> RepData(
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.enRetencionesPas> oCollection = new List<EdlERP.enRetencionesPas>();
            try
            {
                DalERP.daRetGanancias oDal = new DalERP.daRetGanancias();
                DataTable dt = await oDal.RepData(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enRetencionesPas oEntity = new EdlERP.enRetencionesPas();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Concepto = dr["GciaTypeName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.CerPto = Bdl256.fnHelper.ConvertToInt32(dr["CerPto"]);
                    oEntity.CerNum = Bdl256.fnHelper.ConvertToInt32(dr["CerNum"]);
                    oEntity.AmountMin = Bdl256.fnHelper.ConvertToDecimal(dr["MinimoNoImponible"]);
                    oEntity.AmountPayM = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPayM"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountRetM = Bdl256.fnHelper.ConvertToDecimal(dr["AmountRetM"]);
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountRet = Bdl256.fnHelper.ConvertToDecimal(dr["AmountRet"]);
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