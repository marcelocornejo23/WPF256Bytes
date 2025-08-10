using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brAnmatEstadoStock
    {
        #region GetList
        public List<EdlDRO.enAnmatEstadoStock> GetList(string UserLog)
        {
            List<EdlDRO.enAnmatEstadoStock> oEntities = new List<EdlDRO.enAnmatEstadoStock>();
            try
            {
                DalDRO.daAnmatEstadoStock oDal = new DalDRO.daAnmatEstadoStock();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatEstadoStock oEntity = new EdlDRO.enAnmatEstadoStock();
                    oEntity.EstadoID = Bdl256.fnHelper.ConvertToInt32(dr["EstadoID"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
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

    public class brAnmatStockControl
    {
        #region GetList
        public void GetList(EdlDRO.rgAnmatStockControl obj, string UserLog)
        {
            List<EdlDRO.dgAnmatStockControl> oEntities = new List<EdlDRO.dgAnmatStockControl>();
            try
            {
                DalDRO.daAnmatStockControl oDal = new DalDRO.daAnmatStockControl();
                DataTable dt = oDal.GetList(obj.EstadoID, obj.Gtin, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgAnmatStockControl oEntity = new EdlDRO.dgAnmatStockControl();
                    oEntity.EstadoID = Bdl256.fnHelper.ConvertToInt32(dr["EstadoID"]);
                    oEntity.Estado = dr["Estado"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.NumeroSerial = dr["NumeroSerial"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntities.Add(oEntity);
                    if(oEntities.Count==1)
                    {
                        obj.UpdUser = dr["UpdUser"].ToString().Trim();
                        obj.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            obj.ResetList();
            obj.Detail.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.NumeroSerial));
        }
        #endregion
    }
    public class brAnmatProvincias
    {
        #region GetList
        public List<EdlDRO.enAnmatProvincias> GetList(string UserLog)
        {
            List<EdlDRO.enAnmatProvincias> oEntities = new List<EdlDRO.enAnmatProvincias>();
            try
            {
                DalDRO.daAnmatProvincias oDal = new DalDRO.daAnmatProvincias();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatProvincias oEntity = new EdlDRO.enAnmatProvincias();
                    oEntity.ProvinciaID = Bdl256.fnHelper.ConvertToInt32(dr["ProvinciaID"]);
                    oEntity.Nombre = dr["Nombre"].ToString().Trim();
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
    public class brAnmatLocalidades
    {
        #region GetList
        public List<EdlDRO.enAnmatLocalidades> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.enAnmatLocalidades> oEntities = new List<EdlDRO.enAnmatLocalidades>();
            try
            {
                DalDRO.daAnmatLocalidades oDal = new DalDRO.daAnmatLocalidades();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatLocalidades oEntity = new EdlDRO.enAnmatLocalidades();
                    oEntity.LocalidadID = Bdl256.fnHelper.ConvertToInt32(dr["LocalidadID"]);
                    oEntity.Nombre = dr["Nombre"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString();
                    oEntity.Provincia = dr["Provincia"].ToString();
                    oEntity.CodigoPostal = dr["CodigoPostal"].ToString();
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
    public class brAnmatLaboratorios
    {
        #region GetList
        public List<EdlDRO.enAnmatLaboratorios> GetList(string UserLog)
        {
            List<EdlDRO.enAnmatLaboratorios> oEntities = new List<EdlDRO.enAnmatLaboratorios>();
            try
            {
                DalDRO.daAnmatLaboratorios oDal = new DalDRO.daAnmatLaboratorios();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatLaboratorios oEntity = new EdlDRO.enAnmatLaboratorios();
                    oEntity.GLN = dr["Gln"].ToString().Trim();
                    oEntity.Laboratorio = dr["Laboratorio"].ToString().Trim();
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

    public class brAnmatMonodrogas
    {
        #region GetList
        public List<EdlDRO.enAnmatMonodrogas> GetList(string UserLog)
        {
            List<EdlDRO.enAnmatMonodrogas> oEntities = new List<EdlDRO.enAnmatMonodrogas>();
            try
            {
                DalDRO.daAnmatMonodrogas oDal = new DalDRO.daAnmatMonodrogas();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatMonodrogas oEntity = new EdlDRO.enAnmatMonodrogas();
                    oEntity.MonodrogaID = Bdl256.fnHelper.ConvertToInt32(dr["MonodrogaID"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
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

    public class brAnmatFormasFarmaceuticas
    {
        #region GetList
        public List<EdlDRO.enAnmatFormasFarmaceuticas> GetList(string UserLog)
        {
            List<EdlDRO.enAnmatFormasFarmaceuticas> oEntities = new List<EdlDRO.enAnmatFormasFarmaceuticas>();
            try
            {
                DalDRO.daAnmatFormasFarmaceuticas oDal = new DalDRO.daAnmatFormasFarmaceuticas();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatFormasFarmaceuticas oEntity = new EdlDRO.enAnmatFormasFarmaceuticas();
                    oEntity.FormaID = Bdl256.fnHelper.ConvertToInt32(dr["FormaID"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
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

    public class brCrudAnmatAgentes : Brl256.brINPC
    {
        public brCrudAnmatAgentes()
        {
            _oDal = new DalDRO.daAnmatAgentes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmCrudAnmatAgentes oEntity = new EdlDRO.cmCrudAnmatAgentes();
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.Nombre = dr["Nombre"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Agente = Bdl256.fnHelper.ConvertToBoolean(dr["Agente"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.Direccion = dr["Direccion"].ToString().Trim();
                    oEntity.Numero = dr["Numero"].ToString().Trim();
                    oEntity.EntreCalle1 = dr["EntreCalle1"].ToString().Trim();
                    oEntity.EntreCalle2 = dr["EntreCalle2"].ToString().Trim();
                    oEntity.LocalidadID = Bdl256.fnHelper.ConvertToInt32(dr["LocalidadID"]);
                    oEntity.Localidad = dr["Localidad"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Provincia = dr["Provincia"].ToString().Trim();
                    oEntity.CodigoPostal = dr["CodigoPostal"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Telefono = dr["Telefono"].ToString().Trim();
                    oEntity.FechaAlta = Bdl256.fnHelper.ConvertToDateTime(dr["FechaAlta"]);
                    oEntity.FechaModi = Bdl256.fnHelper.ConvertToDateTime(dr["FechaModi"]);
                    oEntity.FechaBaja = Bdl256.fnHelper.ConvertToDateTime(dr["FechaBaja"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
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
    }

    public class brCrudAnmatMedicamentos : Brl256.brINPC
    {
        public brCrudAnmatMedicamentos()
        {
            _oDal = new DalDRO.daAnmatMedicamentos();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmAnmatMedicamentos oEntity = new EdlDRO.cmAnmatMedicamentos();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
                    oEntity.Presentacion = dr["Presentacion"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.Laboratorio = dr["Laboratorio"].ToString().Trim();
                    oEntity.DisposicionID = Bdl256.fnHelper.ConvertToInt32(dr["DisposicionID"]);
                    oEntity.Disposicion = dr["Disposicion"].ToString().Trim();
                    oEntity.FormaID = Bdl256.fnHelper.ConvertToInt32(dr["FormaID"]);
                    oEntity.FormaFarmaceutica = dr["FormaFarmaceutica"].ToString().Trim();
                    oEntity.Unidades = Bdl256.fnHelper.ConvertToInt32(dr["Unidades"]);
                    oEntity.FechaAlta = Bdl256.fnHelper.ConvertToDateTime(dr["FechaAlta"]);
                    oEntity.FechaModi = Bdl256.fnHelper.ConvertToDateTime(dr["FechaModi"]);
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

        #region GetMonodrogas
        public void GetMonodrogas(Edl256.FullObservableCollection<EdlDRO.dgAnmatMonodrogas> oCollection, string GTIN, string UserLog)
        {
            DalDRO.daAnmatMedicamentos oDal = new DalDRO.daAnmatMedicamentos();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgAnmatMonodrogas> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgAnmatMonodrogas>();
                DataTable dt = oDal.GetMonodrogas(GTIN, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgAnmatMonodrogas oEntity = new EdlDRO.dgAnmatMonodrogas();
                    oEntity.MonodrogaID = Bdl256.fnHelper.ConvertToInt32(dr["MonodrogaID"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Descripcion));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
