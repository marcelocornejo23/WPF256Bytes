using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brSalesPersons
    {
        #region GetList
        public List<EdlDRO.enSalesPerson> GetList()
        {
            List<EdlDRO.enSalesPerson> oEntities = new List<EdlDRO.enSalesPerson>();
            try
            {
                DalDRO.daSalesPersons oDal = new DalDRO.daSalesPersons();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enSalesPerson oEntity = new EdlDRO.enSalesPerson();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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
    public class brRegsSalesPersons
    {
        #region GetData
        public int GetData(List<EdlDRO.dgSalesPerson> oCollection, string UserLog)
        {
            try
            {
                List<EdlDRO.dgSalesPerson> oEntities = new List<EdlDRO.dgSalesPerson>();
                DalDRO.daSalesPersons oDal = new DalDRO.daSalesPersons();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgSalesPerson oEntity = new EdlDRO.dgSalesPerson();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.UserName));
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
        public int UpdData(List<EdlDRO.dgSalesPerson> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalDRO.daSalesPersons oDal = new DalDRO.daSalesPersons();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgSalesPerson/dgSalesPerson";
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
