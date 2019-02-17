using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daAdmDocs : Bdl256.bdINPC
    {
        public daAdmDocs()
        {
            spGetList = "[gen].[uspGetAdmDocs]";
            spGetData = "[gen].[uspGetCrudAdmDocs]";
            spAddData = "[gen].[uspAddCrudAdmDocs]";
            spUpdData = "[gen].[uspUpdCrudAdmDocs]";
            spDelData = "[gen].[uspDelCrudAdmDocs]";
        }
    }
}

