using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daProdPacks : Bdl256.bdINPC
    {
        public daProdPacks()
        {
            spGetList = "[pro].[uspGetProdPacks]";
            spGetData = "[pro].[uspGetCrudProdPacks]";
            spAddData = "[pro].[uspAddCrudProdPacks]";
            spUpdData = "[pro].[uspUpdCrudProdPacks]";
            spDelData = "[pro].[uspDelCrudProdPacks]";
            spActData = "[pro].[uspActCrudProdPacks]";
        }
    }
}

