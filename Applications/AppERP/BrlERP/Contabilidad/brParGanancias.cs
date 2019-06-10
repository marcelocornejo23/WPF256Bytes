using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
}