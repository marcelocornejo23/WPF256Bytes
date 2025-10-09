using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlDRO
{

    public class brSuppliers
    {
        #region RepDataCom
        public async Task<List<EdlDRO.rpSupplier>> RepDataCom(int Filter,
             int InvTypeID, int GroupID, int SuppTypeID,
             string FilComID, string FilPayID, int PayTypeID,
             int PayMethID, string DaysDue, 
             string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpSupplier> oEntities = new List<EdlDRO.rpSupplier>();
            try
            {
                DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
                DataTable dt = await oDal.RepDataCom(Filter, InvTypeID, GroupID,
                    SuppTypeID, FilComID, FilPayID,
                    PayTypeID, PayMethID, DaysDue,
                    UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpSupplier oEntity = new EdlDRO.rpSupplier();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.FilComName = dr["FilComName"].ToString().Trim();
                    oEntity.FilPayName = dr["FilPayName"].ToString().Trim();
                    oEntity.DaysDueName = dr["DaysDueName"].ToString().Trim();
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
        public async Task<List<EdlDRO.rpSupplier>> RepDataGen(int Filter,
             int InvTypeID, int GroupID, int SuppTypeID,
             int ProvinceID, int CityID, string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpSupplier> oEntities = new List<EdlDRO.rpSupplier>();
            try
            {
                DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
                DataTable dt = await oDal.RepDataGen(Filter, InvTypeID, GroupID,
                    SuppTypeID, ProvinceID, CityID, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpSupplier oEntity = new EdlDRO.rpSupplier();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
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
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.IngBTypeName = dr["IngBTypeName"].ToString().Trim();

                    #region FacCommercial
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.DiscDue = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDue"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region FacAccounting
                    oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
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
    public class brCrudSuppliers : Brl256.brINPC
    {
        public brCrudSuppliers()
        {
            _oDal = new DalDRO.daSuppliers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cdSupplier oEntity = new EdlDRO.cdSupplier();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
                    oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                    oEntity.GciaComm = Bdl256.fnHelper.ConvertToDecimal(dr["GciaComm"]);
                    oEntity.GciaIvaE = Bdl256.fnHelper.ConvertToDecimal(dr["GciaIvaE"]);
                    oEntity.GciaIvaM = Bdl256.fnHelper.ConvertToDecimal(dr["GciaIvaM"]);
                    oEntity.GciaExcIni = Bdl256.fnHelper.ConvertToDateTime(dr["GciaExcIni"]);
                    oEntity.GciaExcEnd = Bdl256.fnHelper.ConvertToDateTime(dr["GciaExcEnd"]);
                    oEntity.GciaExcPer = Bdl256.fnHelper.ConvertToDecimal(dr["GciaExcPer"]);
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.GciaAutoRetencion = Bdl256.fnHelper.ConvertToBoolean(dr["GciaAutoRetencion"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CBU = dr["CBU"].ToString().Trim();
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
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.SuppPayName = dr["SuppPayName"].ToString().Trim();
                    oEntity.CodCliente = Bdl256.fnHelper.ConvertToInt32(dr["CodCliente"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.InvProd = Bdl256.fnHelper.ConvertToBoolean(dr["InvProd"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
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
        public void GetSubAccounts(Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount> oEntities = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount>();
                DataTable dt = oDal.GetSubAccounts(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.dgSubAccount oEntity = new EdlERP.Acreedores.dgSubAccount();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.SuppPayName = dr["SuppPayName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.OrdNum).ThenBy(x => x.SuppPayName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAdmDocs
        public void GetAdmDocs(Edl256.FullObservableCollection<EdlERP.dgAdmDocSupp> oCollection, int EntityID, int EntityTypeID, string UserLog)
        {
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgAdmDocSupp> oEntities = new Edl256.FullObservableCollection<EdlERP.dgAdmDocSupp>();
                DataTable dt = oDal.GetAdmDocs(EntityID, EntityTypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgAdmDocSupp oEntity = new EdlERP.dgAdmDocSupp();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.AdmDocID = Bdl256.fnHelper.ConvertToInt32(dr["AdmDocID"]);
                    oEntity.AdmDocName = dr["AdmDocName"].ToString().Trim();
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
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
        public void GetFacTypes(Edl256.FullObservableCollection<EdlDRO.Acreedores.dgFacTypesEnt> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Acreedores.dgFacTypesEnt> oEntities = new Edl256.FullObservableCollection<EdlDRO.Acreedores.dgFacTypesEnt>();
                DataTable dt = oDal.GetFacTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.dgFacTypesEnt oEntity = new EdlDRO.Acreedores.dgFacTypesEnt();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.FacTypeName = dr["FacTypeName"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);

                    #region Drogueria
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    #endregion

                    #region FacCommercial
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.FacComRO = Bdl256.fnHelper.ConvertToBool(dr["FacComRO"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.DiscDue = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDue"]);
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
                    #endregion

                    #region FacAccounting
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.FacAccRO = Bdl256.fnHelper.ConvertToBool(dr["FacAccRO"]);
                    oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.IsDefault).ThenByDescending(x=>x.Active).ThenBy(x => x.OrdNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetRetencionesIB
        public void GetRetencionesIB(Edl256.FullObservableCollection<EdlERP.dgRetencionesIBSupp> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgRetencionesIBSupp> oEntities = new Edl256.FullObservableCollection<EdlERP.dgRetencionesIBSupp>();
                DataTable dt = oDal.GetRetencionesIB(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgRetencionesIBSupp oEntity = new EdlERP.dgRetencionesIBSupp();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.Coeficiente = Bdl256.fnHelper.ConvertToDecimal(dr["Coeficiente"]);
                    oEntity.ExcIniDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExcIniDate"]);
                    oEntity.ExcEndDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExcEndDate"]);
                    oEntity.ExcPercent = Bdl256.fnHelper.ConvertToDecimal(dr["ExcPercent"]);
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
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgTaxes> oEntities = new Edl256.FullObservableCollection<EdlERP.dgTaxes>();
                DataTable dt = oDal.GetTaxes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgTaxes oEntity = new EdlERP.dgTaxes();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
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
                DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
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
                            Edl256.dgEmailContact oEmail = new Edl256.dgEmailContact();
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

        #region GetAgents
        public void GetAgents(Edl256.FullObservableCollection<EdlDRO.dgAgentsSupp> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgAgentsSupp> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgAgentsSupp>();
                DataTable dt = oDal.GetAgents(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgAgentsSupp oEntity = new EdlDRO.dgAgentsSupp();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.City = dr["City"].ToString().Trim();
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.OrdNum).ThenBy(x => x.AgentName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetLaboratories
        public void GetLaboratories(Edl256.FullObservableCollection<EdlDRO.dgLaboratoriesSupp> oCollection, int EntityID, string UserLog)
        {
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgLaboratoriesSupp> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgLaboratoriesSupp>();
                DataTable dt = oDal.GetLaboratories(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgLaboratoriesSupp oEntity = new EdlDRO.dgLaboratoriesSupp();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.SuppPayName = dr["SuppPayName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            string RetVal = "";
            try
            {
                EdlDRO.cmCrudSupplier obj = (EdlDRO.cmCrudSupplier)oEntity;
                obj.SetEmails();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathSubAccounts = XmlPath + "/SubAccounts/dgSubAccount";
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocSupp";
                string XmlPathFacTypes = XmlPath + "/FacTypes/dgFacTypesEnt";
                string XmlPathRetencionesIB = XmlPath + "/RetencionesIB/dgRetencionesIBSupp";
                string XmlPathTaxes = XmlPath + "/Taxes/dgTaxes";
                string XmlPathEmails = XmlPath + "/Emails/enEmailNotification";
                string XmlPathAgents = XmlPath + "/Agents/dgAgentsSupp";
                string XmlPathLaboratories = XmlPath + "/Laboratories/dgLaboratoriesSupp";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathSubAccounts, XmlPathAdmDocs,
                    XmlPathFacTypes, XmlPathRetencionesIB,
                    XmlPathTaxes, XmlPathEmails,
                    XmlPathAgents, XmlPathLaboratories, UserLog);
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
            DalDRO.daSuppliers oDal = new DalDRO.daSuppliers();
            int Flag = -1;
            try
            {
                EdlDRO.cmCrudSupplier obj = (EdlDRO.cmCrudSupplier)oEntity;
                obj.SetEmails();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathSubAccounts = XmlPath + "/SubAccounts/dgSubAccount";
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocSupp";
                string XmlPathFacTypes = XmlPath + "/FacTypes/dgFacTypesEnt";
                string XmlPathRetencionesIB = XmlPath + "/RetencionesIB/dgRetencionesIBSupp";
                string XmlPathTaxes = XmlPath + "/Taxes/dgTaxes";
                string XmlPathEmails = XmlPath + "/Emails/enEmailNotification";
                string XmlPathAgents = XmlPath + "/Agents/dgAgentsSupp";
                string XmlPathLaboratories = XmlPath + "/Laboratories/dgLaboratoriesSupp";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathSubAccounts, XmlPathAdmDocs,
                    XmlPathFacTypes, XmlPathRetencionesIB,
                    XmlPathTaxes, XmlPathEmails,
                    XmlPathAgents, XmlPathLaboratories, UserLog);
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

    public class brDocSuppliers : Brl256.brDocEnt
    {
        public brDocSuppliers()
        {
            _oDal = new DalDRO.daDocSuppliers();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cdSupplier oEntity = new EdlDRO.cdSupplier();
            try
            {
                string Condition = "SupplierID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                        oEntity.Name = dr["Name"].ToString().Trim();
                        oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                        oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                        oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                        oEntity.TaxName = dr["TaxName"].ToString().Trim();
                        oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                        oEntity.IvaName = dr["IvaName"].ToString().Trim();
                        oEntity.Cuit = dr["Cuit"].ToString().Trim();
                        oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
                        oEntity.GciaInsc = dr["GciaInsc"].ToString().Trim();
                        oEntity.GciaComm = Bdl256.fnHelper.ConvertToDecimal(dr["GciaComm"]);
                        oEntity.GciaIvaE = Bdl256.fnHelper.ConvertToDecimal(dr["GciaIvaE"]);
                        oEntity.GciaIvaM = Bdl256.fnHelper.ConvertToDecimal(dr["GciaIvaM"]);
                        oEntity.GciaExcIni = Bdl256.fnHelper.ConvertToDateTime(dr["GciaExcIni"]);
                        oEntity.GciaExcEnd = Bdl256.fnHelper.ConvertToDateTime(dr["GciaExcEnd"]);
                        oEntity.GciaExcPer = Bdl256.fnHelper.ConvertToDecimal(dr["GciaExcPer"]);
                        oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                        oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                        oEntity.GciaAutoRetencion = Bdl256.fnHelper.ConvertToBoolean(dr["GciaAutoRetencion"]);
                        oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                        oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                        oEntity.CBU = dr["CBU"].ToString().Trim();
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
                        oEntity.Note = dr["Note"].ToString().Trim();
                        oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                        oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                        oEntity.CreUser = dr["CreUser"].ToString().Trim();
                        oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                        oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                        oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                        #region FacCommercial
                        oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                        oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                        oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                        oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                        oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                        #endregion

                        #region FacAccounting
                        oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                        oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                        oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                        oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                        oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetList
        public List<EdlERP.enSupplier> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enSupplier> oEntities = new List<EdlERP.enSupplier>();
            try
            {
                DalDRO.daDocSuppliers oDal = new DalDRO.daDocSuppliers();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enSupplier oEntity = new EdlERP.enSupplier();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Phone = dr["Phone"].ToString().Trim();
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

