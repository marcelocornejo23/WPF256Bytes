using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Deudores
{
    public class brFacTypes
    {
        #region GetList
        public List<EdlERP.Deudores.enFacType> GetList(string UserLog)
        {
            List<EdlERP.Deudores.enFacType> oEntities = new List<EdlERP.Deudores.enFacType>();
            try
            {
                DalERP.Deudores.daFacTypes oDal = new DalERP.Deudores.daFacTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enFacType oEntity = new EdlERP.Deudores.enFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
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

    public class brFacTypeCust
    {
        #region GetList
        public List<EdlERP.Deudores.enFacTypeCust> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Deudores.enFacTypeCust> oEntities = new List<EdlERP.Deudores.enFacTypeCust>();
            try
            {
                DalERP.Deudores.daFacTypeCust oDal = new DalERP.Deudores.daFacTypeCust();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enFacTypeCust oEntity = new EdlERP.Deudores.enFacTypeCust();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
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
    public class brCrudFacTypes : Brl256.brINPC
    {
        public brCrudFacTypes()
        {
            _oDal = new DalERP.Deudores.daFacTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacType oEntity = new EdlERP.Deudores.cmFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBoolean(dr["LimCredCtr"]);
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());

                    oEntity.Commercial.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.Commercial.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.Commercial.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.Commercial.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.Commercial.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.Commercial.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.Commercial.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.Commercial.DiscExp = Bdl256.fnHelper.ConvertToDecimal(dr["DiscExp"]);
                    oEntity.Commercial.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.Commercial.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.Commercial.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Commercial.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Commercial.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.Commercial.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);

                    oEntity.Documents.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.Documents.DocTypeID= Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.Documents.InvCopies= Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.Documents.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.Documents.NoteDoc = dr["NoteDoc"].ToString().Trim();

                    oEntity.Accounting.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.Accounting.ConceptoID= Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.Accounting.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.Accounting.AccAcrName = dr["AccAcrName"].ToString().Trim();

                    oEntity.Commission.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
                    oEntity.Commission.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.Commission.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.Commission.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);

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

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Deudores.daFacTypes oDal = new DalERP.Deudores.daFacTypes();
            string RetVal = "";
            try
            {
                EdlERP.Deudores.cmFacType obj = (EdlERP.Deudores.cmFacType)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCommercial = XmlPath + "/Commercial";
                string XmlPathAccounting = XmlPath + "/Accounting";
                string XmlPathDocuments = XmlPath + "/Documents";
                string XmlPathCommission = XmlPath + "/Commission";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathCommercial, XmlPathAccounting,
                    XmlPathDocuments, XmlPathCommission, UserLog);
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
            DalERP.Deudores.daFacTypes oDal = new DalERP.Deudores.daFacTypes();
            int Flag = -1;
            try
            {
                EdlERP.Deudores.cmFacType obj = (EdlERP.Deudores.cmFacType)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathCommercial = XmlPath + "/Commercial";
                string XmlPathAccounting = XmlPath + "/Accounting";
                string XmlPathDocuments = XmlPath + "/Documents";
                string XmlPathCommission = XmlPath + "/Commission";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathCommercial, XmlPathAccounting,
                    XmlPathDocuments, XmlPathCommission, UserLog);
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
