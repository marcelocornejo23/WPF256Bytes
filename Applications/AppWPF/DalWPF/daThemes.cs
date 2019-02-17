using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daThemes : Bdl256.bdINPC
    {
        public daThemes()
        {
            spGetList = "[dbo].[uspGetThemes]";
            spGetData = "[dbo].[uspGetCrudThemes]";
            spAddData = "[dbo].[uspAddCrudThemes]";
            spUpdData = "[dbo].[uspUpdCrudThemes]";
            spDelData = "[dbo].[uspDelCrudThemes]";
        }
    }
}
