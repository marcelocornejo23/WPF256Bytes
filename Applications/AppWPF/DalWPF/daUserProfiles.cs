using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalWPF
{
    public class daUserProfiles: Bdl256.bdINPC
    {
        public daUserProfiles()
        {
            spGetList = "[dbo].[uspGetUserProfiles]";
            spGetData = "[dbo].[uspGetCrudUserProfiles]";
            spAddData = "[dbo].[uspAddCrudUserProfiles]";
            spUpdData = "[dbo].[uspUpdCrudUserProfiles]";
            spDelData = "[dbo].[uspDelCrudUserProfiles]";
        }
    }
}

