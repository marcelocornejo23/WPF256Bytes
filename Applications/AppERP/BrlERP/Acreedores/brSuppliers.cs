using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brSuppliers
    {
        #region GetList
        public List<EdlERP.enSupplier> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enSupplier> oEntities = new List<EdlERP.enSupplier>();
            try
            {
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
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

        #region RepDataCom
        public async Task<List<EdlERP.rpSupplier>> RepDataCom(int Filter,
             int GroupID, int SuppTypeID,
             string FilComID, string FilPayID, int PayTypeID,
             int PayMethID, string DaysDue,
             string UserLog, CancellationToken token)
        {
            List<EdlERP.rpSupplier> oEntities = new List<EdlERP.rpSupplier>();
            try
            {
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
                DataTable dt = await oDal.RepDataCom(Filter, GroupID,
                    SuppTypeID, FilComID, FilPayID,
                    PayTypeID, PayMethID, DaysDue,
                    UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpSupplier oEntity = new EdlERP.rpSupplier();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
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
        public async Task<List<EdlERP.rpSupplier>> RepDataGen(int Filter,
             int GroupID, int SuppTypeID,
             int ProvinceID, int CityID,
             string UserLog, CancellationToken token)
        {
            List<EdlERP.rpSupplier> oEntities = new List<EdlERP.rpSupplier>();
            try
            {
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
                DataTable dt = await oDal.RepDataGen(Filter, GroupID,
                    SuppTypeID, ProvinceID, CityID,
                    UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpSupplier oEntity = new EdlERP.rpSupplier();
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
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.IngBInsc = dr["IngBInsc"].ToString().Trim();
                    oEntity.IngBTypeName = dr["IngBTypeName"].ToString().Trim();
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
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.IngBTypeName = dr["IngBTypeName"].ToString().Trim();

                    #region FacCommercial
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

                    #region FacAccounting
                    oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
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
            _oDal = new DalERP.daSuppliers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmSupplier oEntity = new EdlERP.cmSupplier();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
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
                    oEntity.Schedule = dr["Schedule"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.SuppPayName = dr["SuppPayName"].ToString().Trim();
                    oEntity.CodCliente = Bdl256.fnHelper.ConvertToInt32(dr["CodCliente"]);
                    oEntity.Vacations = Bdl256.fnHelper.ConvertToBoolean(dr["Vacations"]);
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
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

        #region GetSubAccounts
        public void GetSubAccounts(Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount> oCollection, int EntityID, string UserLog)
        {
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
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
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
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
        public void GetFacTypes(Edl256.FullObservableCollection<EdlERP.Acreedores.dgFacTypesEnt> oCollection, int EntityID, string UserLog)
        {
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Acreedores.dgFacTypesEnt> oEntities = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgFacTypesEnt>();
                DataTable dt = oDal.GetFacTypes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.dgFacTypesEnt oEntity = new EdlERP.Acreedores.dgFacTypesEnt();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.FacTypeName = dr["FacTypeName"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);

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
                oCollection.AddRange(oEntities.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Active).ThenBy(x => x.OrdNum));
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
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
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
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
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
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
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

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
            string RetVal = "";
            try
            {
                EdlERP.cmCrudSupplier obj = (EdlERP.cmCrudSupplier)oEntity;
                obj.SetEmails();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathSubAccounts = XmlPath + "/SubAccounts/dgSubAccount";
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocSupp";
                string XmlPathFacTypes = XmlPath + "/FacTypes/dgFacTypesEnt";
                string XmlPathRetencionesIB = XmlPath + "/RetencionesIB/dgRetencionesIBSupp";
                string XmlPathTaxes = XmlPath + "/Taxes/dgTaxes";
                string XmlPathEmails = XmlPath + "/Emails/enEmailNotification";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathSubAccounts, XmlPathAdmDocs,
                    XmlPathFacTypes, XmlPathRetencionesIB,
                    XmlPathTaxes, XmlPathEmails, UserLog);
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
            DalERP.daSuppliers oDal = new DalERP.daSuppliers();
            int Flag = -1;
            try
            {
                EdlERP.cmCrudSupplier obj = (EdlERP.cmCrudSupplier)oEntity;
                obj.SetEmails();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathSubAccounts = XmlPath + "/SubAccounts/dgSubAccount";
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocSupp";
                string XmlPathFacTypes = XmlPath + "/FacTypes/dgFacTypesEnt";
                string XmlPathRetencionesIB = XmlPath + "/RetencionesIB/dgRetencionesIBSupp";
                string XmlPathTaxes = XmlPath + "/Taxes/dgTaxes";
                string XmlPathEmails = XmlPath + "/Emails/enEmailNotification";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathSubAccounts, XmlPathAdmDocs,
                    XmlPathFacTypes, XmlPathRetencionesIB,
                    XmlPathTaxes, XmlPathEmails, UserLog);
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
            _oDal = new DalERP.daDocSuppliers();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlERP.cmSupplier oEntity = new EdlERP.cmSupplier();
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
                        oEntity.CodCliente = Bdl256.fnHelper.ConvertToInt32(dr["CodCliente"]);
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
    }
    public class brRetencionesIBSupp
    {
        #region GetList
        public List<EdlERP.dgRetencionesIBSupp> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.dgRetencionesIBSupp> oEntities = new List<EdlERP.dgRetencionesIBSupp>();
            try
            {
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
                DataTable dt = oDal.GetRetencionesIB(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgRetencionesIBSupp oEntity = new EdlERP.dgRetencionesIBSupp();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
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

    public class brTaxesSupp
    {
        #region GetList
        public List<EdlERP.enTaxes> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.enTaxes> oEntities = new List<EdlERP.enTaxes>();
            try
            {
                DalERP.daSuppliers oDal = new DalERP.daSuppliers();
                DataTable dt = oDal.GetTaxes(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (Bdl256.fnHelper.ConvertToBool(dr["Active"]))
                    {
                        EdlERP.enTaxes oEntity = new EdlERP.enTaxes();
                        oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                        oEntity.Name = dr["TaxName"].ToString().Trim();
                        oEntity.ShortName = dr["ShortName"].ToString().Trim().ToUpper();
                        oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                        oEntities.Add(oEntity);
                    }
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
