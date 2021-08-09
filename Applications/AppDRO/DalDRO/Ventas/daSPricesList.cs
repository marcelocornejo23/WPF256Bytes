using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daSPricesList : Bdl256.bdINPC
    {
        public daSPricesList()
        {
            spGetList = "[sal].[uspGetPricesList]";
            spGetData = "[sal].[uspGetCrudPricesList]";
            spAddData = "[sal].[uspAddCrudPricesList]";
            spUpdData = "[sal].[uspUpdCrudPricesList]";
            spDelData = "[sal].[uspDelCrudPricesList]";
            spActData = "[sal].[uspActCrudPricesList]";
        }
    }

    #region PricesListCust
    public class daPricesListCust : Bdl256.bdGetCollection
    {
        public daPricesListCust()
        {
            spGetList = "[sal].[uspGetPricesListCust]";
        }
    }
    #endregion
}

