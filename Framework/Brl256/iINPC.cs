using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    interface iINPC
    {
        #region Methods
        int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog);
        int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID);
        Task<int> GetDataAsync(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog);
        string AddData(Edl256.cmBaseINPC oEntity, string UserLog);
        int UpdData(Edl256.cmBaseINPC oEntity, string UserLog);
        int ActData(Edl256.cmBaseINPC oEntity, bool? Active, bool? Enabled, string UserLog);
        int ActData(Edl256.cmBaseINPC oEntity, string StdId, string UserLog);
        int DelData(Edl256.cmBaseINPC oEntity, string UserLog);
        #endregion
    }

    public class brINPC : iINPC
    {
        public Bdl256.bdINPC _oDal;

        #region GetData
        public virtual int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog) { return 0; }
        public virtual int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID = 0) { return 0; }
        #endregion

        #region GetDataAsync SIN USO
        public virtual async Task<int> GetDataAsync(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            return await Task.FromResult(0);
        }
        #endregion

        #region AddData
        public virtual string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                RetVal = _oDal.AddData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public virtual int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.UpdData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region ActData
        public virtual int ActData(Edl256.cmBaseINPC oEntity, string StdID, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlEntity = brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.ActData(XmlPath, XmlEntity, StdID, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        public virtual int ActData(Edl256.cmBaseINPC oEntity, bool? Active, bool? Enabled, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlEntity = brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.ActData(XmlPath, XmlEntity, Active, Enabled, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region DelData
        public virtual int DelData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlEntity = brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.DelData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }

    /// <summary>
    /// Se utilizan en AdjustmentsAcc donde con estos
    /// metodos basicos se puede grabar el comprobante
    /// </summary>
    public class brDocs : brINPC
    {
        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                RetVal = _oDal.AddData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.UpdData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region ActData
        public override int ActData(Edl256.cmBaseINPC oEntity, string StdID, string UserLog)
        {
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.ActData(XmlPath, XmlEntity, StdID, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        public override int ActData(Edl256.cmBaseINPC oEntity, bool? Active, bool? Enabled, string UserLog)
        {
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.ActData(XmlPath, XmlEntity, Active, Enabled, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region DelData
        public override int DelData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.DelData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }

    interface iParameters
    {
        #region Methods
        Edl256.enParameters GetParameters(string Condition);
        #endregion
    }

    public class brParameters : iParameters
    {
        public Bdl256.bdParameters _oDal;

        #region GetParameters
        public virtual Edl256.enParameters GetParameters(string Condition) { return new Edl256.enParameters(); }
        #endregion
    }

    interface iDocEnt
    {
        #region Methods
        Edl256.cmBaseINPC GetData(string Id, string UserLog);
        int UpdData(Edl256.cmBaseINPC oEntity, string UserLog);
        #endregion
    }

    public class brDocEnt : iDocEnt
    {
        public Bdl256.bdDocEnt _oDal;

        #region GetData
        public virtual Edl256.cmBaseINPC GetData(string Id, string UserLog) { return null; }
        #endregion

        #region UpdData
        public virtual int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.UpdData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }

    interface iDocDoc
    {
        #region Methods
        Edl256.cmBaseINPC GetData(string Id, string UserLog);
        string AddData(Edl256.cmBaseINPC oEntity, string UserLog);
        int UpdData(Edl256.cmBaseINPC oEntity, string UserLog);
        #endregion
    }

    public class brDocDoc : iDocDoc
    {
        public Bdl256.bdDocDoc _oDal;

        #region GetData
        public virtual Edl256.cmBaseINPC GetData(string Id, string UserLog) { return null; }
        #endregion

        #region AddData
        public virtual string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                RetVal = _oDal.AddData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public virtual int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = _oDal.UpdData(XmlPath, XmlEntity, UserLog);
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
