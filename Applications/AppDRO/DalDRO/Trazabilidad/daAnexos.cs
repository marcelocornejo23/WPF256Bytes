using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daAnexos : Bdl256.bdINPC
    {
        public daAnexos()
        {
            spGetList = "[snt].[uspGetAnexos]";
            spGetData = "[snt].[uspGetCrudAnexos]";
            spAddData = "[snt].[uspAddCrudAnexos]";
            spUpdData = "[snt].[uspUpdCrudAnexos]";
            spDelData = "[snt].[uspDelCrudAnexos]";
            spActData = "";
        }
    }
}

