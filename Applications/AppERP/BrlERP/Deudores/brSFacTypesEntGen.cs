using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brFacTypesEntCommercials
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Deudores.daFacTypesEntCommercials oDal = new DalERP.Deudores.daFacTypesEntCommercials();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.FilterID = dr["FilterID"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ItemsA = Convert.ToInt32(dr["ItemsA"].ToString());
                    oEntity.ItemsI = Convert.ToInt32(dr["ItemsI"].ToString());
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysExp = Convert.ToInt32(dr["DaysExp"].ToString());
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
                DalERP.Deudores.daFacTypesEntPayTypeDaysExp oDal = new DalERP.Deudores.daFacTypesEntPayTypeDaysExp();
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
                DalERP.Deudores.daFacTypesEntPayType oDal = new DalERP.Deudores.daFacTypesEntPayType();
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
                DalERP.Deudores.daFacTypesEntPayMeth oDal = new DalERP.Deudores.daFacTypesEntPayMeth();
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
                DalERP.Deudores.daFacTypesEntDaysExp oDal = new DalERP.Deudores.daFacTypesEntDaysExp();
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

    public class brFacTypesEntFDiscount
    {
        #region GetList
        public List<EdlERP.enFacTypesEntFDiscount> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntFDiscount> oEntities = new List<EdlERP.enFacTypesEntFDiscount>();
            try
            {
                DalERP.Deudores.daFacTypesEntFDiscount oDal = new DalERP.Deudores.daFacTypesEntFDiscount();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntFDiscount oEntity = new EdlERP.enFacTypesEntFDiscount();
                    oEntity.FilterID = Convert.ToInt32(dr["FilterID"].ToString());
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

    public class brFacTypesEntCommissions
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommissions> GetList(string UserLog)
        {
            List<EdlERP.enFacTypesEntCommissions> oEntities = new List<EdlERP.enFacTypesEntCommissions>();
            try
            {
                DalERP.Deudores.daFacTypesEntCommissions oDal = new DalERP.Deudores.daFacTypesEntCommissions();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommissions oEntity = new EdlERP.enFacTypesEntCommissions();
                    oEntity.FilterID = Convert.ToInt32(dr["FilterID"].ToString());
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
                DalERP.Deudores.daFacTypesEntAccounting oDal = new DalERP.Deudores.daFacTypesEntAccounting();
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
