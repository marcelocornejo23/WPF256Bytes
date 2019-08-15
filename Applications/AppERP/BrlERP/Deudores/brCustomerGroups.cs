using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlERP
{
    public class brCustomerGroups
    {
        #region GetList
        public List<EdlERP.enCustomerGroup> GetList(string UserLog)
        {
            List<EdlERP.enCustomerGroup> oEntities = new List<EdlERP.enCustomerGroup>();
            try
            {
                //DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
                //DataTable dt = oDal.GetList(UserLog);
                //foreach (DataRow dr in dt.Rows)
                //{
                //    EdlERP.enCustomerGroup oEntity = new EdlERP.enCustomerGroup();
                //    oEntity.CustGroupID = Convert.ToInt32(dr["CustGroupID"].ToString());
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

    public class brCrudCustomerGroups : Brl256.brINPC
    {
        public brCrudCustomerGroups()
        {
            _oDal = new DalERP.daCustomerGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmCustomerGroup oEntity = new EdlERP.cmCustomerGroup();
                    oEntity.CustGroupID = Convert.ToInt32(dr["CustGroupID"].ToString());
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

        #region GetInvTypes
        public void GetInvTypes(Edl256.FullObservableCollection<EdlERP.Deudores.dgInvType> oCollection, int EntityID, string UserLog)
        {
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Deudores.dgInvType> oEntities = new Edl256.FullObservableCollection<EdlERP.Deudores.dgInvType>();
                DataTable dt = oDal.GetInvTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.dgInvType oEntity = new EdlERP.Deudores.dgInvType();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.InvTypeID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetCustomerTypes
        public void GetCustomerTypes(Edl256.FullObservableCollection<EdlERP.dgCustomerType> oCollection, int EntityID, string UserLog)
        {
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgCustomerType> oEntities = new Edl256.FullObservableCollection<EdlERP.dgCustomerType>();
                DataTable dt = oDal.GetCustomerTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgCustomerType oEntity = new EdlERP.dgCustomerType();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CustTypeID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetPaymentTypes
        public void GetPaymentTypes(Edl256.FullObservableCollection<EdlERP.dgPaymentType> oCollection, int EntityID, string UserLog)
        {
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgPaymentType> oEntities = new Edl256.FullObservableCollection<EdlERP.dgPaymentType>();
                DataTable dt = oDal.GetPaymentTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgPaymentType oEntity = new EdlERP.dgPaymentType();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PayTypeID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProvinces
        public void GetProvinces(Edl256.FullObservableCollection<EdlERP.dgProvince> oCollection, int EntityID, string UserLog)
        {
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgProvince> oEntities = new Edl256.FullObservableCollection<EdlERP.dgProvince>();
                DataTable dt = oDal.GetProvinces(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgProvince oEntity = new EdlERP.dgProvince();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ProvinceName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetCities
        public void GetCities(Edl256.FullObservableCollection<EdlERP.dgCities> oCollection, int EntityID, string UserLog)
        {
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgCities> oEntities = new Edl256.FullObservableCollection<EdlERP.dgCities>();
                DataTable dt = oDal.GetCities(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgCities oEntity = new EdlERP.dgCities();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Include = Bdl256.fnHelper.ConvertToBool(dr["Include"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CityName));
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
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgAmountGroup> oEntities = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();
                DataTable dt = oDal.GetAmountGroups(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgAmountGroup oEntity = new EdlERP.dgAmountGroup();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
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
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            try
            {
                //Edl256.FullObservableCollection<Edl256.dgGroupLevelUser> oEntities = new Edl256.FullObservableCollection<Edl256.dgGroupLevelUser>();
                //DataTable dt = oDal.GetGroupLevelUsers(EntityID, UserLog);
                //foreach (DataRow dr in dt.Rows)
                //{
                //    Edl256.dgGroupLevelUser oEntity = new Edl256.dgGroupLevelUser();
                //    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustGroupID"]);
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
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathInvTypes = XmlPath + "/InvTypes/dgInvType";
                string XmlPathCustomerTypes = XmlPath + "/CustomerTypes/dgCustomerType";
                string XmlPathPaymentTypes = XmlPath + "/PaymentTypes/dgPaymentType";
                string XmlPathProvinces = XmlPath + "/Provinces/dgProvince";
                string XmlPathCities = XmlPath + "/Cities/dgCities";
                string XmlPathAmountGroups = XmlPath + "/AmountGroups/dgAmountGroup";
                string XmlPathGroupLevelUsers = XmlPath + "/GroupLevelUsers/dgGroupLevelUser";
                RetVal = oDal.AddData(XmlPath, XmlEntity, 
                    XmlPathInvTypes, XmlPathCustomerTypes, XmlPathPaymentTypes,
                    XmlPathProvinces, XmlPathCities, XmlPathAmountGroups,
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
            DalERP.daCustomerGroups oDal = new DalERP.daCustomerGroups();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathInvTypes = XmlPath + "/InvTypes/dgInvType";
                string XmlPathCustomerTypes = XmlPath + "/CustomerTypes/dgCustomerType";
                string XmlPathPaymentTypes = XmlPath + "/PaymentTypes/dgPaymentType";
                string XmlPathProvinces = XmlPath + "/Provinces/dgProvince";
                string XmlPathCities = XmlPath + "/Cities/dgCities";
                string XmlPathAmountGroups = XmlPath + "/AmountGroups/dgAmountGroup";
                string XmlPathGroupLevelUsers = XmlPath + "/GroupLevelUsers/dgGroupLevelUser";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathInvTypes, XmlPathCustomerTypes, XmlPathPaymentTypes,
                    XmlPathProvinces, XmlPathCities, XmlPathAmountGroups,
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
