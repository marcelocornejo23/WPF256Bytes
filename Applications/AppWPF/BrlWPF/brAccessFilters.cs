using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brAccessFilters
    {
        #region GetList
        public List<EdlWPF.enAccessFilter> GetList()
        {
            List<EdlWPF.enAccessFilter> oEntities = new List<EdlWPF.enAccessFilter>();
            try
            {
                DalWPF.daAccessFilters oDal = new DalWPF.daAccessFilters();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enAccessFilter oEntity = new EdlWPF.enAccessFilter();
                    oEntity.AccessFilterID = Bdl256.fnHelper.ConvertToInt32(dr["AccessFilterID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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

    public class brRegsAccessFilters
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgAccessFilter> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgAccessFilter> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgAccessFilter>();
                DalWPF.daAccessFilters oDal = new DalWPF.daAccessFilters();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgAccessFilter oEntity = new EdlWPF.dgAccessFilter();
                    oEntity.AccessFilterID = Bdl256.fnHelper.ConvertToInt32(dr["AccessFilterID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AccessFilterID));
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
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgAccessFilter> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daAccessFilters oDal = new DalWPF.daAccessFilters();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgAccessFilter/dgAccessFilter";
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