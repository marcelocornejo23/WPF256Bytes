using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daRegions : Bdl256.bdINPC
    {
        public daRegions()
        {
            spGetList = "[gen].[uspGetRegions]";
            spGetData = "[gen].[uspGetCrudRegions]";
            spAddData = "[gen].[uspAddCrudRegions]";
            spUpdData = "[gen].[uspUpdCrudRegions]";
            spDelData = "[gen].[uspDelCrudRegions]";
        }
    }
}

