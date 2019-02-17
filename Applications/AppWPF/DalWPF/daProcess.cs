using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalWPF
{
    public class daProcess : Bdl256.bdINPC
    {
        public daProcess()
        {
            spGetList = "[dbo].[uspGetProcess]";
            spGetData = "[dbo].[uspGetCrudProcess]";
            spAddData = "[dbo].[uspAddCrudProcess]";
            spUpdData = "[dbo].[uspUpdCrudProcess]";
            spDelData = "[dbo].[uspDelCrudProcess]";
        }
    }
}


