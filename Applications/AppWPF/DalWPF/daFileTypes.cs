using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daFileTypes : Bdl256.bdINPC
    {
        public daFileTypes()
        {
            spGetList = "[dbo].[uspGetFileTypes]";
            spGetData = "[dbo].[uspGetCrudFileTypes]";
            spAddData = "[dbo].[uspAddCrudFileTypes]";
            spUpdData = "[dbo].[uspUpdCrudFileTypes]";
            spDelData = "[dbo].[uspDelCrudFileTypes]";
            spActData = "[dbo].[uspActCrudFileTypes]";
        }
    }
}
