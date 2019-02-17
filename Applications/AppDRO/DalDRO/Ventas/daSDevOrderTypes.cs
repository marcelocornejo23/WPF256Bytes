using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Ventas
{
    public class daDevOrderTypes : Bdl256.bdINPC
    {
        public daDevOrderTypes()
        {
            spGetList = "[sal].[uspGetDevOrderTypes]";
            spGetData = "[sal].[uspGetCrudDevOrderTypes]";
            spAddData = "[sal].[uspAddCrudDevOrderTypes]";
            spUpdData = "[sal].[uspUpdCrudDevOrderTypes]";
            spDelData = "[sal].[uspDelCrudDevOrderTypes]";
        }
    }
}

