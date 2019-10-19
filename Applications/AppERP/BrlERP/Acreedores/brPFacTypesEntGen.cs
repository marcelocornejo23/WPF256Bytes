using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Acreedores
{
    public class brFacTypesEntCommercials
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntCommercials oDal = new DalERP.Acreedores.daFacTypesEntCommercials();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    //oEntity.FilterID = dr["FilterID"].ToString().Trim();
                    //oEntity.Name = dr["Name"].ToString().Trim();
                    //oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    //oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
                    //oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    //oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    //oEntity.DaysExp = Convert.ToInt32(dr["DaysExp"].ToString());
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
    public class brFacTypesEntPayTypeDaysExp
    {
        #region GetList
        public List<EdlERP.enFacTypesEntPayTypeDaysExp> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntPayTypeDaysExp> oEntities = new List<EdlERP.enFacTypesEntPayTypeDaysExp>();
            try
            {
                DalERP.Acreedores.daFacTypesEntPayTypeDaysExp oDal = new DalERP.Acreedores.daFacTypesEntPayTypeDaysExp();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntPayTypeDaysExp oEntity = new EdlERP.enFacTypesEntPayTypeDaysExp();
                    oEntity.FilterID = dr["FilterID"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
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

    public class brFacTypesEntPayType
    {
        #region GetList
        public List<EdlERP.enFacTypesEntPayType> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntPayType> oEntities = new List<EdlERP.enFacTypesEntPayType>();
            try
            {
                DalERP.Acreedores.daFacTypesEntPayType oDal = new DalERP.Acreedores.daFacTypesEntPayType();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntPayType oEntity = new EdlERP.enFacTypesEntPayType();
                    oEntity.PayTypeID = Convert.ToInt32(dr["PayTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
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

    public class brFacTypesEntPayMeth
    {
        #region GetList
        public List<EdlERP.enFacTypesEntPayMeth> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntPayMeth> oEntities = new List<EdlERP.enFacTypesEntPayMeth>();
            try
            {
                DalERP.Acreedores.daFacTypesEntPayMeth oDal = new DalERP.Acreedores.daFacTypesEntPayMeth();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntPayMeth oEntity = new EdlERP.enFacTypesEntPayMeth();
                    oEntity.PayMethID = Convert.ToInt32(dr["PayMethID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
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

    public class brFacTypesEntDaysExp
    {
        #region GetList
        public List<EdlERP.enFacTypesEntDaysExp> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntDaysExp> oEntities = new List<EdlERP.enFacTypesEntDaysExp>();
            try
            {
                DalERP.Acreedores.daFacTypesEntDaysExp oDal = new DalERP.Acreedores.daFacTypesEntDaysExp();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntDaysExp oEntity = new EdlERP.enFacTypesEntDaysExp();
                    oEntity.DaysExp = Convert.ToInt32(dr["DaysExp"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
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
    public class brFacTypesEntAccounting
    {
        #region GetList
        public List<EdlERP.enFacTypesEntAccounting> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntAccounting> oEntities = new List<EdlERP.enFacTypesEntAccounting>();
            try
            {
                DalERP.Acreedores.daFacTypesEntAccounting oDal = new DalERP.Acreedores.daFacTypesEntAccounting();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntAccounting oEntity = new EdlERP.enFacTypesEntAccounting();
                    oEntity.FilterID = dr["FilterID"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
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
