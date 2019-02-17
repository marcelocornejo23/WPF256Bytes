using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brDocNums
    { 
        #region GetList
        public List<EdlERP.enDocNum> GetList(string DocNum, string Doc)
        {
            List<EdlERP.enDocNum> oEntities = new List<EdlERP.enDocNum>();
            try
            {
                DalERP.daDocNums oDal = new DalERP.daDocNums();
                DataTable dt = oDal.GetList(DocNum);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enDocNum oEntity = new EdlERP.enDocNum();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }
    public class brRegsDocNums
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlERP.dgDocNum> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgDocNum> oEntities = new Edl256.FullObservableCollection<EdlERP.dgDocNum>();
                DalERP.daDocNums oDal = new DalERP.daDocNums();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgDocNum oEntity = new EdlERP.dgDocNum();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.Descrip = dr["Descrip"].ToString();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocTyp).ThenBy(x => x.DocLet).ThenBy(x => x.DocPto));
                string doctyp="";
                int alternationindex = 1;
                for (int i = 0; i < oCollection.Count; i++)
                {
                    if (oCollection[i].DocTyp != doctyp)
                    {
                        doctyp = oCollection[i].DocTyp;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oCollection[i].AlternationIndex = alternationindex;
                }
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
        public int UpdData(Edl256.FullObservableCollection<EdlERP.dgDocNum> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.daDocNums oDal = new DalERP.daDocNums();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgDocNum/dgDocNum";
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