using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Ventas
{
    public class daPriceListTypes : Bdl256.bdINPC
    {
        public daPriceListTypes()
        {
            spGetList = "[sal].[uspGetPriceListTypes]";
            spGetData = "[sal].[uspGetCrudPriceListTypes]";
            spAddData = "[sal].[uspAddCrudPriceListTypes]";
            spUpdData = "[sal].[uspUpdCrudPriceListTypes]";
            spDelData = "[sal].[uspDelCrudPriceListTypes]";
        }
    }
}

