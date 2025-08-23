using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRegsParIngBrutos
    {
        #region GetData
        public int GetData(List<EdlERP.dgParIngBrutos> oCollection, string UserLog)
        {
            try
            {
                List<EdlERP.dgParIngBrutos> oEntities = new List<EdlERP.dgParIngBrutos>();
                DalERP.daParIngBrutos oDal = new DalERP.daParIngBrutos();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgParIngBrutos oEntity = new EdlERP.dgParIngBrutos();
                    oEntity.ProvinceID = Bdl256.fnHelper.ConvertToInt32(dr["ProvinceID"]);
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AccVtaID = dr["AccVtaID"].ToString().Trim();
                    oEntity.AccVtaName = dr["AccVtaName"].ToString().Trim();
                    oEntity.AgentPer = Bdl256.fnHelper.ConvertToBool(dr["AgentPer"]);
                    oEntity.AgentRet = Bdl256.fnHelper.ConvertToBool(dr["AgentRet"]);
                    oEntity.ExentPer = Bdl256.fnHelper.ConvertToBool(dr["ExentPer"]);
                    oEntity.ExentRet = Bdl256.fnHelper.ConvertToBool(dr["ExentRet"]);
                    oEntity.TaxPerID = Bdl256.fnHelper.ConvertToInt32(dr["TaxPerID"]);
                    oEntity.TaxPerName = dr["TaxPerName"].ToString().Trim();
                    oEntity.TaxRetID = Bdl256.fnHelper.ConvertToInt32(dr["TaxRetID"]);
                    oEntity.TaxRetName = dr["TaxRetName"].ToString().Trim();
                    oEntity.Tasa1Per = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa1Per"]);
                    oEntity.IMin1Per = Bdl256.fnHelper.ConvertToDecimal(dr["IMin1Per"]);
                    oEntity.Tasa2Per = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa2Per"]);
                    oEntity.IMin2Per = Bdl256.fnHelper.ConvertToDecimal(dr["IMin2Per"]);
                    oEntity.Tasa1Ret = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa1Ret"]);
                    oEntity.IMin1Ret = Bdl256.fnHelper.ConvertToDecimal(dr["IMin1Ret"]);
                    oEntity.Tasa2Ret = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa2Ret"]);
                    oEntity.IMin2Ret = Bdl256.fnHelper.ConvertToDecimal(dr["IMin2Ret"]);
                    oEntity.Adelanto = Bdl256.fnHelper.ConvertToBool(dr["Adelanto"]);
                    oEntity.TasaAdel = Bdl256.fnHelper.ConvertToDecimal(dr["TasaAdel"]);
                    oEntity.CoefAdel = Bdl256.fnHelper.ConvertToDecimal(dr["CoefAdel"]);
                    oEntity.FrePerAct = dr["FrePerAct"].ToString().Trim();
                    oEntity.FrePerPas = dr["FrePerPas"].ToString().Trim();
                    oEntity.FreRetAct = dr["FreRetAct"].ToString().Trim();
                    oEntity.FreRetPas = dr["FreRetPas"].ToString().Trim();
                    oEntity.AppPerAct = dr["AppPerAct"].ToString().Trim();
                    oEntity.AppPerPas = dr["AppPerPas"].ToString().Trim();
                    oEntity.AppRetAct = dr["AppRetAct"].ToString().Trim();
                    oEntity.AppRetPas = dr["AppRetPas"].ToString().Trim();
                    oEntity.CodRegPer = Bdl256.fnHelper.ConvertToInt32(dr["CodRegPer"]);
                    oEntity.CodRegRet = Bdl256.fnHelper.ConvertToInt32(dr["CodRegRet"]);
                    oEntity.CodOpePer = Bdl256.fnHelper.ConvertToInt32(dr["CodOpePer"]);
                    oEntity.CodOpeRet = Bdl256.fnHelper.ConvertToInt32(dr["CodOpeRet"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ProvinceName));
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
        public int UpdData(List<EdlERP.dgParIngBrutos> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.daParIngBrutos oDal = new DalERP.daParIngBrutos();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgParIngBrutos/dgParIngBrutos";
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

    public class brRetIngBrutos
    {
        #region RepData
        public async Task<List<EdlERP.enRetencionesPas>> RepData(int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.enRetencionesPas> oCollection = new List<EdlERP.enRetencionesPas>();
            try
            {
                DalERP.daRetIngBrutos oDal = new DalERP.daRetIngBrutos();
                DataTable dt = await oDal.RepData(ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enRetencionesPas oEntity = new EdlERP.enRetencionesPas();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Concepto = dr["IngBTypeName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.CerPto = Bdl256.fnHelper.ConvertToInt32(dr["CerPto"]);
                    oEntity.CerNum = Bdl256.fnHelper.ConvertToInt32(dr["CerNum"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.AmountMin = Bdl256.fnHelper.ConvertToDecimal(dr["Minimo"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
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

    public class brPerIngBrutos
    {
        #region GetData
        public List<EdlERP.enPerIngBrutos> GetData(List<Edl256.enKey> oKeyCollection, string UserLog)
        {
            string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oKeyCollection);
            string XmlPath = "ArrayOfEnKey/enKey";
            List<EdlERP.enPerIngBrutos> oCollection = new List<EdlERP.enPerIngBrutos>();
            try
            {
                DalERP.daPerIngBrutos oDal = new DalERP.daPerIngBrutos();
                DataTable dt = oDal.GetData(XmlPath, XmlCollection, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enPerIngBrutos oEntity = new EdlERP.enPerIngBrutos();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.ExcIniDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExcIniDate"]);
                    oEntity.ExcEndDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExcEndDate"]);
                    oEntity.ExcPercent = Bdl256.fnHelper.ConvertToDecimal(dr["ExcPercent"]);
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