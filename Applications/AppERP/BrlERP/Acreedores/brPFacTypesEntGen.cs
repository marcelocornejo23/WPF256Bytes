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
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntCommercials oDal = new DalERP.Acreedores.daFacTypesEntCommercials();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.IdStr = dr["IdStr"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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
    public class brFacTypesEntPayTypeDays
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntPayTypeDays oDal = new DalERP.Acreedores.daFacTypesEntPayTypeDays();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.IdStr = dr["IdStr"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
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

    public class brFacTypesEntPayTypes
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntPayTypes oDal = new DalERP.Acreedores.daFacTypesEntPayTypes();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.IdInt = Convert.ToInt32(dr["PayTypeID"].ToString());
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

    public class brFacTypesEntPayMeths
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntPayMeths oDal = new DalERP.Acreedores.daFacTypesEntPayMeths();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.IdInt = Convert.ToInt32(dr["PayMethID"].ToString());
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

    public class brFacTypesEntDaysExp
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntDaysExp oDal = new DalERP.Acreedores.daFacTypesEntDaysExp();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.IdInt = Convert.ToInt32(dr["DaysExp"].ToString());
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

    public class brFacTypesEntFDiscount
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Acreedores.daFacTypesEntFDiscount oDal = new DalERP.Acreedores.daFacTypesEntFDiscount();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommercials oEntity = new EdlERP.enFacTypesEntCommercials();
                    oEntity.IdInt = Convert.ToInt32(dr["IdInt"].ToString());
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
    public class brFacTypesEntAccounting
    {
        #region GetList
        public List<EdlERP.enFacTypesEntAccounting> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntAccounting> oEntities = new List<EdlERP.enFacTypesEntAccounting>();
            try
            {
                DalERP.Acreedores.daFacTypesEntAccounting oDal = new DalERP.Acreedores.daFacTypesEntAccounting();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntAccounting oEntity = new EdlERP.enFacTypesEntAccounting();
                    oEntity.IdInt = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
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
