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
        public List<EdlERP.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommercials> oEntities = new List<EdlERP.enFacTypesEntCommercials>();
            try
            {
                DalERP.Deudores.daFacTypesEntCommercials oDal = new DalERP.Deudores.daFacTypesEntCommercials();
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
                DalERP.Deudores.daFacTypesEntPayTypeDays oDal = new DalERP.Deudores.daFacTypesEntPayTypeDays();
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
                DalERP.Deudores.daFacTypesEntPayTypes oDal = new DalERP.Deudores.daFacTypesEntPayTypes();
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
                DalERP.Deudores.daFacTypesEntPayMeths oDal = new DalERP.Deudores.daFacTypesEntPayMeths();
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
                DalERP.Deudores.daFacTypesEntDaysExp oDal = new DalERP.Deudores.daFacTypesEntDaysExp();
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
                DalERP.Deudores.daFacTypesEntFDiscount oDal = new DalERP.Deudores.daFacTypesEntFDiscount();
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
                DalERP.Deudores.daFacTypesEntAccounting oDal = new DalERP.Deudores.daFacTypesEntAccounting();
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

    public class brFacTypesEntCommissions
    {
        #region GetList
        public List<EdlERP.enFacTypesEntCommissions> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enFacTypesEntCommissions> oEntities = new List<EdlERP.enFacTypesEntCommissions>();
            try
            {
                DalERP.Deudores.daFacTypesEntCommissions oDal = new DalERP.Deudores.daFacTypesEntCommissions();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enFacTypesEntCommissions oEntity = new EdlERP.enFacTypesEntCommissions();
                    oEntity.IdInt = Convert.ToInt32(dr["SPersonID"].ToString());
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
}
