using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brMenu
    {
        #region GetList
        public List<EdlWPF.enMenu> GetList(int PadID, string UserLog)
        {
            List<EdlWPF.enMenu> oEntities = new List<EdlWPF.enMenu>();
            try
            {
                DalWPF.daMenu oDal = new DalWPF.daMenu();
                DataTable dt = oDal.GetList(PadID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enMenu oEntity = new EdlWPF.enMenu();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.Name = dr["Header"].ToString().Trim();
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
    public class brRegsMenu
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgMenu> oCollection, int PadID, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection <EdlWPF.dgMenu> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgMenu>();
                DalWPF.daRegsMenu oDal = new DalWPF.daRegsMenu();
                DataTable dt = oDal.GetData(PadID==0 ? "": PadID.ToString(), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgMenu oEntity = new EdlWPF.dgMenu();
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.AssemblyName = dr["AssemblyName"].ToString().Trim();
                    oEntity.ParentControl = dr["ParentControl"].ToString().Trim();
                    oEntity.UserControl = dr["UserControl"].ToString().Trim();
                    oEntity.Icon = dr["Icon"].ToString().Trim();
                    oEntity.Parameter = dr["Parameter"].ToString().Trim();
                    oEntity.AccessFilterID = Bdl256.fnHelper.ConvertToInt32(dr["AccessFilterID"]);
                    oEntity.AccessFilterName = dr["AccessFilterName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PadOrdNum).ThenBy(x => x.SubMenu).ThenBy(x => x.OrdNum));
                int padid = 0;
                int alternationindex = 1;
                int ordnum = 0;
                for (int i = 0; i < oCollection.Count; i++)
                {
                    if(oCollection[i].PadID!=padid)
                    {
                        padid = oCollection[i].PadID;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                        ordnum = 0;
                    }
                    ordnum++;
                    oCollection[i].OrdNum = ordnum;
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
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgMenu> oCollection, string UserLog)
        //public int UpdData(List<EdlWPF.dgMenu> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daRegsMenu oDal = new DalWPF.daRegsMenu();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgMenu/dgMenu";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region RepData
        public async Task<List<EdlWPF.cmMenu>> RepData(int PadID, string UserLog, CancellationToken token)
        {
            List<EdlWPF.cmMenu> oEntities = new List<EdlWPF.cmMenu>();
            try
            {
                DalWPF.daRegsMenu oDal = new DalWPF.daRegsMenu();
                DataTable dt = await oDal.RepData(PadID, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmMenu oEntity = new EdlWPF.cmMenu();
                    oEntity.PadMenu = dr["PadName"].ToString().Trim();
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.AssemblyName = dr["AssemblyName"].ToString().Trim();
                    oEntity.ParentControl = dr["ParentControl"].ToString().Trim();
                    oEntity.UserControl = dr["UserControl"].ToString().Trim();
                    oEntity.Icon = dr["Icon"].ToString().Trim();
                    oEntity.Parameter = dr["Parameter"].ToString().Trim();
                    oEntity.AccessFilterName = dr["AccessFilterName"].ToString().Trim();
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
}

