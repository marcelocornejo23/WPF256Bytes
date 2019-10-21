using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daProvinces : Bdl256.bdINPC
    {
        public daProvinces()
        {
            spGetList = "[gen].[uspGetProvinces]";
            spGetData = "[gen].[uspGetCrudProvinces]";
            spAddData = "[gen].[uspAddCrudProvinces]";
            spUpdData = "[gen].[uspUpdCrudProvinces]";
            spDelData = "[gen].[uspDelCrudProvinces]";
        }
    }

    #region daProvincesCust
    public class daProvincesCust : Bdl256.bdGetCollection
    {
        public daProvincesCust()
        {
            spGetList = "[gen].[uspGetProvincesCust]";
        }
    }
    #endregion

    #region daProvincesSupp
    public class daProvincesSupp : Bdl256.bdGetCollection
    {
        public daProvincesSupp()
        {
            spGetList = "[gen].[uspGetProvincesSupp]";
        }
    }
    #endregion
}

