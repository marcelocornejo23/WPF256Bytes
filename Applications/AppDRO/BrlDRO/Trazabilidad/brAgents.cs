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
    public class brAgents
    {
        #region GetList
        //public List<EdlDRO.enAgent> GetList(string SearchText, bool SearchByID, string UserLog)
        //{
        //    List<EdlDRO.enAgent> oEntities = new List<EdlDRO.enAgent>();
        //    try
        //    {
        //        DalDRO.daAgents oDal = new DalDRO.daAgents();
        //        DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            EdlDRO.enAgent oEntity = new EdlDRO.enAgent();
        //            oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
        //            oEntity.Name = dr["Name"].ToString().Trim();
        //            oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
        //            oEntity.CityName = dr["CityName"].ToString().Trim();
        //            oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
        //            oEntity.Phone = dr["Phone"].ToString().Trim();
        //            oEntity.Cuit = dr["Cuit"].ToString().Trim();
        //            oEntity.Address = dr["Address"].ToString().Trim();
        //            oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
        //            oEntity.CityName = dr["CityName"].ToString().Trim();
        //            oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
        //            oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
        //            oEntity.Phone = dr["Phone"].ToString().Trim();
        //            oEntity.Schedule = dr["Schedule"].ToString().Trim();
        //            oEntity.Vacations = Bdl256.fnHelper.ConvertToBool(dr["Vacations"]);
        //            oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
        //            oEntities.Add(oEntity);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return oEntities;
        //}
        #endregion

        #region RepData
        public async Task<List<EdlDRO.rpAgent>> RepData(int Filter,
             int ATypeID, int ProvinceID, int CityID,
             DateTime DateIni, DateTime DateEnd, 
             string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpAgent> oEntities = new List<EdlDRO.rpAgent>();
            try
            {
                DalDRO.daAgents oDal = new DalDRO.daAgents();
                DataTable dt = await oDal.RepData(Filter, 
                    ATypeID, ProvinceID, CityID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd),
                    UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpAgent oEntity = new EdlDRO.rpAgent();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBoolean(dr["GlnActive"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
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
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.ExcepCompras = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepCompras"]);
                    oEntity.ExcepVentas = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepVentas"]);
                    oEntity.ExcepDevVtas = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepDevVtas"]);
                    oEntity.Compras = Bdl256.fnHelper.ConvertToBoolean(dr["Compras"]);
                    oEntity.Ventas = Bdl256.fnHelper.ConvertToBoolean(dr["Ventas"]);
                    oEntity.SNTDateAlta = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateAlta"]);
                    oEntity.SNTDateModi = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateModi"]);
                    oEntity.SNTDateBaja = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateBaja"]);
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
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

    public class brCrudAgents : Brl256.brINPC
    {
        public brCrudAgents()
        {
            _oDal = new DalDRO.daAgents();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmAgent oEntity = new EdlDRO.cmAgent();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBoolean(dr["GlnActive"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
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
                    oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                    oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                    oEntity.ExcepCompras = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepCompras"]);
                    oEntity.ExcepVentas = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepVentas"]);
                    oEntity.ExcepDevVtas = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepDevVtas"]);
                    oEntity.Compras = Bdl256.fnHelper.ConvertToBoolean(dr["Compras"]);
                    oEntity.Ventas = Bdl256.fnHelper.ConvertToBoolean(dr["Ventas"]);
                    oEntity.SNTDateAlta = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateAlta"]);
                    oEntity.SNTDateModi = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateModi"]);
                    oEntity.SNTDateBaja = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateBaja"]);
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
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

        #region GetAdmDocs
        public void GetAdmDocs(Edl256.FullObservableCollection<EdlDRO.dgAdmDocs> oCollection, int EntityID, int EntityTypeID, string UserLog)
        {
            DalDRO.daAgents oDal = new DalDRO.daAgents();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgAdmDocs> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgAdmDocs>();
                DataTable dt = oDal.GetAdmDocs(EntityID, EntityTypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgAdmDocs oEntity = new EdlDRO.dgAdmDocs();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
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

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daAgents oDal = new DalDRO.daAgents();
            string RetVal = "";
            try
            {
                EdlDRO.cmCrudAgent obj = (EdlDRO.cmCrudAgent)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocs";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathAdmDocs, UserLog);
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
            DalDRO.daAgents oDal = new DalDRO.daAgents();
            int Flag = -1;
            try
            {
                EdlDRO.cmCrudAgent obj = (EdlDRO.cmCrudAgent)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathAdmDocs = XmlPath + "/AdmDocs/dgAdmDocs";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathAdmDocs, UserLog);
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

    public class brDocAgents : Brl256.brDocEnt
    {
        public brDocAgents()
        {
            _oDal = new DalDRO.daDocAgents();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cmAgent oEntity = new EdlDRO.cmAgent();
            try
            {
                string Condition = "AgentID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oEntity.Name = dr["Name"].ToString().Trim();
                        oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                        oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                        oEntity.AdmDoc = Bdl256.fnHelper.ConvertToBoolean(dr["AdmDoc"]);
                        oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                        oEntity.Gln = dr["Gln"].ToString().Trim();
                        oEntity.TaxName = dr["TaxName"].ToString().Trim();
                        oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
                        oEntity.Cuit = dr["Cuit"].ToString().Trim();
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
                        oEntity.Vacations = Bdl256.fnHelper.ConvertToBoolean(dr["Vacations"]);
                        oEntity.VacationsDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateIni"]);
                        oEntity.VacationsDateEnd = Bdl256.fnHelper.ConvertToDateTime(dr["VacationsDateEnd"]);
                        oEntity.ExcepDevVtas = Bdl256.fnHelper.ConvertToBoolean(dr["ExcepDevVtas"]);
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
}
