using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daLocations : Bdl256.bdINPC
    {
        public daLocations()
        {
            spGetList = "[dbo].[uspGetLocations]";
            spGetData = "[dbo].[uspGetCrudLocations]";
            spAddData = "[dbo].[uspAddCrudLocations]";
            spUpdData = "[dbo].[uspUpdCrudLocations]";
            spDelData = "[dbo].[uspDelCrudLocations]";
            spActData = "[dbo].[uspActCrudLocations]";
        }
    }
}
