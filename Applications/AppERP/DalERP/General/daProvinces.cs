using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daProvinces : Bdl256.bdINPC
    {
        public daProvinces()
        {
            spGetList = "[gen].[uspGetProvinces]";
            spGetData = "[gen].[uspGetCrudProvinces]";
            spAddData = "[gen].[uspAddCrudProvinces]";
            spUpdData = "[gen].[uspUpdCrudProvinces]";
            spDelData = "[gen].[uspDelCrudProvinces]";
        }
    }
}

