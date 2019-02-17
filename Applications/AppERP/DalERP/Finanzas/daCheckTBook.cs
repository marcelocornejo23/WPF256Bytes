using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daCheckTBook : Bdl256.bdINPC
    {
        public daCheckTBook()
        {
            spGetData = "[fin].[uspGetCrudCheckTBook]";
            spUpdData = "[fin].[uspUpdCrudCheckTBook]";
        }
    }
}

