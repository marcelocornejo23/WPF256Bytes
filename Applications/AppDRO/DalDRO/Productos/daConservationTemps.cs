using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daConservationTemps : Bdl256.bdINPC
    {
        public daConservationTemps()
        {
            spGetList = "[pro].[uspGetConservationTemps]";
            spGetData = "[pro].[uspGetCrudConservationTemps]";
            spAddData = "[pro].[uspAddCrudConservationTemps]";
            spUpdData = "[pro].[uspUpdCrudConservationTemps]";
            spDelData = "[pro].[uspDelCrudConservationTemps]";
        }
    }
}

