using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace BrlROS.IGM
{
    public class brFarmacias
    {
        #region RepData
        public async Task<List<EdlROS.IGM.enFarmacias>> RepData(int CodigoLocalidad, int CodigoProvincia, 
            bool ErpVinculado, string UserLog, CancellationToken token)
        {
            List<EdlROS.IGM.enFarmacias> oEntities = new List<EdlROS.IGM.enFarmacias>();
            try
            {
                DalROS.IGM.daFarmacias oDal = new DalROS.IGM.daFarmacias();
                DataTable dt = await oDal.RepData(CodigoLocalidad, CodigoProvincia, ErpVinculado, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlROS.IGM.enFarmacias oEntity = new EdlROS.IGM.enFarmacias();
                    oEntity.CodigoCliente = Bdl256.fnHelper.ConvertToInt32(dr["IdCliente"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Descripcion = dr["Nombre"].ToString().Trim();
                    oEntity.Direccion = dr["Direccion"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Localidad = dr["Localidad"].ToString().Trim();
                    oEntity.Prv = dr["Prv"].ToString().Trim();
                    oEntity.Provincia = dr["Provincia"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.CodigoPami = dr["CodigoPami"].ToString().Trim();
                    oEntity.ErpVinculado = Bdl256.fnHelper.ConvertToBool(dr["ErpVinculado"]);
                    oEntity.ErpDiferencias = Bdl256.fnHelper.ConvertToBool(dr["ErpDiferencias"]);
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
