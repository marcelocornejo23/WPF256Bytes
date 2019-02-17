using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brPadMenu
    {
        #region GetList
        public List<EdlWPF.enPadMenu> GetList()
        {
            List<EdlWPF.enPadMenu> oEntities = new List<EdlWPF.enPadMenu>();
            try
            {
                DalWPF.daPadMenu oDal = new DalWPF.daPadMenu();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPadMenu oEntity = new EdlWPF.enPadMenu();
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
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

    public class brRegsPadMenu
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgPadMenu> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgPadMenu> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgPadMenu>();
                DalWPF.daPadMenu oDal = new DalWPF.daPadMenu();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPadMenu oEntity = new EdlWPF.dgPadMenu();
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Icon = dr["Icon"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.OrdNum));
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
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgPadMenu> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daPadMenu oDal = new DalWPF.daPadMenu();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgPadMenu/dgPadMenu";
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