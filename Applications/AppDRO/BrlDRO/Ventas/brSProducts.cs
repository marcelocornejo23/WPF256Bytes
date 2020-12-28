using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brProducts
    {
        #region GetProdsAlt
        public void GetProdsAlt(Edl256.FullObservableCollection<EdlDRO.dgProductAlt> oCollection,
            int CustomerID, int FacTypeID, int DesID, int ProductID, string UserLog)
        {
            DalDRO.Ventas.daProducts oDal = new DalDRO.Ventas.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductAlt> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductAlt>();
                DataTable dt = oDal.GetProdsAlt(CustomerID, FacTypeID, DesID, ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductAlt oEntity = new EdlDRO.dgProductAlt();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.CTypeName = dr["CTypeName"].ToString().Trim();
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.STypeName = dr["STypeName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);

                    oEntity.UnitPrice = (decimal)123456.12;
                    oEntity.Disc1 = (decimal)25.32;
                    oEntity.DecPrice = 2;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


    }
}
