using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP.Acreedores
{
    #region ProvincesSupp
    public class daProvincesSupp : Bdl256.bdGetCollection
    {
        public daProvincesSupp()
        {
            spGetList = "[pur].[uspGetProvincesSupp]";
        }
    }
    #endregion

    #region CitiesSupp
    public class daCitiesSupp : Bdl256.bdGetCollection
    {
        public daCitiesSupp()
        {
            spGetList = "[pur].[uspGetCitiesSupp]";
        }
    }
    #endregion
}
