using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP.Deudores
{
    #region ProvincesCust
    public class daProvincesCust : Bdl256.bdGetCollection
    {
        public daProvincesCust()
        {
            spGetList = "[sal].[uspGetProvincesCust]";
        }
    }
    #endregion

    #region CitiesCust
    public class daCitiesCust : Bdl256.bdGetCollection
    {
        public daCitiesCust()
        {
            spGetList = "[sal].[uspGetCitiesCust]";
        }
    }
    #endregion
}
