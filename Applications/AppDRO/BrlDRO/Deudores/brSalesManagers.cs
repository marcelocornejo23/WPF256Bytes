using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brSalesManagers
    {
        #region GetList
        public List<EdlDRO.enSalesManager> GetList(string UserLog)
        {
            List<EdlDRO.enSalesManager> oEntities = new List<EdlDRO.enSalesManager>();
            try
            {
                DalDRO.daSalesManagers oDal = new DalDRO.daSalesManagers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enSalesManager oEntity = new EdlDRO.enSalesManager();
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
    public class brSalesManagersCust
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string Filter, string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalDRO.daSalesManagersCust oDal = new DalDRO.daSalesManagersCust();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["SManagerID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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
    public class brRegsSalesManagers
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlDRO.dgSalesManager> oCollection, string UserLog)
        {
            try
            {
                List<EdlDRO.dgSalesManager> oEntities = new List<EdlDRO.dgSalesManager>();
                DalDRO.daSalesManagers oDal = new DalDRO.daSalesManagers();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgSalesManager oEntity = new EdlDRO.dgSalesManager();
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
        public int UpdData(Edl256.FullObservableCollection<EdlDRO.dgSalesManager> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalDRO.daSalesManagers oDal = new DalDRO.daSalesManagers();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgSalesManager/dgSalesManager";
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
