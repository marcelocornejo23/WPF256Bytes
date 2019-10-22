using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brCustomers
    {
        #region RepDataCom
        public List<EdlDRO.rpCustomer> RepDataCom(int Filter,
             int InvTypeID, int GroupID, int SPersonID, int CustTypeID,
             string FilComID, string FilPayID, int PayTypeID,
             int PayMethID, string DaysExp, string FDiscount,
             int PListID, string UserLog)
        {
            List<EdlDRO.rpCustomer> oEntities = new List<EdlDRO.rpCustomer>();
            try
            {
                DalDRO.daCustomers oDal = new DalDRO.daCustomers();
                DataTable dt = oDal.RepDataCom(Filter, InvTypeID, GroupID,
                    SPersonID, CustTypeID, FilComID, FilPayID, 
                    PayTypeID, PayMethID, DaysExp, 
                    FDiscount, PListID,UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpCustomer oEntity = new EdlDRO.rpCustomer();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);

                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();


                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                    oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();

                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Phone = dr["Phone"].ToString().Trim();
                    oEntity.Fax = dr["Fax"].ToString().Trim();
                    oEntity.Contact = dr["Contact"].ToString().Trim();
                    oEntity.Schedule = dr["Schedule"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBoolean(dr["LimCredCtr"]);
                    oEntity.LimCredInv = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredInv"]);
                    oEntity.LimCredVal = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredVal"]);
                    oEntity.LimCredDay = Bdl256.fnHelper.ConvertToInt32(dr["LimCredDay"]);
                    oEntity.OwnChecks = Bdl256.fnHelper.ConvertToBoolean(dr["OwnChecks"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBoolean(dr["GlnActive"]);
                    oEntity.SManagerID = Bdl256.fnHelper.ConvertToInt32(dr["SManagerID"]);
                    oEntity.AManagerID = Bdl256.fnHelper.ConvertToInt32(dr["AManagerID"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.IngBTypeName = dr["IngBTypeName"].ToString().Trim();
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.PListName = dr["PListName"].ToString().Trim();
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.SManagerName = dr["SManagerName"].ToString().Trim();
                    oEntity.AManagerName = dr["AManagerName"].ToString().Trim();

                    #region FacCommercials
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DiscExp = Bdl256.fnHelper.ConvertToDecimal(dr["DiscExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    #endregion

                    #region FacAccounting
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacCommissions
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion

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

        #region RepDataGen
        public List<EdlDRO.rpCustomer> RepDataGen(int Filter, 
             int InvTypeID, int GroupID, int SPersonID, int CustTypeID,
             int ProvinceID, int CityID,
             int SManagerID, int AManagerID, int ATypeID, string UserLog)
        {
            List<EdlDRO.rpCustomer> oEntities = new List<EdlDRO.rpCustomer>();
            try
            {
                DalDRO.daCustomers oDal = new DalDRO.daCustomers();
                DataTable dt = oDal.RepDataGen(Filter, InvTypeID, GroupID,
                    SPersonID, CustTypeID, ProvinceID, CityID, 
                    SManagerID, AManagerID, ATypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpCustomer oEntity = new EdlDRO.rpCustomer();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                    oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Phone = dr["Phone"].ToString().Trim();
                    oEntity.Fax = dr["Fax"].ToString().Trim();
                    oEntity.Contact = dr["Contact"].ToString().Trim();
                    oEntity.Schedule = dr["Schedule"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBoolean(dr["LimCredCtr"]);
                    oEntity.LimCredInv = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredInv"]);
                    oEntity.LimCredVal = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredVal"]);
                    oEntity.LimCredDay = Bdl256.fnHelper.ConvertToInt32(dr["LimCredDay"]);
                    oEntity.OwnChecks = Bdl256.fnHelper.ConvertToBoolean(dr["OwnChecks"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBoolean(dr["GlnActive"]);
                    oEntity.SManagerID = Bdl256.fnHelper.ConvertToInt32(dr["SManagerID"]);
                    oEntity.AManagerID = Bdl256.fnHelper.ConvertToInt32(dr["AManagerID"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.IngBTypeName = dr["IngBTypeName"].ToString().Trim();
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.PListName = dr["PListName"].ToString().Trim();
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.SManagerName = dr["SManagerName"].ToString().Trim();
                    oEntity.AManagerName = dr["AManagerName"].ToString().Trim();

                    #region FacCommercials
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DiscExp = Bdl256.fnHelper.ConvertToDecimal(dr["DiscExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    #endregion

                    #region FacAccounting
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacCommissions
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion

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
    public class brCrudCustomers : Brl256.brINPC
    {
        public brCrudCustomers()
        {
            _oDal = new DalDRO.daCustomers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cdCustomer oEntity = new EdlDRO.cdCustomer();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                    oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Phone = dr["Phone"].ToString().Trim();
                    oEntity.Fax = dr["Fax"].ToString().Trim();
                    oEntity.Contact = dr["Contact"].ToString().Trim();
                    oEntity.Schedule = dr["Schedule"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.CustPayName = dr["CustPayName"].ToString().Trim();
                    oEntity.Vacations = Bdl256.fnHelper.ConvertToBoolean(dr["Vacations"]);
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBoolean(dr["LimCredCtr"]);
                    oEntity.LimCredInv = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredInv"]);
                    oEntity.LimCredVal = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredVal"]);
                    oEntity.LimCredDay = Bdl256.fnHelper.ConvertToInt32(dr["LimCredDay"]);
                    oEntity.OwnChecks = Bdl256.fnHelper.ConvertToBoolean(dr["OwnChecks"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.InvProd = Bdl256.fnHelper.ConvertToBoolean(dr["InvProd"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBoolean(dr["GlnActive"]);
                    oEntity.NoteDel = dr["NoteDel"].ToString().Trim();
                    oEntity.SManagerID = Bdl256.fnHelper.ConvertToInt32(dr["SManagerID"]);
                    oEntity.AManagerID = Bdl256.fnHelper.ConvertToInt32(dr["AManagerID"]);
                    oEntity.PanelGroupID = Bdl256.fnHelper.ConvertToInt32(dr["PanelGroupID"]);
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

        #region GetSubAccounts
        public void GetSubAccounts(Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount> oEntities = new Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount>();
                DataTable dt = oDal.GetSubAccounts(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.dgSubAccount oEntity = new EdlERP.Deudores.dgSubAccount();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.CustPayName = dr["CustPayName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.OrdNum).ThenBy(x => x.CustPayName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAdmDocs
        public void GetAdmDocs(Edl256.FullObservableCollection<EdlERP.dgAdmDocCust> oCollection, int EntityID, int EntityTypeID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgAdmDocCust> oEntities = new Edl256.FullObservableCollection<EdlERP.dgAdmDocCust>();
                DataTable dt = oDal.GetAdmDocs(EntityID, EntityTypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgAdmDocCust oEntity = new EdlERP.dgAdmDocCust();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.AdmDocID = Bdl256.fnHelper.ConvertToInt32(dr["AdmDocID"]);
                    oEntity.AdmDocName = dr["AdmDocName"].ToString().Trim();
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AdmDocID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetFacTypes
        public void GetFacTypes(Edl256.FullObservableCollection<EdlDRO.Deudores.dgFacTypesEnt> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Deudores.dgFacTypesEnt> oEntities = new Edl256.FullObservableCollection<EdlDRO.Deudores.dgFacTypesEnt>();
                DataTable dt = oDal.GetFacTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.dgFacTypesEnt oEntity = new EdlDRO.Deudores.dgFacTypesEnt();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacTypeName = dr["FacTypeName"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);

                    #region Drogueria
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.UniPrice = Bdl256.fnHelper.ConvertToBool(dr["UniPrice"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.PurTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PurTypeID"]);
                    #endregion

                    #region FacCommercial
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.FacComRO = Bdl256.fnHelper.ConvertToBool(dr["FacComRO"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DiscExp = Bdl256.fnHelper.ConvertToDecimal(dr["DiscExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    #endregion

                    #region FacAccounting
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.FacAccRO = Bdl256.fnHelper.ConvertToBool(dr["FacAccRO"]);
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacDocuments
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.FacDocRO = Bdl256.fnHelper.ConvertToBool(dr["FacDocRO"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                    #endregion

                    #region DroDocuments
                    oEntity.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                    oEntity.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                    oEntity.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                    #endregion

                    #region FacCommission
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
                    oEntity.FacSalRO = Bdl256.fnHelper.ConvertToBool(dr["FacSalRO"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion

                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.OrdNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetPercepcionesIB
        public void GetPercepcionesIB(Edl256.FullObservableCollection<EdlERP.dgPercepcionesIBCust> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgPercepcionesIBCust> oEntities = new Edl256.FullObservableCollection<EdlERP.dgPercepcionesIBCust>();
                DataTable dt = oDal.GetPercepcionesIB(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgPercepcionesIBCust oEntity = new EdlERP.dgPercepcionesIBCust();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.TaxName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetTaxes
        public void GetTaxes(Edl256.FullObservableCollection<EdlERP.dgTaxes> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgTaxes> oEntities = new Edl256.FullObservableCollection<EdlERP.dgTaxes>();
                DataTable dt = oDal.GetTaxes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgTaxes oEntity = new EdlERP.dgTaxes();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.TaxTypeID).ThenBy(x => x.TaxName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetEmails
        public void GetEmails(Edl256.FullObservableCollection<EdlERP.dgEntityContact> oCollection, int EntityID, string UserLog)
        {
            List<EdlERP.dgEntityContact> oEntities = new List<EdlERP.dgEntityContact>();
            try
            {
                string InfTyp = "";
                string DocTyp = "";
                DalDRO.daCustomers oDal = new DalDRO.daCustomers();
                DataTable dt = oDal.GetEmails(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityContact oEntity = new EdlERP.dgEntityContact();
                    oEntity.InfTyp = dr["InfTyp"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.InfName = dr["InfName"].ToString().Trim();
                    oEntity.EntityID = Convert.ToInt32(dr["EntityID"].ToString());
                    if (InfTyp != oEntity.InfTyp || DocTyp != oEntity.DocTyp)
                    {
                        InfTyp = oEntity.InfTyp;
                        DocTyp = oEntity.DocTyp;
                        foreach (DataRow dx in dt.Rows)
                        {
                            string inftyp = dx["InfTyp"].ToString().Trim();
                            string doctyp = dx["DocTyp"].ToString().Trim();
                            EdlERP.dgEmailContact oEmail = new EdlERP.dgEmailContact();
                            oEmail.Email = dx["Email"].ToString().Trim();
                            oEmail.Active = Bdl256.fnHelper.ConvertToBool(dx["Active"]);
                            if (!String.IsNullOrEmpty(oEmail.Email) & InfTyp == inftyp & DocTyp == doctyp)
                            {
                                oEntity.Emails.Add(oEmail);
                            }
                        }
                        oEntities.Add(oEntity);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            oCollection.AddRange(oEntities.OrderBy(x => x.InfName).ToList());
        }
        #endregion

        #region GetLogAgents
        public void GetLogAgents(Edl256.FullObservableCollection<EdlDRO.dgLogAgentCust> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgLogAgentCust> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgLogAgentCust>();
                DataTable dt = oDal.GetLogAgents(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgLogAgentCust oEntity = new EdlDRO.dgLogAgentCust();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.LogAgentID = Bdl256.fnHelper.ConvertToInt32(dr["LogAgentID"]);
                    oEntity.LogAgentName = dr["LogAgentName"].ToString().Trim();
                    oEntity.City = dr["City"].ToString().Trim();
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.OrdNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetBusinessAgents
        public void GetBusinessAgents(Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgBusinessAgentCust>();
                DataTable dt = oDal.GetBusinessAgents(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgBusinessAgentCust oEntity = new EdlDRO.dgBusinessAgentCust();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.BAgentID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentID"]);
                    oEntity.BAgentName = dr["BAgentName"].ToString().Trim();
                    oEntity.BAgentTypeName = dr["BAgentTypeName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    oEntity.MinSale = Bdl256.fnHelper.ConvertToDecimal(dr["MinSale"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacTypeName = dr["FacTypeName"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active));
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
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            string RetVal = "";
            try
            {
                EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)oEntity;
                obj.SetEmails();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathSubAccounts = XmlPath + "/SubAccounts/dgSubAccount";
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocCust";
                string XmlPathFacTypes = XmlPath + "/FacTypes/dgFacTypesEnt";
                string XmlPathPercepcionesIB = XmlPath + "/PercepcionesIB/dgPercepcionesIBCust";
                string XmlPathTaxes = XmlPath + "/Taxes/dgTaxes";
                string XmlPathEmails = XmlPath + "/Emails/enEmailNotification";
                string XmlPathLogAgents = XmlPath + "/LogAgents/dgLogAgentCust";
                string XmlPathBusinessAgents = XmlPath + "/BusinessAgents/dgBusinessAgentCust";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathSubAccounts, XmlPathAdmDocs,
                    XmlPathFacTypes, XmlPathPercepcionesIB,
                    XmlPathTaxes, XmlPathEmails,
                    XmlPathLogAgents, XmlPathBusinessAgents, UserLog);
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
            DalDRO.daCustomers oDal = new DalDRO.daCustomers();
            int Flag = -1;
            try
            {
                EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)oEntity;
                obj.SetEmails();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathSubAccounts = XmlPath + "/SubAccounts/dgSubAccount";
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocCust";
                string XmlPathFacTypes = XmlPath + "/FacTypes/dgFacTypesEnt";
                string XmlPathPercepcionesIB = XmlPath + "/PercepcionesIB/dgPercepcionesIBCust";
                string XmlPathTaxes = XmlPath + "/Taxes/dgTaxes";
                string XmlPathEmails = XmlPath + "/Emails/enEmailNotification";
                string XmlPathLogAgents = XmlPath + "/LogAgents/dgLogAgentCust";
                string XmlPathBusinessAgents = XmlPath + "/BusinessAgents/dgBusinessAgentCust";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathSubAccounts, XmlPathAdmDocs,
                    XmlPathFacTypes, XmlPathPercepcionesIB,
                    XmlPathTaxes, XmlPathEmails,
                    XmlPathLogAgents, XmlPathBusinessAgents, UserLog);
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

    public class brDocCustomers : Brl256.brDocEnt
    {
        public brDocCustomers()
        {
            _oDal = new DalDRO.daDocCustomers();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cdCustomer oEntity = new EdlDRO.cdCustomer();
            try
            {
                string Condition = "CustomerID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                DataRow dr = dt.Rows[0];
                if (dr != null)
                {
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                    oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Phone = dr["Phone"].ToString().Trim();
                    oEntity.Fax = dr["Fax"].ToString().Trim();
                    oEntity.Contact = dr["Contact"].ToString().Trim();
                    oEntity.Schedule = dr["Schedule"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.CustPayName = dr["CustPayName"].ToString().Trim();
                    oEntity.Vacations = Bdl256.fnHelper.ConvertToBoolean(dr["Vacations"]);
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBoolean(dr["LimCredCtr"]);
                    oEntity.LimCredInv = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredInv"]);
                    oEntity.LimCredVal = Bdl256.fnHelper.ConvertToDecimal(dr["LimCredVal"]);
                    oEntity.LimCredDay = Bdl256.fnHelper.ConvertToInt32(dr["LimCredDay"]);
                    oEntity.OwnChecks = Bdl256.fnHelper.ConvertToBoolean(dr["OwnChecks"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.InvProd = Bdl256.fnHelper.ConvertToBoolean(dr["InvProd"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBoolean(dr["GlnActive"]);
                    oEntity.NoteDel = dr["NoteDel"].ToString().Trim();
                    oEntity.SManagerID = Bdl256.fnHelper.ConvertToInt32(dr["SManagerID"]);
                    oEntity.AManagerID = Bdl256.fnHelper.ConvertToInt32(dr["AManagerID"]);
                    oEntity.PanelGroupID = Bdl256.fnHelper.ConvertToInt32(dr["PanelGroupID"]);

                    #region FacCommercials
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    #endregion

                    #region FacAccounting
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacCommissions
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
