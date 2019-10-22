using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brAccountsManagers
    {
        #region GetList
        public List<EdlDRO.enAccountsManager> GetList(string UserLog)
        {
            List<EdlDRO.enAccountsManager> oEntities = new List<EdlDRO.enAccountsManager>();
            try
            {
                DalDRO.daAccountsManagers oDal = new DalDRO.daAccountsManagers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAccountsManager oEntity = new EdlDRO.enAccountsManager();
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
    public class brAccountsManagersCust
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string Filter, string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalDRO.daAccountsManagersCust oDal = new DalDRO.daAccountsManagersCust();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["AManagerID"].ToString());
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
    public class brRegsAccountsManagers
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlDRO.dgAccountsManager> oCollection, string UserLog)
        {
            try
            {
                List<EdlDRO.dgAccountsManager> oEntities = new List<EdlDRO.dgAccountsManager>();
                DalDRO.daAccountsManagers oDal = new DalDRO.daAccountsManagers();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgAccountsManager oEntity = new EdlDRO.dgAccountsManager();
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
        public int UpdData(Edl256.FullObservableCollection<EdlDRO.dgAccountsManager> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalDRO.daAccountsManagers oDal = new DalDRO.daAccountsManagers();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgAccountsManager/dgAccountsManager";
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
