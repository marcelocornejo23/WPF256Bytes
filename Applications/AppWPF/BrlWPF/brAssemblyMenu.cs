using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlWPF
{
    public class brAssemblyMenu
    {
        #region GetList
        public List<EdlWPF.enAssemblyMenu> GetList()
        {
            List<EdlWPF.enAssemblyMenu> oEntities = new List<EdlWPF.enAssemblyMenu>();
            try
            {
                DalWPF.daAssemblyMenu oDal = new DalWPF.daAssemblyMenu();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enAssemblyMenu oEntity = new EdlWPF.enAssemblyMenu();
                    oEntity.AssemblyID = Bdl256.fnHelper.ConvertToInt32(dr["AssemblyID"]);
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

    public class brRegsAssemblyMenu
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgAssemblyMenu> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgAssemblyMenu> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgAssemblyMenu>();
                DalWPF.daAssemblyMenu oDal = new DalWPF.daAssemblyMenu();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgAssemblyMenu oEntity = new EdlWPF.dgAssemblyMenu();
                    oEntity.AssemblyID = Bdl256.fnHelper.ConvertToInt32(dr["AssemblyID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AssemblyID));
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
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgAssemblyMenu> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daAssemblyMenu oDal = new DalWPF.daAssemblyMenu();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgAssemblyMenu/dgAssemblyMenu";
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