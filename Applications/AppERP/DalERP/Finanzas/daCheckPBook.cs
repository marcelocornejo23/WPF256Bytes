using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daCheckPBook : Bdl256.bdINPC
    {
        public daCheckPBook()
        {
            spGetData = "[fin].[uspGetCrudCheckPBook]";
            spUpdData = "[fin].[uspUpdCrudCheckPBook]";
        }
    }
}

