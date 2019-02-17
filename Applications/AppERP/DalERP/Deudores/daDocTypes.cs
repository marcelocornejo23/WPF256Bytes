using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daDocTypes : Bdl256.bdINPC
    {
        public daDocTypes()
        {
            spGetList = "[sal].[uspGetDocTypes]";
            spGetData = "[sal].[uspGetCrudDocTypes]";
            spAddData = "[sal].[uspAddCrudDocTypes]";
            spUpdData = "[sal].[uspUpdCrudDocTypes]";
            spDelData = "[sal].[uspDelCrudDocTypes]";
        }
    }
}

