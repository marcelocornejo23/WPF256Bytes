using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlDRO
{
    public class brProductGroups
    {
        #region GetList
        public List<EdlDRO.enProductGroup> GetList(string UserLog)
        {
            List<EdlDRO.enProductGroup> oEntities = new List<EdlDRO.enProductGroup>();
            try
            {
                //DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
                //DataTable dt = oDal.GetList(UserLog);
                //foreach (DataRow dr in dt.Rows)
                //{
                //    EdlDRO.enProductGroup oEntity = new EdlDRO.enProductGroup();
                //    oEntity.ProdGroupID = Convert.ToInt32(dr["ProdGroupID"].ToString());
                //    oEntity.Name = dr["Name"].ToString().Trim();
                //    oEntities.Add(oEntity);
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }

    public class brCrudProductGroups : Brl256.brINPC
    {
        public brCrudProductGroups()
        {
            _oDal = new DalDRO.daProductGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmProductGroup oEntity = new EdlDRO.cmProductGroup();
                    oEntity.ProdGroupID = Convert.ToInt32(dr["ProdGroupID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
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

        #region GetLaboratories
        public void GetLaboratories(Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory> oEntities = new Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory>();
                DataTable dt = oDal.GetLaboratories(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.dgLaboratory oEntity = new EdlDRO.AlfaBeta.dgLaboratory();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ProdGroupID"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.LaboratoryName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDrugs
        public void GetDrugs(Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug> oEntities = new Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug>();
                DataTable dt = oDal.GetDrugs(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.dgDrug oEntity = new EdlDRO.AlfaBeta.dgDrug();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ProdGroupID"]);
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DrugName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductTypes
        public void GetProductTypes(Edl256.FullObservableCollection<EdlDRO.dgProductType> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductType> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductType>();
                DataTable dt = oDal.GetProductTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductType oEntity = new EdlDRO.dgProductType();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ProdGroupID"]);
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PTypeID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetConservationTemps
        public void GetConservationTemps(Edl256.FullObservableCollection<EdlDRO.dgConservationTemp> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgConservationTemp> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgConservationTemp>();
                DataTable dt = oDal.GetConservationTemps(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgConservationTemp oEntity = new EdlDRO.dgConservationTemp();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ProdGroupID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CTempName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region GetAmountGroups
        public void GetAmountGroups(Edl256.FullObservableCollection<EdlERP.dgAmountGroup> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgAmountGroup> oEntities = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();
                DataTable dt = oDal.GetAmountGroups(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgAmountGroup oEntity = new EdlERP.dgAmountGroup();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ProdGroupID"]);
                    oEntity.AmountID = Bdl256.fnHelper.ConvertToInt32(dr["AmountID"]);
                    oEntity.AmountName = dr["AmountName"].ToString().Trim();
                    oEntity.AmountMin = Bdl256.fnHelper.ConvertToDecimal(dr["AmountMin"]);
                    oEntity.AmountMax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountMax"]);
                    try
                    {
                        oEntity.Include = Convert.ToBoolean(dr["Include"]);
                    }
                    catch { }
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AmountID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetGroupLevelUsers
        public void GetGroupLevelUsers(Edl256.FullObservableCollection<Edl256.dgGroupLevelUser> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                //Edl256.FullObservableCollection<Edl256.dgGroupLevelUser> oEntities = new Edl256.FullObservableCollection<Edl256.dgGroupLevelUser>();
                //DataTable dt = oDal.GetGroupLevelUsers(EntityID, UserLog);
                //foreach (DataRow dr in dt.Rows)
                //{
                //    Edl256.dgGroupLevelUser oEntity = new Edl256.dgGroupLevelUser();
                //    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["ProdGroupID"]);
                //    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                //    oEntity.UserGroupName = dr["UserGroupName"].ToString().Trim();
                //    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                //    oEntity.UserLevelName = dr["UserLevelName"].ToString().Trim();
                //    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                //    oEntity.UserName = dr["UserName"].ToString().Trim();
                //    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                //    oEntities.Add(oEntity);
                //}
                //oCollection.AddRange(oEntities.OrderBy(x => x.UserGroupName).ThenBy(x => x.UserLevelID).ThenBy(x => x.UserName));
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
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathLaboratorys = XmlPath + "/Laboratorys/dgLaboratory";
                string XmlPathCustomerTypes = XmlPath + "/CustomerTypes/dgCustomerType";
                string XmlPathPaymentTypes = XmlPath + "/PaymentTypes/dgPaymentType";
                string XmlPathCTemps = XmlPath + "/CTemps/dgCTemp";
                string XmlPathAmountGroups = XmlPath + "/AmountGroups/dgAmountGroup";
                string XmlPathGroupLevelUsers = XmlPath + "/GroupLevelUsers/dgGroupLevelUser";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathLaboratorys, XmlPathCustomerTypes, XmlPathPaymentTypes,
                    XmlPathCTemps, XmlPathAmountGroups,
                    XmlPathGroupLevelUsers, UserLog);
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
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathLaboratorys = XmlPath + "/Laboratorys/dgLaboratory";
                string XmlPathCustomerTypes = XmlPath + "/CustomerTypes/dgCustomerType";
                string XmlPathPaymentTypes = XmlPath + "/PaymentTypes/dgPaymentType";
                string XmlPathCTemps = XmlPath + "/CTemps/dgCTemp";
                string XmlPathAmountGroups = XmlPath + "/AmountGroups/dgAmountGroup";
                string XmlPathGroupLevelUsers = XmlPath + "/GroupLevelUsers/dgGroupLevelUser";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathLaboratorys, XmlPathCustomerTypes, XmlPathPaymentTypes,
                    XmlPathCTemps, XmlPathAmountGroups,
                    XmlPathGroupLevelUsers, UserLog);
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
