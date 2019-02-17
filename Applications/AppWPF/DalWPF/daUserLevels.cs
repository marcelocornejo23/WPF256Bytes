using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalWPF
{
    public class daUserLevels: Bdl256.bdINPC
    {
        public daUserLevels()
        {
            spGetList = "[dbo].[uspGetUserLevels]";
            spGetData = "[dbo].[uspGetCrudUserLevels]";
            spAddData = "[dbo].[uspAddCrudUserLevels]";
            spUpdData = "[dbo].[uspUpdCrudUserLevels]";
            spDelData = "[dbo].[uspDelCrudUserLevels]";
        }
    }
}

