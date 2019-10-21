using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daSPriceList : Bdl256.bdINPC
    {
        public daSPriceList()
        {
            spGetList = "[sal].[uspGetPriceList]";
            spGetData = "[sal].[uspGetCrudPriceList]";
            spAddData = "[sal].[uspAddCrudPriceList]";
            spUpdData = "[sal].[uspUpdCrudPriceList]";
            spDelData = "[sal].[uspDelCrudPriceList]";
            spActData = "[sal].[uspActCrudPriceList]";
        }
    }

    #region PriceListCust
    public class daPriceListCust : Bdl256.bdGetCollection
    {
        public daPriceListCust()
        {
            spGetList = "[sal].[uspGetPriceListCust]";
        }
    }
    #endregion
}

