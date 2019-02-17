using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daPaperSizes : Bdl256.bdINPC
    {
        public daPaperSizes()
        {
            spGetList = "[dbo].[uspGetPaperSizes]";
            spGetData = "[dbo].[uspGetCrudPaperSizes]";
            spAddData = "[dbo].[uspAddCrudPaperSizes]";
            spUpdData = "[dbo].[uspUpdCrudPaperSizes]";
            spDelData = "[dbo].[uspDelCrudPaperSizes]";
            spActData = "[dbo].[uspActCrudPaperSizes]";
        }
    }
}
