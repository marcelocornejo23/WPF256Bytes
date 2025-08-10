using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brPLabListTypes
    {
        #region GetList
        public List<EdlDRO.cmPLabListType> GetList(string UserLog)
        {
            List<EdlDRO.cmPLabListType> oEntities = new List<EdlDRO.cmPLabListType>();
            try
            {
                DalDRO.daPLabListTypes oDal = new DalDRO.daPLabListTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmPLabListType oEntity = new EdlDRO.cmPLabListType();
                    oEntity.LTypeID = Bdl256.fnHelper.ConvertToInt32(dr["LTypeID"]);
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
    public class brPLabPriceList
    {
        #region GetList
        public List<EdlDRO.enPLabPriceList> GetList(string UserLog)
        {
            List<EdlDRO.enPLabPriceList> oEntities = new List<EdlDRO.enPLabPriceList>();
            try
            {
                DalDRO.daPLabPriceList oDal = new DalDRO.daPLabPriceList();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enPLabPriceList oEntity = new EdlDRO.enPLabPriceList();
                    oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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

    public class brPLabPriceListLab
    {
        #region GetList
        public List<EdlDRO.enPLabPriceListLab> GetList(int LaboratoryID, int llistid)
        {
            int LListID = 0;
            List<EdlDRO.enPLabPriceListLab> oEntities = new List<EdlDRO.enPLabPriceListLab>();
            EdlDRO.enPLabPriceListLab oEntity = new EdlDRO.enPLabPriceListLab();
            EdlDRO.enPLabPriceListCol oCol = new EdlDRO.enPLabPriceListCol();
            try
            {
                DalDRO.daPLabPriceList oDal = new DalDRO.daPLabPriceList();
                DataTable ds = oDal.GetLabPriceListLab(LaboratoryID, llistid);
                DataView dv = new DataView(ds);
                dv.Sort = "LListID";
                DataTable dt = dv.ToTable();
                foreach (DataRow dr in dt.Rows)
                {
                    if (LListID != Bdl256.fnHelper.ConvertToInt32(dr["LListID"]))
                    {
                        if (oEntity.Name != null)
                        {
                            var SortedList = oEntity.Cols.OrderBy(x => x.ColNro).ToList();
                            int ColOrd = 1;
                            for (int i = 0; i < SortedList.Count; i++)
                            {
                                if (SortedList[i].ColNro != 0)
                                {
                                    int ColID = SortedList[i].ColID;
                                    for (int j = 0; j < oEntity.Cols.Count; j++)
                                    {
                                        if (oEntity.Cols[j].ColID == ColID)
                                        {
                                            oEntity.Cols[j].ColOrd = ColOrd;
                                            break;
                                        }
                                    }
                                    ColOrd++;
                                }
                            }
                            oEntities.Add(oEntity);
                        }
                        oEntity = new EdlDRO.enPLabPriceListLab();
                        oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                        oEntity.Name = dr["Name"].ToString().Trim();
                        oEntity.Formula = dr["Formula"].ToString().Trim();
                        oEntity.LListNote = dr["LListNote"].ToString().Trim();
                        oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                        oEntity.ProcFile = Bdl256.fnHelper.ConvertToBool(dr["ProcFile"]);
                        oEntity.LTypeID = Bdl256.fnHelper.ConvertToInt32(dr["LTypeID"]);
                        oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                        oEntity.Cols = new List<EdlDRO.enPLabPriceListCol>();
                        LListID = oEntity.LListID;
                    }
                    oCol = new EdlDRO.enPLabPriceListCol();
                    oCol.ColID = Bdl256.fnHelper.ConvertToInt32(dr["ColID"]);
                    oCol.ColNro = Bdl256.fnHelper.ConvertToInt32(dr["ColNro"]);
                    oCol.LabName = dr["LabName"].ToString().Trim();
                    oCol.Note = dr["Note"].ToString().Trim();
                    oEntity.Cols.Add(oCol);
                }
                if (oEntity.Name != null)
                {
                    var SortedList = oEntity.Cols.OrderBy(x => x.ColNro).ToList();
                    int ColOrd = 1;
                    for (int i = 0; i < SortedList.Count; i++)
                    {
                        if (SortedList[i].ColNro != 0)
                        {
                            int ColID = SortedList[i].ColID;
                            for (int j = 0; j < oEntity.Cols.Count; j++)
                            {
                                if (oEntity.Cols[j].ColID == ColID)
                                {
                                    oEntity.Cols[j].ColOrd = ColOrd;
                                    break;
                                }
                            }
                            ColOrd++;
                        }
                    }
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

    public class brCrudPLabPriceList : Brl256.brINPC
    {
        public brCrudPLabPriceList()
        {
            _oDal = new DalDRO.daPLabPriceList();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmPLabPriceList oEntity = new EdlDRO.cmPLabPriceList();
                    oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBool(dr["Enabled"]);
                    oEntity.ProcFile = Bdl256.fnHelper.ConvertToBool(dr["ProcFile"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.PListName = dr["PListName"].ToString().Trim();
                    oEntity.LTypeID = Bdl256.fnHelper.ConvertToInt32(dr["LTypeID"]);
                    oEntity.LTypeName = dr["LTypeName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Formula = dr["Formula"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region GetLabPriceListColumns
        public void GetLabPriceListColumns(Edl256.FullObservableCollection<EdlDRO.dgPLabPriceListCol> oCollection, int EntityID)
        {
            DalDRO.daPLabPriceList oDal = new DalDRO.daPLabPriceList();
            try
            {
                oCollection.Clear();
                Edl256.FullObservableCollection<EdlDRO.dgPLabPriceListCol> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgPLabPriceListCol>();
                DataTable dt = oDal.GetLabPriceListColumns(EntityID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgPLabPriceListCol oEntity = new EdlDRO.dgPLabPriceListCol();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.ColID = Bdl256.fnHelper.ConvertToInt32(dr["ColID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Descrip = dr["Descrip"].ToString().Trim();
                    oEntity.ColNro = Bdl256.fnHelper.ConvertToInt32(dr["ColNro"]);
                    oEntity.ColOrd = Bdl256.fnHelper.ConvertToInt32(dr["ColOrD"]);
                    oEntity.LabName = dr["LabName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ColOrd == 0 ? 1 : 0).ThenBy(x => x.ColOrd).ThenBy(x => x.ColID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daPLabPriceList oDal = new DalDRO.daPLabPriceList();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathLabPriceListColumns = XmlPath + "/Cols/dgPLabPriceListCol";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathLabPriceListColumns, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public new int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daPLabPriceList oDal = new DalDRO.daPLabPriceList();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathLabPriceListColumns = XmlPath + "/Cols/dgPLabPriceListCol";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathLabPriceListColumns, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}
