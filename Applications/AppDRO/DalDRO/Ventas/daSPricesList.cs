using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daSPriceList : Bdl256.bdENPC
    {
        public daSPriceList()
        {
            spGetList = "[sal].[uspGetPricesList]";
        }

    }
    public class daSPriceOfers : Bdl256.bdENPC
    {
        public daSPriceOfers()
        {
            spGetList = "[sal].[uspGetPricesOfers]";
        }

    }
    public class daSPricesList : Bdl256.bdINPC
    {
        public daSPricesList()
        {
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

