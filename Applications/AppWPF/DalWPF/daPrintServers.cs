using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daPrintServers : Bdl256.bdINPC
    {
        public daPrintServers()
        {
            spGetList = "[dbo].[uspGetPrintServers]";
            spGetData = "[dbo].[uspGetCrudPrintServers]";
            spAddData = "[dbo].[uspAddCrudPrintServers]";
            spUpdData = "[dbo].[uspUpdCrudPrintServers]";
            spDelData = "[dbo].[uspDelCrudPrintServers]";
            spActData = "[dbo].[uspActCrudPrintServers]";
        }
    }
}
