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

        #region GetData
        public  int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DalERP.Deudores.daFacTypes oDal = new DalERP.Deudores.daFacTypes();
                DataTable dt = oDal.GetData(Condition, UserLog);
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
                    oEntity.Documents.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.Documents.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.Documents.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.Documents.NoteDoc = dr["NoteDoc"].ToString().Trim();

                    oEntity.Accounting.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.Accounting.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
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
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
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

        #region GetCommercial
        public EdlERP.Deudores.cmFacCommercial GetCommercial(int FacComID, string UserLog)
        {
            EdlERP.Deudores.cmFacCommercial oEntity = new EdlERP.Deudores.cmFacCommercial();
            try
            {
                DalERP.Deudores.daFacCommercials oDal = new DalERP.Deudores.daFacCommercials();
                string Condition = "FacComID=" + FacComID.ToString();
                DataTable dt = oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DiscExp = Bdl256.fnHelper.ConvertToDecimal(dr["DiscExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetAccounting
        public EdlERP.Deudores.cmFacAccounting GetAccounting(int FacAccID, string UserLog)
        {
            EdlERP.Deudores.cmFacAccounting oEntity = new EdlERP.Deudores.cmFacAccounting();
            try
            {
                DalERP.Deudores.daFacAccounting oDal = new DalERP.Deudores.daFacAccounting();
                string Condition = "FacAccID=" + FacAccID.ToString();
                DataTable dt = oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetDocuments
        public EdlERP.Deudores.cmFacDocuments GetDocuments(int FacDocID, string UserLog)
        {
            EdlERP.Deudores.cmFacDocuments oEntity = new EdlERP.Deudores.cmFacDocuments();
            try
            {
                DalERP.Deudores.daFacDocuments oDal = new DalERP.Deudores.daFacDocuments();
                string Condition = "FacDocID=" + FacDocID.ToString();
                DataTable dt = oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetCommissions
        public EdlERP.Deudores.cmFacCommission GetCommission(int FacSalID, string UserLog)
        {
            EdlERP.Deudores.cmFacCommission oEntity = new EdlERP.Deudores.cmFacCommission();
            try
            {
                DalERP.Deudores.daFacCommissions oDal = new DalERP.Deudores.daFacCommissions();
                string Condition = "FacSalID=" + FacSalID.ToString();
                DataTable dt = oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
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

    public class brCrudFacCommercials : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacCommercial oEntity = new EdlERP.Deudores.cmFacCommercial();
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DiscExp = Bdl256.fnHelper.ConvertToDecimal(dr["DiscExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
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
    }

    public class brCrudFacAccounting : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacAccounting oEntity = new EdlERP.Deudores.cmFacAccounting();
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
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
    }

    public class brCrudFacDocuments : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacDocuments oEntity = new EdlERP.Deudores.cmFacDocuments();
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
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
    }
    public class brCrudFacCommissions : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacCommission oEntity = new EdlERP.Deudores.cmFacCommission();
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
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
    }
}
