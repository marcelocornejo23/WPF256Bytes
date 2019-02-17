using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daPaperTypes : Bdl256.bdINPC
    {
        public daPaperTypes()
        {
            spGetList = "[dbo].[uspGetPaperTypes]";
            spGetData = "[dbo].[uspGetCrudPaperTypes]";
            spAddData = "[dbo].[uspAddCrudPaperTypes]";
            spUpdData = "[dbo].[uspUpdCrudPaperTypes]";
            spDelData = "[dbo].[uspDelCrudPaperTypes]";
            spActData = "[dbo].[uspActCrudPaperTypes]";
        }
    }
}
