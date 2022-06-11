using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Dal256
{
    public class daLocations : Bdl256.bdINPC
    {
        public daLocations()
        {
            spGetList = "[dbo].[uspGetLocations]";
        }
    }
}
